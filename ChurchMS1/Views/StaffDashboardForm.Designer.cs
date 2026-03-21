// StaffDashboardForm.Designer.cs  (PASTE THIS WHOLE FILE)

using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChurchMS1.Views
{
    public sealed partial class StaffDashboardForm : Form
    {
        // Sidebar
        private Guna2CustomGradientPanel _sidebar;
        private Guna2Button _btnDashboard;
        private Guna2Button _btnClients;
        private Guna2Button _btnServicesEvents;
        private Guna2Button _btnPayments;
        private Guna2Button _btnReports;
        private Guna2Button _btnLogout;

        // ✅ NEW: Dashboard image reference so we can color its background
        private PictureBox _pbDashboardIcon;

        // Keep logout icon aligned with the logout button
        private PictureBox _pbLogout;

        // Sidebar header "who" label (updated at runtime in StaffDashboardForm.cs)
        private Label _lblSidebarWho;

        // Main
        private Guna2Panel _main;
        private Panel _header;
        private Guna2Panel _content;

        // KPI cards
        private Guna2Panel _kpiTasks;
        private Guna2Panel _kpiBookings;
        private Guna2Panel _kpiClients;

        private Label _kpiTasksValue;
        private Label _kpiTasksSub;
        private Label _kpiBookingsValue;
        private Label _kpiBookingsSub;
        private Label _kpiClientsValue;
        private Label _kpiClientsSub;

        // Sections
        private Guna2Panel _panelTasks;
        private Guna2Panel _panelRecent;
        private DataGridView _gridTasks;
        private DataGridView _gridRecent;

        // Tasks quick action
        private Guna2Button _btnToggleDone;
        // Task filter (All / Pending / Completed)
        private Guna2ComboBox _cmbTaskFilter;
        private System.Windows.Forms.PictureBox _pbTaskFilterIcon;

        private void InitializeComponent()
        {
            // Instantiate
            _sidebar = new Guna2CustomGradientPanel();
            _btnDashboard = new Guna2Button();
            _btnClients = new Guna2Button();
            _btnServicesEvents = new Guna2Button();
            _btnPayments = new Guna2Button();
            _btnReports = new Guna2Button();
            _btnLogout = new Guna2Button();
            _pbLogout = new PictureBox();
            _lblSidebarWho = new Label();

            _main = new Guna2Panel();
            _header = new Panel();
            _content = new Guna2Panel();

            _kpiTasks = new Guna2Panel();
            _kpiBookings = new Guna2Panel();
            _kpiClients = new Guna2Panel();

            _kpiTasksValue = new Label();
            _kpiTasksSub = new Label();
            _kpiBookingsValue = new Label();
            _kpiBookingsSub = new Label();
            _kpiClientsValue = new Label();
            _kpiClientsSub = new Label();

            _panelTasks = new Guna2Panel();
            _panelRecent = new Guna2Panel();
            _gridTasks = new DataGridView();
            _gridRecent = new DataGridView();
            _btnToggleDone = new Guna2Button();
            _cmbTaskFilter = new Guna2ComboBox();
            _pbTaskFilterIcon = new System.Windows.Forms.PictureBox();

            // Form
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 720);

            // ===== Main container =====
            _main.Dock = DockStyle.Fill;
            _main.FillColor = Color.White;
            Controls.Add(_main);

            // ===== Sidebar =====
            _sidebar.Dock = DockStyle.Left;
            _sidebar.Width = 216;
            _sidebar.FillColor = Color.FromArgb(20, 10, 40);
            _sidebar.FillColor2 = Color.FromArgb(20, 10, 40);
            _sidebar.FillColor3 = Color.FromArgb(20, 10, 40);
            _sidebar.FillColor4 = Color.FromArgb(20, 10, 40);
            Controls.Add(_sidebar);

            BuildSidebarHeader();

            // Sidebar buttons (no radio mode; active style set in StaffDashboardForm.cs)
            // ✅ Store Dashboard PictureBox so we can color it when active
            _pbDashboardIcon = AddSidebarButton(_btnDashboard, "Dashboard", 124, Properties.Resources.HOME);

            AddSidebarButton(_btnClients, "Manage Client", 183, Properties.Resources.Clients);
            AddSidebarButton(_btnServicesEvents, "Services / Events", 240, Properties.Resources.GetServices());
            AddSidebarButton(_btnPayments, "Payments", 299, Properties.Resources.Payments);
            AddSidebarButton(_btnReports, "Reports", 357, Properties.Resources.Reports);

            // Logout button at bottom (position handled in StaffDashboardForm.cs PlaceLogout())
            _pbLogout = AddSidebarButton(_btnLogout, "Logout", 0, Properties.Resources.Logout);
            _btnLogout.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            _pbLogout.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            // ===== Content (dock fill) =====
            _content.Dock = DockStyle.Fill;
            _content.FillColor = Color.White;
            _content.Padding = new Padding(18);
            _main.Controls.Add(_content);

            // Header (dock top) - paint handled in StaffDashboardForm.cs
            _header.Dock = DockStyle.Top;
            _header.Height = 110;
            _header.BackColor = Color.White;
            _main.Controls.Add(_header);
            BuildHeader();

            // Root layout
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.BackColor = Color.White;
            root.Padding = new Padding(0);
            root.Margin = new Padding(0);
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            _content.Controls.Add(root);

            // KPI row
            TableLayoutPanel kpiRow = new TableLayoutPanel();
            kpiRow.Dock = DockStyle.Fill;
            kpiRow.ColumnCount = 3;
            kpiRow.RowCount = 1;
            kpiRow.BackColor = Color.White;
            kpiRow.Padding = new Padding(0, 8, 0, 8);
            kpiRow.Margin = new Padding(0);
            kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            kpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.Controls.Add(kpiRow, 0, 0);

            SetupKpiCard(_kpiTasks, "My Tasks Today", Properties.Resources.Tasks, _kpiTasksValue, _kpiTasksSub);
            SetupKpiCard(_kpiBookings, "My Bookings", Properties.Resources.Bookings, _kpiBookingsValue, _kpiBookingsSub);
            SetupKpiCard(_kpiClients, "My Clients", Properties.Resources.Clients, _kpiClientsValue, _kpiClientsSub);

            kpiRow.Controls.Add(_kpiTasks, 0, 0);
            kpiRow.Controls.Add(_kpiBookings, 1, 0);
            kpiRow.Controls.Add(_kpiClients, 2, 0);

            // Assigned Tasks section
            SetupSectionPanel(_panelTasks, "Assigned Tasks (Today)");

            // "Mark Done" / "Undo" button (behavior wired in StaffDashboardForm.cs)

            // Task filter (single control).
            // The previous implementation wrapped the combo in a second container with a filter icon,
            // which resulted in redundant filter UI compared to the rest of the system.
            _pbTaskFilterIcon.BackColor = Color.Transparent;
            _pbTaskFilterIcon.Size = new Size(18, 18);
            _pbTaskFilterIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            _pbTaskFilterIcon.Cursor = Cursors.Hand;
            _pbTaskFilterIcon.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _cmbTaskFilter.Font = new Font("Comic Sans MS", 9.5F, FontStyle.Bold);
            _cmbTaskFilter.FillColor = Color.FromArgb(20, 10, 40);
            _cmbTaskFilter.ForeColor = Color.White;
            _cmbTaskFilter.BackColor = Color.Transparent;
            _cmbTaskFilter.BorderThickness = 1;
            _cmbTaskFilter.BorderColor = Color.FromArgb(90, 255, 255, 255);
            _cmbTaskFilter.BorderRadius = 16;
            _cmbTaskFilter.ItemHeight = 28;
            _cmbTaskFilter.Size = new Size(170, 36);
            _cmbTaskFilter.Left = 286;
            _cmbTaskFilter.Top = 14;
            _pbTaskFilterIcon.Left = 260;
            _pbTaskFilterIcon.Top = 23;
            _cmbTaskFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _cmbTaskFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbTaskFilter.Cursor = Cursors.Hand;
            _cmbTaskFilter.Items.AddRange(new object[] { "All", "Pending", "Completed" });
            _cmbTaskFilter.SelectedIndex = 0;
            _panelTasks.Controls.Add(_pbTaskFilterIcon);
            _panelTasks.Controls.Add(_cmbTaskFilter);


            _btnToggleDone.Text = "Mark Done";
            _btnToggleDone.Font = new Font("Comic Sans MS", 9.5F, FontStyle.Bold);
            _btnToggleDone.FillColor = Color.FromArgb(92, 72, 170);
            _btnToggleDone.ForeColor = Color.White;
            _btnToggleDone.BorderRadius = 16;
            _btnToggleDone.BorderThickness = 1;
            _btnToggleDone.BorderColor = Color.FromArgb(90, 255, 255, 255);
            _btnToggleDone.Size = new Size(140, 34);
            _btnToggleDone.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnToggleDone.Location = new Point(0, 14);
            _btnToggleDone.Margin = new Padding(0);
            _btnToggleDone.HoverState.FillColor = Color.FromArgb(120, 95, 215);
            _btnToggleDone.HoverState.BorderColor = Color.FromArgb(130, 255, 255, 255);
            _btnToggleDone.Animated = true;
            _btnToggleDone.Cursor = Cursors.Hand;
            _btnToggleDone.ShadowDecoration.Enabled = true;
            _btnToggleDone.ShadowDecoration.BorderRadius = 16;
            _btnToggleDone.ShadowDecoration.Depth = 10;
            _btnToggleDone.ShadowDecoration.Color = Color.FromArgb(22, 0, 0, 0);
            _panelTasks.Controls.Add(_btnToggleDone);

            StyleGrid(_gridTasks);
            _gridTasks.Dock = DockStyle.Fill;
            _panelTasks.Controls.Add(_gridTasks);
            root.Controls.Add(_panelTasks, 0, 1);

            // Recent transactions
            SetupSectionPanel(_panelRecent, "Recent Transactions (My Last 10)");
            StyleGrid(_gridRecent);
            _gridRecent.Dock = DockStyle.Fill;
            _panelRecent.Controls.Add(_gridRecent);
            root.Controls.Add(_panelRecent, 0, 2);

            ResumeLayout(false);
        }

        private void BuildSidebarHeader()
        {
            PictureBox logo = new PictureBox();
            logo.BackColor = Color.Transparent;
            logo.Image = Properties.Resources.Logo;
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.Left = 60;
            logo.Top = 1;
            logo.Width = 90;
            logo.Height = 80;
            _sidebar.Controls.Add(logo);

            Guna2HtmlLabel lbl = new Guna2HtmlLabel();
            lbl.BackColor = Color.Transparent;
            lbl.Text = "Holy Spirit Church";
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Comic Sans MS", 8.25F, FontStyle.Bold | FontStyle.Italic);
            lbl.AutoSize = true;
            lbl.Location = new Point(55, 87);
            _sidebar.Controls.Add(lbl);

            // Design-time safe text; updated at runtime in StaffDashboardForm.cs
            _lblSidebarWho.AutoSize = true;
            _lblSidebarWho.Text = "Staff User";
            _lblSidebarWho.ForeColor = Color.FromArgb(200, 200, 200);
            _lblSidebarWho.Font = new Font("Comic Sans MS", 8.5F, FontStyle.Regular);
            _lblSidebarWho.BackColor = Color.Transparent;
            _lblSidebarWho.Left = 60;
            _lblSidebarWho.Top = 105;
            _sidebar.Controls.Add(_lblSidebarWho);
        }

        private void BuildHeader()
        {
            PictureBox hdrLogo = new PictureBox();
            hdrLogo.Image = Properties.Resources.Logo;
            hdrLogo.SizeMode = PictureBoxSizeMode.Zoom;
            hdrLogo.Left = 18;
            hdrLogo.Top = 14;
            hdrLogo.Width = 72;
            hdrLogo.Height = 72;
            _header.Controls.Add(hdrLogo);

            Label lblDash = new Label();
            lblDash.AutoSize = true;
            lblDash.Left = 104;
            lblDash.Top = 18;
            lblDash.Text = "Dashboard";
            lblDash.Font = new Font("Comic Sans MS", 18F, FontStyle.Bold);
            lblDash.ForeColor = Color.FromArgb(20, 20, 20);
            lblDash.BackColor = Color.Transparent;
            _header.Controls.Add(lblDash);

            Label lblQuote = new Label();
            lblQuote.AutoSize = true;
            lblQuote.Left = 106;
            lblQuote.Top = 54;
            lblQuote.Text = "\"The rich rules over the poor, And the borrower is servant to the lender.\"";
            lblQuote.Font = new Font("Comic Sans MS", 9.5F, FontStyle.Italic);
            lblQuote.ForeColor = Color.FromArgb(30, 30, 30);
            lblQuote.BackColor = Color.Transparent;
            _header.Controls.Add(lblQuote);

            Label lblProv = new Label();
            lblProv.AutoSize = true;
            lblProv.Left = 106;
            lblProv.Top = 74;
            lblProv.Text = "Proverbs 22:7";
            lblProv.Font = new Font("Comic Sans MS", 9.5F, FontStyle.Regular);
            lblProv.ForeColor = Color.FromArgb(30, 30, 30);
            lblProv.BackColor = Color.Transparent;
            _header.Controls.Add(lblProv);
        }

        private PictureBox AddSidebarButton(Guna2Button btn, string text, int top, Image icon)
        {
            btn.BackColor = Color.FromArgb(20, 10, 40);
            btn.BorderColor = Color.White;
            btn.BorderRadius = 20;
            btn.BorderThickness = 2;
            btn.Cursor = Cursors.Hand;

            btn.FillColor = Color.Transparent;
            btn.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold);
            btn.ForeColor = Color.White;

            btn.HoverState.BorderColor = Color.BlueViolet;
            btn.HoverState.ForeColor = Color.White;

            btn.Location = new Point(31, top);
            btn.Padding = new Padding(30, 0, 0, 0);
            btn.Size = new Size(149, 46);
            btn.Text = text;

            // ✅ Correct enum
            btn.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.DefaultButton;

            PictureBox pb = new PictureBox();
            pb.BackColor = Color.Transparent;
            pb.Image = icon;
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.Width = 32;
            pb.Height = 34;
            pb.Left = 43;
            pb.Top = top + 4;

            _sidebar.Controls.Add(pb);
            _sidebar.Controls.Add(btn);

            return pb;
        }

        private void SetupKpiCard(Guna2Panel panel, string title, Image icon, Label value, Label sub)
        {
            panel.Dock = DockStyle.Fill;
            panel.Margin = new Padding(10, 8, 10, 8);
            panel.FillColor = Color.FromArgb(14, 8, 30);
            panel.BorderRadius = 22;
            panel.BorderThickness = 2;
            panel.BorderColor = Color.FromArgb(235, 235, 235);

            PictureBox pb = new PictureBox();
            pb.BackColor = Color.Transparent;
            pb.Image = icon;
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.Left = 18;
            pb.Top = 18;
            pb.Width = 34;
            pb.Height = 34;
            panel.Controls.Add(pb);

            Label lblTitle = new Label();
            lblTitle.AutoSize = true;
            lblTitle.Left = 60;
            lblTitle.Top = 20;
            lblTitle.Text = title;
            lblTitle.Font = new Font("Comic Sans MS", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.Transparent;
            panel.Controls.Add(lblTitle);

            value.AutoSize = true;
            value.Left = 22;
            value.Top = 58;
            value.Text = "0";
            value.Font = new Font("Comic Sans MS", 18F, FontStyle.Bold);
            value.ForeColor = Color.White;
            value.BackColor = Color.Transparent;
            panel.Controls.Add(value);

            sub.AutoSize = true;
            sub.Left = 24;
            sub.Top = 92;
            sub.Text = "—";
            sub.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular);
            sub.ForeColor = Color.FromArgb(210, 210, 210);
            sub.BackColor = Color.Transparent;
            panel.Controls.Add(sub);
        }

        private void SetupSectionPanel(Guna2Panel panel, string title)
        {
            panel.Dock = DockStyle.Fill;
            panel.Margin = new Padding(10, 10, 10, 10);
            panel.Padding = new Padding(16, 52, 16, 16);
            panel.FillColor = Color.FromArgb(14, 8, 30);
            panel.BorderRadius = 22;
            panel.BorderThickness = 2;
            panel.BorderColor = Color.FromArgb(235, 235, 235);

            Label lbl = new Label();
            lbl.AutoSize = true;
            lbl.Text = title;
            lbl.Font = new Font("Comic Sans MS", 14F, FontStyle.Bold);
            lbl.ForeColor = Color.White;
            lbl.BackColor = Color.Transparent;
            lbl.Left = 16;
            lbl.Top = 14;

            panel.Controls.Add(lbl);
        }
    }
}