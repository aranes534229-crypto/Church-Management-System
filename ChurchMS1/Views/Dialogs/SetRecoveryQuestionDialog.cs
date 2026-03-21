using ChurchMS1.Repositories;
using ChurchMS1.Security;
using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChurchMS1.Views.Dialogs
{
    /// <summary>
    /// Lets an Admin set/update their recovery question + answer.
    /// The answer is stored hashed (PBKDF2) and is compared case-insensitively.
    /// </summary>
    public class SetRecoveryQuestionDialog : Form
    {
        private readonly int _userId;

        private readonly Guna2TextBox _txtQuestion = new Guna2TextBox();
        private readonly Guna2TextBox _txtAnswer = new Guna2TextBox();
        private readonly Guna2TextBox _txtConfirm = new Guna2TextBox();
        private readonly Guna2Button _btnSave = new Guna2Button();

        public SetRecoveryQuestionDialog(int userId)
        {
            _userId = userId;

            Text = "Recovery Settings";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Size = new Size(460, 330);

            var title = new Label
            {
                Text = "Set Recovery Question",
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(18, 16)
            };

            var hint = new Label
            {
                Text = "Tip: Use a custom question and a long answer.\r\nAnswer is not case-sensitive.",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Location = new Point(18, 46)
            };

            _txtQuestion.PlaceholderText = "Security question (e.g., My recovery phrase is?)";
            _txtQuestion.BorderRadius = 8;
            _txtQuestion.Location = new Point(18, 92);
            _txtQuestion.Size = new Size(400, 40);

            _txtAnswer.PlaceholderText = "Security answer";
            _txtAnswer.BorderRadius = 8;
            _txtAnswer.Location = new Point(18, 142);
            _txtAnswer.Size = new Size(400, 40);

            _txtConfirm.PlaceholderText = "Confirm answer";
            _txtConfirm.BorderRadius = 8;
            _txtConfirm.Location = new Point(18, 192);
            _txtConfirm.Size = new Size(400, 40);

            _btnSave.Text = "Save";
            _btnSave.BorderRadius = 10;
            _btnSave.Size = new Size(140, 40);
            _btnSave.Location = new Point(278, 242);
            _btnSave.Click += (_, __) => Save();

            Controls.Add(title);
            Controls.Add(hint);
            Controls.Add(_txtQuestion);
            Controls.Add(_txtAnswer);
            Controls.Add(_txtConfirm);
            Controls.Add(_btnSave);
        }

        private void Save()
        {
            var q = _txtQuestion.Text ?? string.Empty;
            var a = _txtAnswer.Text ?? string.Empty;
            var c = _txtConfirm.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(q) || string.IsNullOrWhiteSpace(a))
            {
                MessageBox.Show("Please provide both a question and an answer.", "Recovery Settings",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!string.Equals(a.Trim(), c.Trim(), StringComparison.Ordinal))
            {
                MessageBox.Show("Answer confirmation does not match.", "Recovery Settings",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Keep it simple but not too weak
            if (a.Trim().Length < 6)
            {
                MessageBox.Show("Answer must be at least 6 characters.", "Recovery Settings",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppData.UsersRepo.SetRecoveryQuestion(_userId, q, a);
                AppLogger.Info($"Recovery question updated for userId={_userId}");

                MessageBox.Show("Recovery settings saved.", "Recovery Settings",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex, "Failed to save recovery settings");
                MessageBox.Show("Could not save recovery settings. Please try again.", "Recovery Settings",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
