using ChurchMS1.Repositories;
using ChurchMS1.Security;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ChurchMS1.Views.Dialogs
{
    /// <summary>
    /// Admin-only viewer for pending staff reset requests.
    /// Approving issues a temporary password and forces staff to change it on next login.
    /// </summary>
    public class PasswordResetRequestsDialog : Form
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly Button _btnApprove = new Button();
        private readonly Button _btnReject = new Button();
        private readonly Button _btnRefresh = new Button();

        public PasswordResetRequestsDialog()
        {
            Text = "Password Reset Requests";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(640, 420);

            var title = new Label
            {
                Text = "Pending Requests",
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(14, 14)
            };

            _grid.Location = new Point(14, 46);
            _grid.Size = new Size(596, 280);
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            _btnApprove.Text = "Approve";
            _btnApprove.Location = new Point(14, 338);
            _btnApprove.Size = new Size(110, 34);
            _btnApprove.Click += (_, __) => ApproveSelected();

            _btnReject.Text = "Reject";
            _btnReject.Location = new Point(130, 338);
            _btnReject.Size = new Size(110, 34);
            _btnReject.Click += (_, __) => RejectSelected();

            _btnRefresh.Text = "Refresh";
            _btnRefresh.Location = new Point(500, 338);
            _btnRefresh.Size = new Size(110, 34);
            _btnRefresh.Click += (_, __) => LoadData();

            Controls.Add(title);
            Controls.Add(_grid);
            Controls.Add(_btnApprove);
            Controls.Add(_btnReject);
            Controls.Add(_btnRefresh);

            Shown += (_, __) => LoadData();
        }

        private void LoadData()
        {
            try
            {
                var data = AppData.PasswordResetRequestsRepo.GetPending()
                    .Select(x => new
                    {
                        x.Id,
                        x.Username,
                        x.FullName,
                        RequestedAt = x.RequestedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
                    })
                    .ToList();

                _grid.DataSource = data;

                if (_grid.Columns["Id"] != null)
                    _grid.Columns["Id"].HeaderText = "Request ID";
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex, "Failed to load password reset requests");
                MessageBox.Show("Could not load requests. Please try again.", "Requests",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedRequestId()
        {
            if (_grid.CurrentRow?.Cells["Id"]?.Value == null) return null;
            return Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);
        }

        private void ApproveSelected()
        {
            if (!AppSession.IsAdmin || AppSession.CurrentUser == null)
            {
                MessageBox.Show("Admin access required.", "Requests",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = GetSelectedRequestId();
            if (id == null)
            {
                MessageBox.Show("Please select a request.", "Requests",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Approve this request and issue a temporary password?",
                    "Approve", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var temp = AppData.PasswordResetRequestsRepo.ApproveAndIssueTempPassword(id.Value, AppSession.CurrentUser.Id);

                MessageBox.Show(
                    $"Temporary password issued:\r\n\r\n{temp}\r\n\r\nGive this password to the staff user.\r\nThey will be forced to change it at next login.",
                    "Approved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadData();
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex, "Failed to approve request");
                MessageBox.Show("Could not approve the request. Please try again.", "Approve",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RejectSelected()
        {
            if (!AppSession.IsAdmin || AppSession.CurrentUser == null)
            {
                MessageBox.Show("Admin access required.", "Requests",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = GetSelectedRequestId();
            if (id == null)
            {
                MessageBox.Show("Please select a request.", "Requests",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Reject this request?", "Reject",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                AppData.PasswordResetRequestsRepo.Reject(id.Value, AppSession.CurrentUser.Id);
                LoadData();
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex, "Failed to reject request");
                MessageBox.Show("Could not reject the request. Please try again.", "Reject",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
