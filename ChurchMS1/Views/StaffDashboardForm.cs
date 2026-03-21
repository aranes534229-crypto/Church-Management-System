using ChurchMS1.Models;
using ChurchMS1.Repositories;
using ChurchMS1.Security;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using ChurchMS1.Views.Dialogs;

using ServiceEventItem = ChurchMS1.Models.ServiceEventItem;

namespace ChurchMS1.Views
{
    public sealed partial class StaffDashboardForm : Form
    {
        
        // Premium button icons (cached)
        private Image? _iconCheck;
        private Image? _iconUndo;
        private readonly Guna2Button _btnFollowUps = new Guna2Button();
        private readonly Guna2Panel _panelFollowUps = new Guna2Panel();
        private readonly DataGridView _gridFollowUps = new DataGridView();
        private readonly Guna2Button _btnResolveFollowUp = new Guna2Button();
        private readonly Guna2Button _btnViewFollowUp = new Guna2Button();
        private readonly Label _lblFollowUpsEmpty = new Label();
        private readonly List<ClientFeedbackFollowUpItem> _followUpItems = new List<ClientFeedbackFollowUpItem>();
        private TableLayoutPanel? _bottomDashboardRow;
        // (Removed) Redundant filter wrapper animation state.

public StaffDashboardForm()
        {
            bool designMode = (LicenseManager.UsageMode == LicenseUsageMode.Designtime);

            if (!designMode)
            {
                RoleGuard.RequireLogin(this);
            }

            StartPosition = FormStartPosition.CenterScreen;
            Text = "StaffDashboardForm";
            BackColor = Color.White;
            MinimumSize = new Size(1180, 720);

            InitializeComponent();

            if (!designMode)
            {
                SetActiveNav(_btnDashboard);

                WireEvents();

                _sidebar.Resize += Sidebar_Resize;
                _header.Paint += Header_Paint;
                PlaceLogout();

                Shown += StaffDashboardForm_Shown;
                Activated += (_, __) => RefreshDashboard();

                if (_lblSidebarWho != null)
                {
                    _lblSidebarWho.Text = AppSession.CurrentUser != null && !string.IsNullOrWhiteSpace(AppSession.CurrentUser.FullName)
                        ? AppSession.CurrentUser.FullName
                        : "Staff User";
                }

                WireDashboardInteractions();

                WireTaskCompletionInteractions();

                WireTaskFilterInteractions();

                ConfigureFollowUpsButton();
                ConfigureInlineFollowUpsSection();
                ApplyPremiumTaskHeaderUI();
            }
        }

        private void ConfigureFollowUpsButton()
        {
            if (_panelTasks == null) return;

            _btnFollowUps.Text = "Refresh Follow-ups";
            _btnFollowUps.Font = new Font("Comic Sans MS", 9.5F, FontStyle.Bold);
            _btnFollowUps.FillColor = Color.FromArgb(70, 55, 110);
            _btnFollowUps.ForeColor = Color.White;
            _btnFollowUps.BorderRadius = 16;
            _btnFollowUps.BorderThickness = 1;
            _btnFollowUps.BorderColor = Color.FromArgb(90, 255, 255, 255);
            _btnFollowUps.Size = new Size(190, 34);
            _btnFollowUps.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnFollowUps.Margin = new Padding(0);
            _btnFollowUps.HoverState.FillColor = Color.FromArgb(92, 72, 170);
            _btnFollowUps.HoverState.BorderColor = Color.FromArgb(130, 255, 255, 255);
            _btnFollowUps.Animated = true;
            _btnFollowUps.Cursor = Cursors.Hand;
            _btnFollowUps.ShadowDecoration.Enabled = true;
            _btnFollowUps.ShadowDecoration.BorderRadius = 16;
            _btnFollowUps.ShadowDecoration.Depth = 10;
            _btnFollowUps.ShadowDecoration.Color = Color.FromArgb(22, 0, 0, 0);

            if (!_panelTasks.Controls.Contains(_btnFollowUps))
                _panelTasks.Controls.Add(_btnFollowUps);

            _btnFollowUps.Click -= BtnFollowUps_Click;
            _btnFollowUps.Click += BtnFollowUps_Click;

            _panelTasks.Resize += (_, __) => PlaceFollowUpsButton();
            PlaceFollowUpsButton();
        }

        private void BtnFollowUps_Click(object? sender, EventArgs e)
        {
            RefreshDashboard();
            if (_gridFollowUps.Visible)
            {
                _gridFollowUps.Focus();
            }
        }


