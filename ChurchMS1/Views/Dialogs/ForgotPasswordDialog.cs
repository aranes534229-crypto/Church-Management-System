using ChurchMS1.Repositories;
using ChurchMS1.Security;
using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ChurchMS1.Views.Dialogs
{
    /// <summary>
    /// Clean 2-step forgot-password dialog:
    /// - Staff: creates a reset request for Admin approval.
    /// - Admin: verifies a pre-set security question answer, then sets a new password.
    /// </summary>
    public class ForgotPasswordDialog : Form
    {
        private readonly Guna2TextBox _txtUsername = new Guna2TextBox();
        private readonly Guna2Button _btnContinue = new Guna2Button();

        private readonly Panel _step2Panel = new Panel();
        private readonly Label _lblQuestion = new Label();
        private readonly Guna2TextBox _txtAnswer = new Guna2TextBox();
        private readonly Guna2TextBox _txtNewPassword = new Guna2TextBox();
        private readonly Guna2TextBox _txtConfirmPassword = new Guna2TextBox();
        private readonly Guna2Button _btnReset = new Guna2Button();

        private int _targetUserId;
        private string _targetRole = string.Empty;

        public ForgotPasswordDialog()
        {
            Text = "Forgot Password";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Size = new Size(420, 360);

            var title = new Label
            {
                Text = "Password Recovery",
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(18, 16)
            };

            var subtitle = new Label
            {
                Text = "Enter your username to continue.",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Location = new Point(18, 46)
            };

            _txtUsername.PlaceholderText = "Username";
            _txtUsername.BorderRadius = 8;
            _txtUsername.Location = new Point(18, 78);
            _txtUsername.Size = new Size(360, 40);

            _btnContinue.Text = "Continue";
            _btnContinue.BorderRadius = 10;
            _btnContinue.Size = new Size(140, 40);
            _btnContinue.Location = new Point(238, 128);
            _btnContinue.Click += (_, __) => ContinueStep();

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(_txtUsername);
            Controls.Add(_btnContinue);

            BuildStep2Panel();
            Controls.Add(_step2Panel);
        }

        private void BuildStep2Panel()
        {
            _step2Panel.Location = new Point(18, 180);
            _step2Panel.Size = new Size(360, 130);
            _step2Panel.Visible = false;

            _lblQuestion.AutoSize = false;
            _lblQuestion.TextAlign = ContentAlignment.MiddleLeft;
            _lblQuestion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblQuestion.Location = new Point(0, 0);
            _lblQuestion.Size = new Size(360, 34);

            _txtAnswer.PlaceholderText = "Security answer";
            _txtAnswer.BorderRadius = 8;
            _txtAnswer.Location = new Point(0, 40);
            _txtAnswer.Size = new Size(360, 40);

            _txtNewPassword.PlaceholderText = "New password";
            _txtNewPassword.PasswordChar = '●';
            _txtNewPassword.BorderRadius = 8;
            _txtNewPassword.Location = new Point(0, 88);
            _txtNewPassword.Size = new Size(175, 40);

            _txtConfirmPassword.PlaceholderText = "Confirm";
            _txtConfirmPassword.PasswordChar = '●';
            _txtConfirmPassword.BorderRadius = 8;
            _txtConfirmPassword.Location = new Point(185, 88);
            _txtConfirmPassword.Size = new Size(175, 40);

            _btnReset.Text = "Reset";
            _btnReset.BorderRadius = 10;
            _btnReset.Size = new Size(120, 36);
            _btnReset.Location = new Point(240, 132);
            _btnReset.Visible = false;
            _btnReset.Click += (_, __) => ResetAdminPassword();

            // step2 panel grows when shown for admin
            _step2Panel.Height = 175;

            _step2Panel.Controls.Add(_lblQuestion);
            _step2Panel.Controls.Add(_txtAnswer);
            _step2Panel.Controls.Add(_txtNewPassword);
            _step2Panel.Controls.Add(_txtConfirmPassword);
            _step2Panel.Controls.Add(_btnReset);
        }

        private void ContinueStep()
        {
            var username = (_txtUsername.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter your username.", "Forgot Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Use the same lockout policy to protect recovery attempts.
            if (LoginLockoutPolicy.IsLocked(out var remaining))
            {
                MessageBox.Show($"Too many failed attempts. Try again in {(int)Math.Ceiling(remaining.TotalSeconds)} seconds.",
                    "Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var info = AppData.UsersRepo.GetRecoveryInfo(username);
            if (info == null || !info.Value.IsActive)
            {
                // Avoid username enumeration.
                AppLogger.Warn($"Password recovery attempted for unknown/inactive username '{username}'.");
                MessageBox.Show("If your account is active, please contact the Admin for password assistance.",
                    "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }

            _targetUserId = info.Value.UserId;
            _targetRole = (info.Value.Role ?? string.Empty).Trim();

            if (_targetRole.Equals("Staff", StringComparison.OrdinalIgnoreCase))
            {
                // Staff flow: create reset request -> Admin approves.
                AppData.PasswordResetRequestsRepo.CreateRequest(_targetUserId);

                MessageBox.Show("A password reset request was sent to the Admin.\r\nPlease contact the Admin for the temporary password.",
                    "Request Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }

            // Admin flow: security question verification -> set new password
            if (string.IsNullOrWhiteSpace(info.Value.SecurityQuestion) || string.IsNullOrWhiteSpace(info.Value.SecurityAnswerHash))
            {
                MessageBox.Show("Recovery is not configured for this Admin account.\r\nPlease contact the system owner.",
                    "Recovery Not Configured", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            _lblQuestion.Text = info.Value.SecurityQuestion;
            _step2Panel.Visible = true;
            _btnReset.Visible = true;

            // Expand dialog to fit step2 neatly
            Height = 430;
            _txtAnswer.Focus();
        }

        private void ResetAdminPassword()
        {
            // Lockout check again
            if (LoginLockoutPolicy.IsLocked(out var remaining))
            {
                MessageBox.Show($"Too many failed attempts. Try again in {(int)Math.Ceiling(remaining.TotalSeconds)} seconds.",
                    "Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var answer = _txtAnswer.Text ?? string.Empty;
            bool ok = AppData.UsersRepo.VerifyRecoveryAnswer(_targetUserId, answer);

            if (!ok)
            {
                var attemptsLeft = LoginLockoutPolicy.RegisterFailure(out var lockedOut, out var lockRemaining);

                if (lockedOut)
                {
                    AppLogger.Warn($"Recovery lockout triggered for admin userId={_targetUserId}.");
                    MessageBox.Show($"Too many failed attempts. Recovery is blocked for {(int)Math.Ceiling(lockRemaining.TotalSeconds)} seconds.",
                        "Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show($"Incorrect security answer. Attempts left: {attemptsLeft}.",
                    "Recovery Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newPass = _txtNewPassword.Text ?? string.Empty;
            var confirm = _txtConfirmPassword.Text ?? string.Empty;

            if (newPass != confirm)
            {
                MessageBox.Show("Passwords do not match.", "Reset Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsStrongPassword(newPass))
            {
                MessageBox.Show("Password must be at least 8 characters and include uppercase, lowercase, number, and special character.",
                    "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Success: reset password (no forced change needed because admin sets it now)
            AppData.UsersRepo.ResetPassword(_targetUserId, newPass, mustChangePassword: false);

            LoginLockoutPolicy.Reset();
            AppLogger.Warn($"Admin password recovered via security question (userId={_targetUserId}).");

            MessageBox.Show("Your password has been reset. You can now login with your new password.",
                "Password Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private static bool IsStrongPassword(string password)
        {
            // Must be: 8+ chars, 1 uppercase, 1 lowercase, 1 number, 1 special char
            var pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$";
            return Regex.IsMatch(password ?? string.Empty, pattern);
        }
    }
}
