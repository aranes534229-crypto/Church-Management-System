using ChurchMS1.Models;
using ChurchMS1.Repositories;
using ChurchMS1.Security;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ChurchMS1.Views.Dialogs
{
    public sealed class FollowUpQueueDialog : Form
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly Button _btnResolve = new Button();
        private readonly Button _btnViewClient = new Button();
        private readonly Button _btnRefresh = new Button();
        private readonly Button _btnClose = new Button();

        private List<ClientFeedbackFollowUpItem> _items = new List<ClientFeedbackFollowUpItem>();

        public FollowUpQueueDialog()
        {
            Text = "Follow-up Queue";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(20, 10, 40);
            ForeColor = Color.White;
            ClientSize = new Size(900, 520);

            BuildUi();
            LoadQueue();
        }

        private void BuildUi()
        {
            var lblTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Comic Sans MS", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 16),
                Text = "Feedback Follow-up Queue"
            };

            var lblHelp = new Label
            {
                AutoSize = false,
                Font = new Font("Comic Sans MS", 9.5F),
                ForeColor = Color.FromArgb(220, 220, 230),
                Location = new Point(20, 48),
                Size = new Size(850, 36),
                Text = "These are feedback entries marked as needing follow-up. Resolve an item after the staff has contacted the client or completed the next action."
            };

            _grid.Location = new Point(20, 92);
            _grid.Size = new Size(860, 360);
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
            _grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(63, 49, 120),
                ForeColor = Color.White,
                Font = new Font("Comic Sans MS", 9.5F, FontStyle.Bold)
            };
            _grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(14, 8, 30),
                ForeColor = Color.White,
                Font = new Font("Comic Sans MS", 9.2F),
                SelectionBackColor = Color.FromArgb(120, 95, 215),
                SelectionForeColor = Color.White
            };
            _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) ViewSelectedClient(); };

            void StyleButton(Button b, string text, int x, Color back)
            {
                b.Text = text;
                b.Location = new Point(x, 468);
                b.Size = new Size(125, 34);
                b.BackColor = back;
                b.ForeColor = Color.White;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Font = new Font("Comic Sans MS", 9.5F, FontStyle.Bold);
                b.Cursor = Cursors.Hand;
            }

            StyleButton(_btnResolve, "Resolve", 370, Color.FromArgb(92, 72, 170));
            StyleButton(_btnViewClient, "View Client", 500, Color.FromArgb(70, 55, 110));
            StyleButton(_btnRefresh, "Refresh", 630, Color.FromArgb(70, 55, 110));
            StyleButton(_btnClose, "Close", 760, Color.FromArgb(60, 45, 90));

            _btnResolve.Click += (_, __) => ResolveSelected();
            _btnViewClient.Click += (_, __) => ViewSelectedClient();
            _btnRefresh.Click += (_, __) => LoadQueue();
            _btnClose.Click += (_, __) => Close();

            Controls.Add(lblTitle);
            Controls.Add(lblHelp);
            Controls.Add(_grid);
            Controls.Add(_btnResolve);
            Controls.Add(_btnViewClient);
            Controls.Add(_btnRefresh);
            Controls.Add(_btnClose);
        }

        private void LoadQueue()
        {
            _items = AppData.ClientFeedbackRepo.GetOpenFollowUps();

            _grid.DataSource = _items
                .Select(x => new
                {
                    FeedbackId = x.FeedbackId,
                    ClientId = x.ClientId,
                    Client = x.ClientName,
                    ServiceEvent = string.IsNullOrWhiteSpace(x.ServiceEventName) ? "N/A" : x.ServiceEventName,
                    Rating = x.Rating + "/5",
                    Channel = x.FeedbackChannel,
                    Comment = x.Comment,
                    RecordedAt = x.CreatedAt.ToString("MMM dd, yyyy hh:mm tt")
                })
                .ToList();

            if (_grid.Columns.Contains("FeedbackId")) _grid.Columns["FeedbackId"].Visible = false;
            if (_grid.Columns.Contains("ClientId")) _grid.Columns["ClientId"].Visible = false;
        }

        private ClientFeedbackFollowUpItem? GetSelectedItem()
        {
            if (_grid.CurrentRow == null) return null;
            var idVal = _grid.CurrentRow.Cells["FeedbackId"]?.Value;
            if (idVal == null) return null;
            if (!int.TryParse(idVal.ToString(), out int feedbackId)) return null;
            return _items.FirstOrDefault(x => x.FeedbackId == feedbackId);
        }

        private void ResolveSelected()
        {
            if (AppSession.CurrentUser == null) return;
            var item = GetSelectedItem();
            if (item == null)
            {
                MessageBox.Show("Please select a follow-up item first.", "Follow-up Queue", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ask = MessageBox.Show(
                "Mark this follow-up item as resolved?",
                "Follow-up Queue",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ask != DialogResult.Yes) return;

            bool ok = AppData.ClientFeedbackRepo.MarkFollowUpResolved(item.FeedbackId, AppSession.CurrentUser.Id);
            if (!ok)
            {
                MessageBox.Show("Unable to resolve the selected item.", "Follow-up Queue", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadQueue();
        }

        private void ViewSelectedClient()
        {
            var item = GetSelectedItem();
            if (item == null)
            {
                MessageBox.Show("Please select a follow-up item first.", "Follow-up Queue", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var client = AppData.ClientsRepo.GetById(item.ClientId);
            if (client == null)
            {
                MessageBox.Show("Client record not found.", "Follow-up Queue", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dlg = new ViewClientDialog(client);
            dlg.ShowDialog(this);
        }
    }
}