        private void ConfigureInlineFollowUpsSection()
        {
            try
            {
                if (_content == null || _bottomDashboardRow != null) return;

                TableLayoutPanel? root = _content.Controls.OfType<TableLayoutPanel>().FirstOrDefault();
                if (root == null) return;

                root.SuspendLayout();
                if (root.Controls.Contains(_panelRecent))
                    root.Controls.Remove(_panelRecent);

                _bottomDashboardRow = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 1,
                    Margin = new Padding(0),
                    Padding = new Padding(0),
                    BackColor = Color.White
                };
                _bottomDashboardRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                _bottomDashboardRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                _bottomDashboardRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                SetupSectionPanel(_panelFollowUps, "Client Follow-ups");

                StyleGrid(_gridFollowUps);
                _gridFollowUps.Dock = DockStyle.Fill;
                _gridFollowUps.CellDoubleClick += (_, e) =>
                {
                    if (e.RowIndex >= 0) ViewSelectedFollowUpClient();
                };
                _gridFollowUps.SelectionChanged += (_, __) => UpdateFollowUpButtonsState();
                _panelFollowUps.Controls.Add(_gridFollowUps);

                _lblFollowUpsEmpty.Dock = DockStyle.Fill;
                _lblFollowUpsEmpty.TextAlign = ContentAlignment.MiddleCenter;
                _lblFollowUpsEmpty.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Italic);
                _lblFollowUpsEmpty.ForeColor = Color.FromArgb(210, 210, 210);
                _lblFollowUpsEmpty.BackColor = Color.Transparent;
                _lblFollowUpsEmpty.Text = "No open follow-ups yet.";
                _lblFollowUpsEmpty.Visible = false;
                _panelFollowUps.Controls.Add(_lblFollowUpsEmpty);
                _lblFollowUpsEmpty.BringToFront();

                StyleFollowUpActionButton(_btnResolveFollowUp, "Resolve", Color.FromArgb(92, 72, 170), 96);
                StyleFollowUpActionButton(_btnViewFollowUp, "View", Color.FromArgb(70, 55, 110), 84);
                _btnResolveFollowUp.Click += (_, __) => ResolveSelectedFollowUp();
                _btnViewFollowUp.Click += (_, __) => ViewSelectedFollowUpClient();
                _panelFollowUps.Controls.Add(_btnResolveFollowUp);
                _panelFollowUps.Controls.Add(_btnViewFollowUp);

                _panelFollowUps.Resize += (_, __) => PlaceFollowUpActionButtons();
                _bottomDashboardRow.Controls.Add(_panelFollowUps, 0, 0);
                _bottomDashboardRow.Controls.Add(_panelRecent, 1, 0);
                root.Controls.Add(_bottomDashboardRow, 0, 2);

