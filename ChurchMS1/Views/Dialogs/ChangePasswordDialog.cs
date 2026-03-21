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
    /// Forces the user to change a temporary/reset password at login.
    /// </summary>
    public class ChangePasswordDialog : Form
    {
        private readonly int _userId;

        private readonly Guna2TextBox _txtNewPassword = new Guna2TextBox();
        private readonly Guna2TextBox _txtConfirm = new Guna2TextBox();
        private readonly Guna2Button _btnSave = new Guna2Button();

        public ChangePasswordDialog(int userId, string username)
        {
            _userId = userId;

            Text = "Change Password";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Size = new Size(420, 260);

            var title = new Label
            {
                Text = "Change Your Password",
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(18, 16)
            };

            var hint = new Label
            {
                Text = $"Account: {username}\nYou must change your password to continue.",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Location = new Point(18, 46)
            };

            _txtNewPassword.PlaceholderText = "New password";
            _txtNewPassword.PasswordChar = '●';
            _txtNewPassword.BorderRadius = 8;
            _txtNewPassword.Location = new Point(18, 96);
            _txtNewPassword.Size = new Size(360, 40);

            _txtConfirm.PlaceholderText = "Confirm password";
            _txtConfirm.PasswordChar = '●';
            _txtConfirm.BorderRadius = 8;
            _txtConfirm.Location = new Point(18, 146);
            _txtConfirm.Size = new Size(360, 40);

            _btnSave.Text = "Save";
            _btnSave.BorderRadius = 10;
            _btnSave.Size = new Size(140, 40);
            _btnSave.Location = new Point(238, 196);
            _btnSave.Click += (_, __) => Save();

            Controls.Add(title);
            Controls.Add(hint);
            Controls.Add(_txtNewPassword);
            Controls.Add(_txtConfirm);
            Controls.Add(_btnSave);
        }

        private void Save()
        {
            var p = _txtNewPassword.Text ?? string.Empty;
            var c = _txtConfirm.Text ?? string.Empty;

            if (p != c)
            {
                MessageBox.Show("Passwords do not match.", "Change Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsStrongPassword(p))
            {
                MessageBox.Show("Password must be at least 8 characters and include uppercase, lowercase, number, and special character.",
                    "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppData.UsersRepo.ResetPassword(_userId, p, mustChangePassword: false);
                AppLogger.Info($"Password changed after reset (userId={_userId})");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex, "Failed to change password");
                MessageBox.Show("Could not change password. Please try again.", "Change Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool IsStrongPassword(string password)
        {
            var pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$";
            return Regex.IsMatch(password ?? string.Empty, pattern);
        }
    }
}
