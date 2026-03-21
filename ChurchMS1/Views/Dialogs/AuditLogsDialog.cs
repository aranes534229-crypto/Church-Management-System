using ChurchMS1.Models;
using ChurchMS1.Repositories;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ChurchMS1.Views.Dialogs
{
    public sealed class AuditLogsDialog : Form
    {
        private readonly TextBox _txtSearch = new TextBox();
        private readonly ComboBox _cmbAction = new ComboBox();
        private readonly ComboBox _cmbModule = new ComboBox();
        private readonly ComboBox _cmbDate = new ComboBox();
        private readonly Button _btnRefresh = new Button();
        private readonly Button _btnViewDetails = new Button();
        private readonly Button _btnClose = new Button();
        private readonly Label _lblCount = new Label();
        private readonly DataGridView _grid = new DataGridView();

        private List<AuditLogEntry> _items = new List<AuditLogEntry>();

        public AuditLogsDialog()
        {
            Text = "Audit Logs";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(20, 10, 40);
            ForeColor = Color.White;
            ClientSize = new Size(1180, 640);

            BuildUi();
            LoadLogs();
        }

        private void BuildUi()
        {
            var lblTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Comic Sans MS", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(22, 18),
                Text = "Audit Logs"
            };

            var lblHelp = new Label
            {
                AutoSize = false,
                Font = new Font("Comic Sans MS", 9.3F),
                ForeColor = Color.FromArgb(225, 225, 235),
                Location = new Point(22, 48),
                Size = new Size(1128, 34),
                Text = "Review important system activity such as login/logout, add, update, delete, booking completion, payment verification, feedback recording, and password reset actions."
            };

            BuildFilterLabel("Search", 22, 92);
            ConfigureTextBox(_txtSearch, 22, 118, 220);
            _txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadLogs();
                }
            };

            BuildFilterLabel("Action", 258, 92);
            ConfigureComboBox(_cmbAction, 258, 118, 180, new[]
            {
                "All Actions",
                "Add",
                "Update",
                "Delete",
                "Complete",
                "Reopen",
                "Verify",
                "Unverify",
                "Record Feedback",
                "Resolve Follow-up",
                "Request Reset",
                "Approve Reset",
                "Reject Reset",
                "Set Recovery Question",
                "Reset Password",
                "Login",
                "Logout"
            });

            BuildFilterLabel("Module", 454, 92);
            ConfigureComboBox(_cmbModule, 454, 118, 180, new[]
            {
                "All Modules",
                "Client",
                "User",
                "Service / Event",
                "Booking",
                "Payment",
                "Client Feedback",
                "Password Reset",
                "Security",
                "Session"
            });

            BuildFilterLabel("Date", 650, 92);
            ConfigureComboBox(_cmbDate, 650, 118, 140, new[]
            {
                "All Dates",
                "Today",
                "This Week",
                "This Month"
            });

            _btnRefresh.Text = "Refresh";
            StyleButton(_btnRefresh, 808, 114, 100, Color.FromArgb(92, 72, 170));
            _btnRefresh.Click += (_, __) => LoadLogs();

            _btnViewDetails.Text = "View Details";
            StyleButton(_btnViewDetails, 920, 114, 118, Color.FromArgb(70, 55, 110));
            _btnViewDetails.Click += (_, __) => ViewSelected();

            _btnClose.Text = "Close";
            StyleButton(_btnClose, 1050, 114, 96, Color.FromArgb(60, 45, 90));
            _btnClose.Click += (_, __) => Close();

            _cmbAction.SelectedIndexChanged += (_, __) => LoadLogs();
            _cmbModule.SelectedIndexChanged += (_, __) => LoadLogs();
            _cmbDate.SelectedIndexChanged += (_, __) => LoadLogs();

            _lblCount.AutoSize = true;
            _lblCount.Font = new Font("Comic Sans MS", 9.4F, FontStyle.Bold);
            _lblCount.ForeColor = Color.FromArgb(230, 230, 245);
            _lblCount.Location = new Point(24, 160);

            _grid.Location = new Point(22, 188);
            _grid.Size = new Size(1124, 420);
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.ReadOnly = true;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.RowHeadersVisible = false;
            _grid.BackgroundColor = Color.FromArgb(14, 8, 30);
            _grid.BorderStyle = BorderStyle.None;
            _grid.GridColor = Color.FromArgb(70, 60, 110);
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersHeight = 36;
            _grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(63, 49, 120),
                ForeColor = Color.White,
                Font = new Font("Comic Sans MS", 9.4F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            _grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(14, 8, 30),
                ForeColor = Color.White,
                Font = new Font("Comic Sans MS", 9.1F),
                SelectionBackColor = Color.FromArgb(120, 95, 215),
                SelectionForeColor = Color.White,
                WrapMode = DataGridViewTriState.False
            };
            _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) ViewSelected(); };

            Controls.Add(lblTitle);
            Controls.Add(lblHelp);
            Controls.Add(_lblCount);
            Controls.Add(_txtSearch);
            Controls.Add(_cmbAction);
            Controls.Add(_cmbModule);
            Controls.Add(_cmbDate);
            Controls.Add(_btnRefresh);
            Controls.Add(_btnViewDetails);
            Controls.Add(_btnClose);
            Controls.Add(_grid);
        }

        private void BuildFilterLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                AutoSize = true,
                Font = new Font("Comic Sans MS", 9.3F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(x, y),
                Text = text
            });
        }

        private static void ConfigureTextBox(TextBox box, int x, int y, int width)
        {
            box.Location = new Point(x, y);
            box.Size = new Size(width, 31);
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Font = new Font("Comic Sans MS", 9.4F);
            box.BackColor = Color.FromArgb(30, 20, 55);
            box.ForeColor = Color.White;
        }

        private static void ConfigureComboBox(ComboBox combo, int x, int y, int width, IEnumerable<string> items)
        {
            combo.Location = new Point(x, y);
            combo.Size = new Size(width, 31);
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Font = new Font("Comic Sans MS", 9.2F);
            combo.BackColor = Color.FromArgb(30, 20, 55);
            combo.ForeColor = Color.White;
            combo.Items.AddRange(items.Cast<object>().ToArray());
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        private static void StyleButton(Button button, int x, int y, int width, Color backColor)
        {
            button.Location = new Point(x, y);
            button.Size = new Size(width, 36);
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Comic Sans MS", 9.2F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void LoadLogs()
        {
            string keyword = _txtSearch.Text.Trim();
            string action = _cmbAction.SelectedItem?.ToString() == "All Actions" ? string.Empty : (_cmbAction.SelectedItem?.ToString() ?? string.Empty);
            string module = _cmbModule.SelectedItem?.ToString() == "All Modules" ? string.Empty : (_cmbModule.SelectedItem?.ToString() ?? string.Empty);
            (DateTime? startAt, DateTime? endAt) = GetDateRange();

            _items = AppData.AuditLogsRepo.GetRecent(500, keyword, action, module, startAt, endAt);
            _lblCount.Text = $"Showing {_items.Count:N0} audit entr{(_items.Count == 1 ? "y" : "ies")}";

            _grid.DataSource = _items
                .Select(x => new
                {
                    Id = x.Id,
                    Time = x.CreatedAt == DateTime.MinValue ? string.Empty : x.CreatedAt.ToString("MMM dd, yyyy hh:mm tt"),
                    User = string.IsNullOrWhiteSpace(x.UserDisplayName) ? "System" : x.UserDisplayName,
                    Action = x.Action,
                    Module = x.EntityType,
                    Record = string.IsNullOrWhiteSpace(x.EntityName) ? (x.EntityId.HasValue ? $"#{x.EntityId.Value}" : string.Empty) : x.EntityName,
                    Details = Shorten(x.Details, 120)
                })
                .ToList();

            if (_grid.Columns.Contains("Id")) _grid.Columns["Id"].Visible = false;
            if (_grid.Columns.Contains("Details")) _grid.Columns["Details"].FillWeight = 220;
            if (_grid.Columns.Contains("Time")) _grid.Columns["Time"].FillWeight = 95;
            if (_grid.Columns.Contains("User")) _grid.Columns["User"].FillWeight = 90;
            if (_grid.Columns.Contains("Action")) _grid.Columns["Action"].FillWeight = 75;
            if (_grid.Columns.Contains("Module")) _grid.Columns["Module"].FillWeight = 88;
            if (_grid.Columns.Contains("Record")) _grid.Columns["Record"].FillWeight = 110;
        }

        private (DateTime? StartAt, DateTime? EndAt) GetDateRange()
        {
            string choice = _cmbDate.SelectedItem?.ToString() ?? "All Dates";
            DateTime today = DateTime.Today;

            return choice switch
            {
                "Today" => (today, today.AddDays(1)),
                "This Week" => (StartOfWeek(today), StartOfWeek(today).AddDays(7)),
                "This Month" => (new DateTime(today.Year, today.Month, 1), new DateTime(today.Year, today.Month, 1).AddMonths(1)),
                _ => (null, null)
            };
        }

        private static DateTime StartOfWeek(DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.Date.AddDays(-1 * diff);
        }

        private AuditLogEntry? GetSelectedItem()
        {
            if (_grid.CurrentRow == null) return null;
            object? idVal = _grid.CurrentRow.Cells["Id"]?.Value;
            if (idVal == null || !int.TryParse(idVal.ToString(), out int id)) return null;
            return _items.FirstOrDefault(x => x.Id == id);
        }

        private void ViewSelected()
        {
            var item = GetSelectedItem();
            if (item == null)
            {
                MessageBox.Show("Please select an audit log entry first.", "Audit Logs", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new Form
            {
                Text = "Audit Log Details",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(20, 10, 40),
                ForeColor = Color.White,
                ClientSize = new Size(760, 430)
            };

            var title = new Label
            {
                AutoSize = true,
                Font = new Font("Comic Sans MS", 12.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(18, 16),
                Text = item.Action + " • " + item.EntityType
            };

            var meta = new Label
            {
                AutoSize = false,
                Font = new Font("Comic Sans MS", 9.1F),
                ForeColor = Color.FromArgb(230, 230, 245),
                Location = new Point(20, 52),
                Size = new Size(718, 72),
                Text =
                    $"Time: {item.CreatedAt:MMM dd, yyyy hh:mm tt}\r\n" +
                    $"User: {(string.IsNullOrWhiteSpace(item.UserDisplayName) ? "System" : item.UserDisplayName)}\r\n" +
                    $"Record: {(string.IsNullOrWhiteSpace(item.EntityName) ? (item.EntityId.HasValue ? $"#{item.EntityId.Value}" : "N/A") : item.EntityName)}"
            };

            var details = new TextBox
            {
                Location = new Point(20, 134),
                Size = new Size(718, 236),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 10F),
                BackColor = Color.FromArgb(14, 8, 30),
                ForeColor = Color.White,
                Text = string.IsNullOrWhiteSpace(item.Details) ? "No additional details recorded." : item.Details.Replace("; ", ";\r\n")
            };

            var close = new Button
            {
                Text = "Close",
                Location = new Point(630, 382),
                Size = new Size(108, 34),
                BackColor = Color.FromArgb(92, 72, 170),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Comic Sans MS", 9.2F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            close.FlatAppearance.BorderSize = 0;
            close.Click += (_, __) => dlg.Close();

            dlg.Controls.Add(title);
            dlg.Controls.Add(meta);
            dlg.Controls.Add(details);
            dlg.Controls.Add(close);
            dlg.ShowDialog(this);
        }

        private static string Shorten(string value, int max)
        {
            value = (value ?? string.Empty).Replace("\r", " ").Replace("\n", " ").Trim();
            if (value.Length <= max) return value;
            return value.Substring(0, max - 3).TrimEnd() + "...";
        }
    }
}