                PlaceFollowUpActionButtons();
                UpdateFollowUpButtonsState();
                root.ResumeLayout();
            }
            catch
            {
                // keep dashboard stable
            }
        }

        private void StyleFollowUpActionButton(Guna2Button button, string text, Color fill, int width)
        {
            button.Text = text;
            button.Font = new Font("Comic Sans MS", 8.75F, FontStyle.Bold);
            button.FillColor = fill;
            button.ForeColor = Color.White;
            button.BorderRadius = 16;
            button.BorderThickness = 1;
            button.BorderColor = Color.FromArgb(90, 255, 255, 255);
            button.Size = new Size(width, 34);
            button.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button.Margin = new Padding(0);
            button.HoverState.FillColor = Color.FromArgb(120, 95, 215);
            button.HoverState.BorderColor = Color.FromArgb(130, 255, 255, 255);
            button.Animated = true;
            button.Cursor = Cursors.Hand;
            button.ShadowDecoration.Enabled = true;
            button.ShadowDecoration.BorderRadius = 16;
            button.ShadowDecoration.Depth = 10;
            button.ShadowDecoration.Color = Color.FromArgb(22, 0, 0, 0);
        }

        private void PlaceFollowUpActionButtons()
        {
            if (_panelFollowUps == null) return;

            int top = 12;
            int gap = 8;
            int paddingRight = 16;

            _btnViewFollowUp.Left = _panelFollowUps.Width - paddingRight - _btnViewFollowUp.Width;
            _btnViewFollowUp.Top = top;
            _btnResolveFollowUp.Left = _btnViewFollowUp.Left - gap - _btnResolveFollowUp.Width;
            _btnResolveFollowUp.Top = top;

            _btnResolveFollowUp.BringToFront();
            _btnViewFollowUp.BringToFront();
        }

        private void UpdateFollowUpButtonsState()
        {
            bool hasSelection = GetSelectedFollowUpItem() != null;
            _btnResolveFollowUp.Enabled = hasSelection;
            _btnViewFollowUp.Enabled = hasSelection;
        }

        private void LoadInlineFollowUps()
        {
            try
            {
                _followUpItems.Clear();
                _followUpItems.AddRange(AppData.ClientFeedbackRepo.GetOpenFollowUps());

                _gridFollowUps.AutoGenerateColumns = true;
                _gridFollowUps.DataSource = _followUpItems
                    .Select(x => new
                    {
                        FeedbackId = x.FeedbackId,
                        ClientId = x.ClientId,
                        BookingId = x.BookingId,
                        Client = x.ClientName,
                        ServiceEvent = string.IsNullOrWhiteSpace(x.ServiceEventName) ? "N/A" : x.ServiceEventName,
                        Rating = x.Rating + "/5",
                        Channel = x.FeedbackChannel,
                        Comment = x.Comment,
                        RecordedAt = x.CreatedAt.ToString("MMM dd, yyyy hh:mm tt")
                    })
                    .ToList();

                if (_gridFollowUps.Columns.Contains("FeedbackId")) _gridFollowUps.Columns["FeedbackId"].Visible = false;
                if (_gridFollowUps.Columns.Contains("ClientId")) _gridFollowUps.Columns["ClientId"].Visible = false;
                if (_gridFollowUps.Columns.Contains("BookingId")) _gridFollowUps.Columns["BookingId"].Visible = false;
                if (_gridFollowUps.Columns.Contains("RecordedAt")) _gridFollowUps.Columns["RecordedAt"].HeaderText = "Recorded";

                _lblFollowUpsEmpty.Text = _followUpItems.Count == 0
                    ? "No open follow-ups yet. Feedback marked for follow-up will appear here."
                    : string.Empty;
                _lblFollowUpsEmpty.Visible = _followUpItems.Count == 0;
                if (_lblFollowUpsEmpty.Visible) _lblFollowUpsEmpty.BringToFront();

                Label? title = _panelFollowUps.Controls.OfType<Label>().FirstOrDefault();
                if (title != null)
                    title.Text = _followUpItems.Count > 0 ? $"Client Follow-ups ({_followUpItems.Count})" : "Client Follow-ups";

                PlaceFollowUpActionButtons();
                UpdateFollowUpButtonsState();
            }
            catch
            {
                _lblFollowUpsEmpty.Text = "Unable to load follow-up items.";
                _lblFollowUpsEmpty.Visible = true;
                _lblFollowUpsEmpty.BringToFront();
                PlaceFollowUpActionButtons();
            }
        }

        private ClientFeedbackFollowUpItem? GetSelectedFollowUpItem()
        {
            try
            {
                if (_gridFollowUps == null || _gridFollowUps.CurrentRow == null) return null;
                var val = _gridFollowUps.CurrentRow.Cells["FeedbackId"]?.Value;
                if (val == null) return null;
                if (!int.TryParse(val.ToString(), out int feedbackId)) return null;
                return _followUpItems.FirstOrDefault(x => x.FeedbackId == feedbackId);
            }
            catch
            {
                return null;
            }
        }

        private void ResolveSelectedFollowUp()
        {
            try
            {
                if (AppSession.CurrentUser == null) return;

                var item = GetSelectedFollowUpItem();
                if (item == null) return;

                var ask = MessageBox.Show(
                    "Mark this follow-up item as resolved?",
                    "Client Follow-ups",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (ask != DialogResult.Yes) return;

                bool ok = AppData.ClientFeedbackRepo.MarkFollowUpResolved(item.FeedbackId, AppSession.CurrentUser.Id);
                if (!ok)
                {
                    MessageBox.Show("Unable to resolve the selected follow-up item.", "Client Follow-ups", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                RefreshDashboard();
            }
            catch
            {
                // keep dashboard stable
            }
        }

        private void ViewSelectedFollowUpClient()
        {
            try
            {
                var item = GetSelectedFollowUpItem();
                if (item == null) return;

                var client = AppData.ClientsRepo.GetById(item.ClientId);
                if (client == null)
                {
                    MessageBox.Show("Client record not found.", "Client Follow-ups", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var dlg = new ViewClientDialog(client);
                dlg.ShowDialog(this);
            }
            catch
            {
                // keep dashboard stable
            }
        }

        private void ApplyPremiumTaskHeaderUI()
        {
            try
            {
                if (_btnToggleDone != null)
                {
                    _iconCheck ??= CreateCheckIcon(18, Color.White);
                    _iconUndo ??= CreateUndoIcon(18, Color.White);
                    _btnToggleDone.Image = _iconCheck;
                    _btnToggleDone.ImageAlign = HorizontalAlignment.Left;
                    _btnToggleDone.TextAlign = HorizontalAlignment.Center;
                    _btnToggleDone.TextOffset = new Point(6, 0);
                    _btnToggleDone.ImageOffset = new Point(8, 0);
                }

                // Keep the dropdown list consistent with the dashboard dark theme.
                if (_cmbTaskFilter != null)
                    ApplyComboDropdownTheme(_cmbTaskFilter);

                // Ensure placements are correct on first load
                if (_panelTasks != null)
                {
                    _panelTasks.Resize += (_, __) => PlaceTaskFilter();
                    _panelTasks.Resize += (_, __) => PlaceToggleDoneButton();
                    _panelTasks.Resize += (_, __) => PlaceFollowUpsButton();
                    PlaceTaskFilter();
                    PlaceToggleDoneButton();
                    PlaceFollowUpsButton();
                }
            }
            catch
            {
                // never break the dashboard for UI polish
            }
        }

        private void WireTaskCompletionInteractions()
        {
            if (_btnToggleDone != null)
            {
                _btnToggleDone.Click += (_, __) => ToggleSelectedBookingCompletion();
            }

            if (_panelTasks != null)
            {
                _panelTasks.Resize += (_, __) => PlaceToggleDoneButton();
                PlaceToggleDoneButton();
            }

            if (_gridTasks != null)
            {
                _gridTasks.SelectionChanged += (_, __) => UpdateToggleDoneButtonText();
            }
        }
        private void WireTaskFilterInteractions()
        {
            if (_cmbTaskFilter != null)
            {
                _cmbTaskFilter.SelectedIndexChanged += (_, __) => RefreshDashboard();
            }

            if (_panelTasks != null)
            {
                _panelTasks.Resize += (_, __) => PlaceTaskFilter();
                PlaceTaskFilter();
            }
        }

        private void PlaceTaskFilter()
        {
            if (_panelTasks == null) return;

            // Single filter control (keep consistent with overall system layout)
            if (_cmbTaskFilter == null) return;
            _cmbTaskFilter.Top = 14;
            _cmbTaskFilter.Left = 260;
            _cmbTaskFilter.BringToFront();
        }

        private string GetTaskFilter()
        {
            try
            {
                if (_cmbTaskFilter == null || _cmbTaskFilter.SelectedItem == null) return "All";
                return _cmbTaskFilter.SelectedItem.ToString() ?? "All";
            }
            catch { return "All"; }
        }


        private void PlaceToggleDoneButton()
        {
            if (_panelTasks == null || _btnToggleDone == null) return;

            int paddingRight = 16;
            int top = 14;

            _btnToggleDone.Left = _panelTasks.Width - paddingRight - _btnToggleDone.Width;
            _btnToggleDone.Top = top;
            _btnToggleDone.BringToFront();
        }

        private void PlaceFollowUpsButton()
        {
            if (_panelTasks == null || _btnToggleDone == null) return;

            int gap = 10;
            int top = 14;

            _btnFollowUps.Left = _btnToggleDone.Left - gap - _btnFollowUps.Width;
            _btnFollowUps.Top = top;
            _btnFollowUps.BringToFront();
        }

        private void UpdateToggleDoneButtonText()
        {
            if (_btnToggleDone == null) return;

            var booking = TryGetSelectedBooking();
            if (booking == null)
            {
                _btnToggleDone.Enabled = false;
                _btnToggleDone.Text = "Mark Done";
                if (_iconCheck == null) _iconCheck = CreateCheckIcon(18, Color.White);
                _btnToggleDone.Image = _iconCheck;
                return;
            }

            _btnToggleDone.Enabled = true;
            _btnToggleDone.Text = booking.IsCompleted ? "Undo" : "Mark Done";
            // Swap icon to match action (check = mark done, undo = revert)
            if (_iconCheck == null) _iconCheck = CreateCheckIcon(18, Color.White);
            if (_iconUndo == null) _iconUndo = CreateUndoIcon(18, Color.White);
            _btnToggleDone.Image = booking.IsCompleted ? _iconUndo : _iconCheck;
            // Swap icon to match action (check = mark done, undo = revert)
            if (_iconCheck == null) _iconCheck = CreateCheckIcon(18, Color.White);
            if (_iconUndo == null) _iconUndo = CreateUndoIcon(18, Color.White);
            _btnToggleDone.Image = booking.IsCompleted ? _iconUndo : _iconCheck;
        }

        private void UpdateFollowUpsButtonText()
        {
            try
            {
                int count = AppData.ClientFeedbackRepo.GetOpenFollowUpCount();
                _btnFollowUps.Text = count > 0 ? $"Refresh Follow-ups ({count})" : "Refresh Follow-ups";
            }
            catch
            {
                _btnFollowUps.Text = "Refresh Follow-ups";
            }
        }

        private Booking? TryGetSelectedBooking()
        {
            try
            {
                if (_gridTasks == null || _gridTasks.CurrentRow == null) return null;
                var row = _gridTasks.CurrentRow;
                var val = row.Cells["BookingId"]?.Value;
                if (val == null) return null;

                if (!int.TryParse(val.ToString(), out int id)) return null;
                return AppData.BookingsRepo.GetById(id);
            }
            catch
            {
                return null;
            }
        }

        private void ToggleSelectedBookingCompletion()
        {
            try
            {
                if (!AppSession.IsStaff || AppSession.CurrentUser == null) return;
                int actorId = AppSession.CurrentUser.Id;

                var booking = TryGetSelectedBooking();
                if (booking == null) return;

                bool newValue = !booking.IsCompleted;
                bool saved = AppData.BookingsRepo.SetCompleted(booking.Id, actorId, newValue);
                if (!saved)
                {
                    MessageBox.Show("Unable to update the selected booking.", "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (newValue && !AppData.ClientFeedbackRepo.HasFeedbackForBooking(booking.Id))
                {
                    var ask = MessageBox.Show(
                        "Booking marked as done. Would you like to record client feedback now?",
                        "Client Feedback",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (ask == DialogResult.Yes)
                    {
                        using var dlg = new CaptureFeedbackDialog(AppData.BookingsRepo.GetById(booking.Id) ?? booking);
                        if (dlg.ShowDialog(this) == DialogResult.OK && dlg.FeedbackSaved)
                        {
                            MessageBox.Show("Client feedback saved successfully.", "Client Feedback", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                RefreshDashboard();
            }
            catch
            {
                // keep dashboard stable
            }
        }

        private void StaffDashboardForm_Shown(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void SetActiveNav(Guna2Button active)
        {
            Guna2Button[] all =
            {
                _btnDashboard, _btnClients, _btnServicesEvents, _btnPayments, _btnReports, _btnLogout
            };

            for (int i = 0; i < all.Length; i++)
            {
                Guna2Button b = all[i];
                if (b == null) continue;

                b.FillColor = Color.Transparent;
                b.ForeColor = Color.White;
                b.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold);
                b.HoverState.FillColor = Color.Transparent;
            }

            // ✅ Reset dashboard IMG background every time
            if (_pbDashboardIcon != null)
                _pbDashboardIcon.BackColor = Color.Transparent;

            if (active == null) return;

            active.FillColor = SystemColors.ActiveCaption;
            active.ForeColor = Color.White;
            active.Font = new Font("Comic Sans MS", 12F, FontStyle.Bold);
            active.HoverState.FillColor = SystemColors.ActiveCaption;

            // ✅ If Dashboard is active, match IMG background to button
            if (active == _btnDashboard && _pbDashboardIcon != null)
                _pbDashboardIcon.BackColor = SystemColors.ActiveCaption;
        }

        private void Sidebar_Resize(object sender, EventArgs e)
        {
            PlaceLogout();
        }

        private void PlaceLogout()
        {
            if (_sidebar == null || _btnLogout == null) return;

            int top = _sidebar.Height - _btnLogout.Height - 17;
            _btnLogout.Top = top;

            if (_pbLogout != null)
            {
                _pbLogout.Top = top + 4;
            }
        }

        private void Header_Paint(object sender, PaintEventArgs e)
        {
            if (_header == null) return;

            using (Pen pen = new Pen(Color.FromArgb(0, 0, 0), 2))
            {
                e.Graphics.DrawLine(pen, 0, _header.Height - 1, _header.Width, _header.Height - 1);
            }
        }

        private void StyleGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.ReadOnly = true;

            grid.BackgroundColor = Color.FromArgb(14, 8, 30);
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(70, 60, 110);

            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.EnableHeadersVisualStyles = false;

            DataGridViewCellStyle header = new DataGridViewCellStyle();
            header.BackColor = Color.FromArgb(63, 49, 120);
            header.ForeColor = Color.White;
            header.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
            header.Alignment = DataGridViewContentAlignment.MiddleLeft;
            header.WrapMode = DataGridViewTriState.False;
            grid.ColumnHeadersDefaultCellStyle = header;

            DataGridViewCellStyle cell = new DataGridViewCellStyle();
            cell.BackColor = Color.FromArgb(14, 8, 30);
            cell.ForeColor = Color.White;
            cell.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular);
            cell.SelectionBackColor = Color.FromArgb(120, 95, 215);
            cell.SelectionForeColor = Color.White;
            cell.Padding = new Padding(2, 0, 2, 0);
            grid.DefaultCellStyle = cell;

            DataGridViewCellStyle alt = new DataGridViewCellStyle(cell);
            alt.BackColor = Color.FromArgb(18, 10, 36);
            grid.AlternatingRowsDefaultCellStyle = alt;

            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowTemplate.Height = 30;
            grid.ScrollBars = ScrollBars.Vertical;
        }

        private void WireEvents()
        {
            _btnDashboard.Click += (s, e) =>
            {
                SetActiveNav(_btnDashboard);
                RefreshDashboard();
            };

            _btnClients.Click += (s, e) =>
            {
                SetActiveNav(_btnClients);
                new ManageClientsForm().Show();
                Hide();
            };

            _btnServicesEvents.Click += (s, e) =>
            {
                SetActiveNav(_btnServicesEvents);
                new ServiceEventsForm().Show();
                Hide();
            };

            _btnPayments.Click += (s, e) =>
            {
                SetActiveNav(_btnPayments);
                new PaymentsForm().Show();
                Hide();
            };

            _btnReports.Click += (s, e) =>
            {
                SetActiveNav(_btnReports);
                new ReportsForm().Show();
                Hide();
            };

            _btnLogout.Click += (s, e) =>
            {
                SetActiveNav(_btnLogout);
                AppSession.SignOut();
                new LoginForm().Show();
                Hide();
            };
        }

        /// <summary>
        /// Makes the Staff Dashboard fully functional (quick actions + detail viewing).
        /// - KPI cards navigate to relevant screens
        /// - Double-click / Enter opens details for the selected booking/payment
        /// </summary>
        private void WireDashboardInteractions()
        {
            void MakeClickable(Control c, Action action)
            {
                if (c == null) return;
                c.Cursor = Cursors.Hand;
                c.Click += (_, __) => action();
                foreach (Control child in c.Controls)
                {
                    child.Cursor = Cursors.Hand;
                    child.Click += (_, __) => action();
                }
            }

            // KPI quick access (matches your system flow)
            MakeClickable(_kpiTasks, () => { new ServiceEventsForm().Show(); Hide(); });
            MakeClickable(_kpiBookings, () => { new ServiceEventsForm().Show(); Hide(); });
            MakeClickable(_kpiClients, () => { new ManageClientsForm().Show(); Hide(); });

            // Grid interactions
            if (_gridTasks != null)
            {
                _gridTasks.CellDoubleClick += (_, e) =>
                {
                    if (e.RowIndex < 0) return;
                    OpenSelectedBooking();
                };
                _gridTasks.KeyDown += (_, e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        e.Handled = true;
                        OpenSelectedBooking();
                    }
                };
            }

            if (_gridRecent != null)
            {
                _gridRecent.CellDoubleClick += (_, e) =>
                {
                    if (e.RowIndex < 0) return;
                    OpenSelectedPayment();
                };
                _gridRecent.KeyDown += (_, e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        e.Handled = true;
                        OpenSelectedPayment();
                    }
                };
            }
        }

        private void OpenSelectedBooking()
        {
            try
            {
                if (_gridTasks == null || _gridTasks.CurrentRow == null) return;
                var row = _gridTasks.CurrentRow;
                var val = row.Cells["BookingId"]?.Value;
                if (val == null) return;

                if (!int.TryParse(val.ToString(), out int id)) return;
                var booking = AppData.BookingsRepo.GetById(id);
                if (booking == null) return;

                new ViewBookingDialog(booking).ShowDialog(this);
            }
            catch
            {
                // avoid crashing the dashboard if a row is malformed
            }
        }

        private void OpenSelectedPayment()
        {
            try
            {
                if (_gridRecent == null || _gridRecent.CurrentRow == null) return;
                var row = _gridRecent.CurrentRow;
                var val = row.Cells["PaymentId"]?.Value;
                if (val == null) return;

                if (!int.TryParse(val.ToString(), out int id)) return;
                var payment = AppData.PaymentsRepo.GetById(id);
                if (payment == null) return;

                new ViewPaymentDialog(payment).ShowDialog(this);
            }
            catch
            {
                // avoid crashing the dashboard if a row is malformed
            }
        }

        private void RefreshDashboard()
        {
            if (!AppSession.IsStaff)
            {
                new AdminDashboardForm().Show();
                Hide();
                return;
            }

            int userId = AppSession.CurrentUser != null ? AppSession.CurrentUser.Id : 0;

            List<Client> clients = AppData.ClientsRepo.GetAll();
            List<ServiceEventItem> items = AppData.ServiceEventsRepo.GetAll();
            List<Booking> bookings = userId <= 0 ? new List<Booking>() : AppData.BookingsRepo.GetForStaff(userId, true);
            List<Payment> payments = userId <= 0 ? new List<Payment>() : AppData.PaymentsRepo.GetByCreator(userId);

            Dictionary<int, string> clientById = clients.ToDictionary(x => x.Id, x => x.FullName);
            Dictionary<int, string> itemById = items.ToDictionary(x => x.Id, x => x.Name);

            List<Booking> todays = bookings.Where(b => b.ScheduledDate.Date == DateTime.Today).ToList();

            // Apply filter from dropdown (All / Pending / Completed)
            string taskFilter = GetTaskFilter();
            List<Booking> filteredToday = taskFilter == "Pending"
                ? todays.Where(b => !b.IsCompleted).ToList()
                : taskFilter == "Completed"
                    ? todays.Where(b => b.IsCompleted).ToList()
                    : todays;
            int upcoming = bookings.Count(b => b.ScheduledDate.Date > DateTime.Today);
            int doneToday = todays.Count(b => b.IsCompleted);
            int todoToday = todays.Count - doneToday;
            int totalToday = todays.Count;

            // KPI values follow the same filter as the Tasks grid (All / Pending / Completed)
            if (taskFilter == "Pending")
            {
                _kpiTasksValue.Text = todoToday.ToString();
                _kpiTasksSub.Text = totalToday + " Total Today  •  " + doneToday + " Done  •  " + upcoming + " Upcoming";
            }
            else if (taskFilter == "Completed")
            {
                _kpiTasksValue.Text = doneToday.ToString();
                _kpiTasksSub.Text = totalToday + " Total Today  •  " + todoToday + " Pending  •  " + upcoming + " Upcoming";
            }
            else // All
            {
                _kpiTasksValue.Text = totalToday.ToString();
                _kpiTasksSub.Text = todoToday + " Pending  •  " + doneToday + " Done  •  " + upcoming + " Upcoming";
            }

            List<Booking> myBookings = bookings
                .Where(b => (b.AssignedToUserId ?? b.CreatedByUserId) == userId)
                .ToList();

            List<Booking> myToday = myBookings
                .Where(b => b.ScheduledDate.Date == DateTime.Today)
                .ToList();

            int myTodayPending = myToday.Count(b => !b.IsCompleted);
            int myTodayDone = myToday.Count(b => b.IsCompleted);
            int myTodayTotal = myToday.Count;

            if (taskFilter == "Pending")
            {
                _kpiBookingsValue.Text = myTodayPending.ToString();
                _kpiBookingsSub.Text = myTodayTotal + " Total Today  •  " + myTodayDone + " Done";
            }
            else if (taskFilter == "Completed")
            {
                _kpiBookingsValue.Text = myTodayDone.ToString();
                _kpiBookingsSub.Text = myTodayTotal + " Total Today  •  " + myTodayPending + " Pending";
            }
            else // All
            {
                _kpiBookingsValue.Text = myTodayTotal.ToString();
                _kpiBookingsSub.Text = myTodayPending + " Pending  •  " + myTodayDone + " Done";
            }

            HashSet<int> handledClientIds = new HashSet<int>();
            foreach (Payment p in payments) handledClientIds.Add(p.ClientId);
            foreach (Booking b in bookings) handledClientIds.Add(b.ClientId);
            _kpiClientsValue.Text = handledClientIds.Count.ToString();

            int newThisWeek = 0;
            var createdAtProp = typeof(Client).GetProperty("CreatedAt");
            if (createdAtProp != null)
            {
                foreach (Client c in clients)
                {
                    object val = createdAtProp.GetValue(c);
                    if (val is DateTime dt && dt.Date >= DateTime.Today.AddDays(-7)) newThisWeek++;
                }
            }
            _kpiClientsSub.Text = newThisWeek + " New this week";

            _gridTasks.AutoGenerateColumns = true;
            _gridTasks.DataSource = filteredToday
                .OrderBy(b => b.IsCompleted)
                .ThenBy(b => b.ScheduledDate)
                .Select(b => new
                {
                    BookingId = b.Id,
                    Date = b.ScheduledDate.ToString("MMM dd"),
                    Time = b.ScheduledDate.ToString("hh:mm tt"),
                    Client = clientById.ContainsKey(b.ClientId) ? clientById[b.ClientId] : "Client #" + b.ClientId,
                    ServiceEvent = itemById.ContainsKey(b.ServiceEventId) ? itemById[b.ServiceEventId] : "Item #" + b.ServiceEventId,
                    Notes = b.Notes,
                    Status = b.IsCompleted ? "Completed" : "Scheduled",
                    CompletedAt = b.CompletedAt.HasValue ? b.CompletedAt.Value.ToString("hh:mm tt") : ""
                })
                .ToList();

            if (_gridTasks.Columns.Contains("BookingId"))
                _gridTasks.Columns["BookingId"].Visible = false;

            if (_gridTasks.Columns.Contains("CompletedAt"))
                _gridTasks.Columns["CompletedAt"].HeaderText = "Done At";

            _gridRecent.AutoGenerateColumns = true;
            _gridRecent.DataSource = payments
                .OrderByDescending(p => p.PaidAt)
                .Take(10)
                .Select(p => new
                {
                    PaymentId = p.Id,
                    PaidAt = p.PaidAt.ToString("MMM dd, yyyy"),
                    Client = clientById.ContainsKey(p.ClientId) ? clientById[p.ClientId] : "Client #" + p.ClientId,
                    ServiceEvent = itemById.ContainsKey(p.ServiceEventId) ? itemById[p.ServiceEventId] : "Item #" + p.ServiceEventId,
                    Amount = "₱" + p.Amount.ToString("N0"),
                    Verified = p.IsVerified ? "Yes" : "No"
                })
                .ToList();

            if (_gridRecent.Columns.Contains("PaymentId"))
                _gridRecent.Columns["PaymentId"].Visible = false;

            LoadInlineFollowUps();
            UpdateToggleDoneButtonText();
            UpdateFollowUpsButtonText();
        }
        // ApplyComboDropdownTheme still used to ensure dropdown list matches dark theme.

        private static void ApplyComboDropdownTheme(Guna2ComboBox cmb)
        {
            // This is the key fix for the white/grey dropdown list.
            // Use your premium dark theme colors.
            Color back = Color.FromArgb(20, 10, 40);
            Color highlight = Color.FromArgb(65, 40, 120);

            cmb.DrawMode = DrawMode.OwnerDrawFixed;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;

            // If Guna2 has ItemsAppearance (it does on most versions), use it.
            try
            {
                cmb.ItemsAppearance.BackColor = back;
                cmb.ItemsAppearance.ForeColor = Color.White;
                cmb.ItemsAppearance.SelectedBackColor = highlight;
                cmb.ItemsAppearance.SelectedForeColor = Color.White;
                cmb.ItemsAppearance.Font = cmb.Font;
            }
            catch
            {
                // fall back to OwnerDraw event below
            }

            // Reflection-based styling for dropdown button area (property name varies by version)
            try
            {
                var p = cmb.GetType().GetProperty("DropDownButtonFillColor");
                if (p != null && p.CanWrite) p.SetValue(cmb, back);

                var p2 = cmb.GetType().GetProperty("DropDownButtonHoverState");
                // leave hover state as default if not accessible
            }
            catch { }

            // Owner-draw list items so the dropdown always matches theme.
            cmb.DrawItem -= Cmb_DrawItem_Theme;
            cmb.DrawItem += Cmb_DrawItem_Theme;
        }

        private static void Cmb_DrawItem_Theme(object? sender, DrawItemEventArgs e)
        {
            if (sender is not ComboBox cmb) return;
            if (e.Index < 0) return;

            Color back = Color.FromArgb(20, 10, 40);
            Color highlight = Color.FromArgb(65, 40, 120);
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var bg = new SolidBrush(selected ? highlight : back))
                e.Graphics.FillRectangle(bg, e.Bounds);

            using (var fg = new SolidBrush(Color.White))
                e.Graphics.DrawString(cmb.Items[e.Index]?.ToString() ?? "", cmb.Font, fg, e.Bounds.X + 10, e.Bounds.Y + 6);

            e.DrawFocusRectangle();
        }

        // (Removed) wrapper hover/focus animation; the system now uses a single dropdown control.
        private static Bitmap CreateFunnelIcon(int size, Color color)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Pen pen = new Pen(color, Math.Max(2f, size / 8f)))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Simple funnel outline
                // Top trapezoid
                PointF p1 = new PointF(size * 0.15f, size * 0.20f);
                PointF p2 = new PointF(size * 0.85f, size * 0.20f);
                PointF p3 = new PointF(size * 0.58f, size * 0.52f);
                PointF p4 = new PointF(size * 0.42f, size * 0.52f);
                g.DrawLine(pen, p1, p2);
                g.DrawLine(pen, p2, p3);
                g.DrawLine(pen, p3, p4);
                g.DrawLine(pen, p4, p1);

                // Stem
                g.DrawLine(pen, new PointF(size * 0.50f, size * 0.52f), new PointF(size * 0.50f, size * 0.80f));
            }
            return bmp;
        }

        private static Bitmap CreateCheckIcon(int size, Color color)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Pen pen = new Pen(color, Math.Max(2.2f, size / 7f)))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;

                PointF a = new PointF(size * 0.18f, size * 0.55f);
                PointF b = new PointF(size * 0.42f, size * 0.74f);
                PointF c = new PointF(size * 0.82f, size * 0.28f);
                g.DrawLine(pen, a, b);
                g.DrawLine(pen, b, c);
            }
            return bmp;
        }


        private static Bitmap CreateUndoIcon(int size, Color color)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Pen pen = new Pen(color, Math.Max(2.2f, size / 7f)))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

                // Curved undo arrow
                RectangleF arc = new RectangleF(size * 0.18f, size * 0.20f, size * 0.64f, size * 0.64f);
                g.DrawArc(pen, arc, 200, 260);

                // Arrow head
                PointF tip = new PointF(size * 0.22f, size * 0.42f);
                PointF h1 = new PointF(size * 0.40f, size * 0.36f);
                PointF h2 = new PointF(size * 0.30f, size * 0.56f);
                g.DrawLine(pen, tip, h1);
                g.DrawLine(pen, tip, h2);
            }
            return bmp;
        }

        private static Bitmap CreateChevronDownIcon(int size, Color color)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Pen pen = new Pen(color, Math.Max(2f, size / 6f)))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;

                PointF a = new PointF(size * 0.20f, size * 0.38f);
                PointF b = new PointF(size * 0.50f, size * 0.68f);
                PointF c = new PointF(size * 0.80f, size * 0.38f);
                g.DrawLine(pen, a, b);
                g.DrawLine(pen, b, c);
            }
            return bmp;
        }
    

        private void ApplyTaskFilterIcon()
        {
            try
            {
                if (_pbTaskFilterIcon != null)
                {
                    _pbTaskFilterIcon.Image = CreateFilterIconBitmap(Color.FromArgb(230, 255, 255, 255));
                    _pbTaskFilterIcon.Click += (s, e) =>
                    {
                        // Focus and open dropdown
                        _cmbTaskFilter?.Focus();
                        try { _cmbTaskFilter?.DroppedDown = true; } catch { /* ignore */ }
                    };
                }
            }
            catch
            {
                // Non-blocking; UI still works without the icon.
            }
        }

        private static Bitmap CreateFilterIconBitmap(Color strokeColor)
        {
            var bmp = new Bitmap(18, 18);
            using (var g = Graphics.FromImage(bmp))
            using (var pen = new Pen(strokeColor, 2f))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Simple funnel shape
                // Top trapezoid
                g.DrawLine(pen, 3, 4, 15, 4);
                g.DrawLine(pen, 4, 4, 8, 9);
                g.DrawLine(pen, 14, 4, 10, 9);

                // Stem
                g.DrawLine(pen, 8, 9, 8, 14);
                g.DrawLine(pen, 10, 9, 10, 14);
            }
            return bmp;
        }

}}
