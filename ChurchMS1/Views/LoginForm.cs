using ChurchMS1.Repositories;
using ChurchMS1.Security;
using ChurchMS1.Views.Dialogs;
using Guna.UI2.WinForms;
using System;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace ChurchMS1.Views
{
    public partial class LoginForm : Form
    {

        

        // ----- LOGIN LOCKOUT (3 failed attempts = 30s block) -----
        private readonly System.Windows.Forms.Timer _lockoutTimer = new System.Windows.Forms.Timer();
        private string _loginButtonText = "Login";

        private void StartLockoutUI()
        {
            if (LoginLockoutPolicy.IsLocked(out var remaining))
            {
                // Disable inputs during lockout
                btnLogin.Enabled = false;
                txtUsername.Enabled = false;
                txtPassword.Enabled = false;
                txtCaptcha.Enabled = false;
                btnRefreshCaptcha.Enabled = false;

                UpdateLockoutButtonText(remaining);

                if (!_lockoutTimer.Enabled)
                    _lockoutTimer.Start();
            }
        }

        private void EndLockoutUI()
        {
            _lockoutTimer.Stop();

            btnLogin.Enabled = true;
            txtUsername.Enabled = true;
            txtPassword.Enabled = true;
            txtCaptcha.Enabled = true;
            btnRefreshCaptcha.Enabled = true;

            btnLogin.Text = _loginButtonText;

            // Refresh captcha after lockout to prevent scripted retries
            GenerateCaptcha();
            txtCaptcha.Clear();
        }

        private void UpdateLockoutButtonText(TimeSpan remaining)
        {
            var seconds = Math.Max(0, (int)Math.Ceiling(remaining.TotalSeconds));
            btnLogin.Text = $"Locked ({seconds}s)";
        }

        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            if (LoginLockoutPolicy.IsLocked(out var remaining))
            {
                UpdateLockoutButtonText(remaining);
                return;
            }

            EndLockoutUI();
        }
// ----- CAPTCHA (simple anti-bot check) -----
        private int _captchaExpected;

        private static int GetRandomInt(int minInclusive, int maxInclusive)
        {
            // RandomNumberGenerator.GetInt32 upper bound is exclusive
            return RandomNumberGenerator.GetInt32(minInclusive, maxInclusive + 1);
        }

        private void GenerateCaptcha()
        {
            // Simple math captcha (easy to explain in rubric/demo)
            int a = GetRandomInt(1, 20);
            int b = GetRandomInt(1, 20);
            _captchaExpected = a + b;

            if (lblCaptcha != null)
                lblCaptcha.Text = $"Captcha: {a} + {b} =";
        }

        private bool IsCaptchaValid()
        {
            var raw = txtCaptcha.Text?.Trim() ?? string.Empty;
            return int.TryParse(raw, out var val) && val == _captchaExpected;
        }

        public LoginForm()
        {
            InitializeComponent();

            _loginButtonText = btnLogin?.Text ?? "Login";
            _lockoutTimer.Interval = 500;
            _lockoutTimer.Tick += LockoutTimer_Tick;

            GenerateCaptcha();

            Guna2Elipse elipse = new Guna2Elipse();
            elipse.BorderRadius = 20;
            elipse.TargetControl = this;
            // Forgot password link is defined in Designer: lnkForgotPassword
            lnkForgotPassword.LinkClicked += (s, e) =>
            {
                using var dlg = new ForgotPasswordDialog();
                dlg.ShowDialog(this);
            };
}

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnLogin;
            // Refresh captcha each time the form loads
            GenerateCaptcha();

            // If the app is currently in a lockout window, apply it to the UI
            StartLockoutUI();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text?.Trim() ?? string.Empty;
            var password = txtPassword.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your username and password.",
                                "Login",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }


            // Lockout check (after 3 failed credential attempts)
            if (LoginLockoutPolicy.IsLocked(out var remainingLock))
            {
                StartLockoutUI();
                AppLogger.Warn($"Login temporarily locked out (remaining {Math.Ceiling(remainingLock.TotalSeconds)}s).");
                MessageBox.Show($"Too many failed attempts. Please try again in {(int)Math.Ceiling(remainingLock.TotalSeconds)} seconds.",
                                "Locked",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (!IsCaptchaValid())
            {
                AppLogger.Warn($"Captcha failed for '{username}'");
                GenerateCaptcha();
                txtCaptcha.Clear();
                txtCaptcha.Focus();

                MessageBox.Show("Invalid captcha. Please try again.",
                                "Captcha",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppLogger.Info($"Login attempt: '{username}'");

                // ✅ Authenticate (password is verified using PBKDF2 hash in UserRepository)
                var user = AppData.UsersRepo.Authenticate(username, password);

                if (user == null)
                {
                    AppLogger.Warn($"Login failed: '{username}'");

                    // Register failed attempt; lock out after 3 failures
                    var attemptsLeft = LoginLockoutPolicy.RegisterFailure(out var lockedOut, out var remaining);

                    // Refresh captcha after any failure
                    GenerateCaptcha();
                    txtCaptcha.Clear();

                    if (lockedOut)
                    {
                        AppLogger.Warn($"Login lockout triggered (duration {Math.Ceiling(remaining.TotalSeconds)}s).");
                        StartLockoutUI();

                        MessageBox.Show($"Too many failed attempts. Login is blocked for {(int)Math.Ceiling(remaining.TotalSeconds)} seconds.",
                                        "Locked",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                        return;
                    }

                    MessageBox.Show($"Invalid credentials or inactive account. Attempts left: {attemptsLeft}.",
                                    "Login Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                // ✅ Successful login: clear lockout state
                LoginLockoutPolicy.Reset();
                EndLockoutUI();

                // ✅ Save login session
                AppSession.SignIn(user);

                // ✅ If a temporary password was issued, force change before continuing
                if (user.MustChangePassword)
                {
                    using var changeDlg = new ChangePasswordDialog(user.Id, user.Username);
                    if (changeDlg.ShowDialog(this) != DialogResult.OK)
                    {
                        AppSession.SignOut();
                        MessageBox.Show("Password change is required to continue.",
                            "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // keep session, but user is no longer forced after change
                    user.MustChangePassword = false;
                }

                // ✅ Admin prompt: set recovery question (lightweight, can be skipped)
                if (AppSession.IsAdmin)
                {
                    try
                    {
                        if (!AppData.UsersRepo.HasRecoveryConfigured(user.Id))
                        {
                            var ask = MessageBox.Show(
                                "To enable Admin password recovery, please set your recovery question now.\n\nSet it now?",
                                "Recovery Setup",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (ask == DialogResult.Yes)
                            {
                                using var recDlg = new SetRecoveryQuestionDialog(user.Id);
                                recDlg.ShowDialog(this);
                            }
                        }
                    }
                    catch { /* ignore prompt failures */ }
                }

                AppLogger.Info($"Login success: userId={user.Id}, username='{user.Username}', role='{user.Role}'");

                // ✅ Route based on role (Admin / Staff)
                Form dashboard = AppSession.IsStaff
                    ? new StaffDashboardForm()
                    : new AdminDashboardForm();

                dashboard.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex, "Login error");
                MessageBox.Show("Login could not be completed. Please try again.",
                                "Login Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        // -------- Designer-required event handlers --------

        private void txtUsername_TextChanged_1(object sender, EventArgs e)
        {
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '\0')
                txtPassword.PasswordChar = '●';
            else
                txtPassword.PasswordChar = '\0';
        }

        private void btnRefreshCaptcha_Click(object sender, EventArgs e)
        {
            GenerateCaptcha();
            txtCaptcha.Clear();
            txtCaptcha.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
