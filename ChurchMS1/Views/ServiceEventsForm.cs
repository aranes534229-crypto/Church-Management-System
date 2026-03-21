using ChurchMS1.Controllers;
using ChurchMS1.Models;
using ChurchMS1.Repositories;
using ChurchMS1.Security;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ChurchMS1.Views
{
    public partial class ServiceEventsForm : Form
    {
        // =========================
        // CORE FIELDS
        // =========================
        private readonly ServiceEventController _serviceEventController;
        private DataGridView? _grid;

        // Search icon label (inside Search textbox)
        private Label? _searchIconLabel;

        // In-memory filtered list (so Search is instant)
        private List<ServiceEventItem> _filtered = new();

        // Staff mode uses bookings (schedule/assign)
        private List<Booking> _filteredBookings = new();

        // Icon font for action cells
        private readonly Font _iconFont = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular);

        // =========================
        // PAGING FIELDS (match ManageClientsForm)
        // =========================
        private int _pageSize = 10;
        private int _currentPage = 1;
        private int _totalItems = 0;

        private Panel? _pagerPanel;
        private Label? _lblShowing;
        private FlowLayoutPanel? _pagerButtons;
        private Button? _btnPrev;
        private Button? _btnNext;

        // =========================
        // THEMED SCROLLBAR (CUSTOM) (match ManageClientsForm)
        // =========================
        private Panel? _scrollTrack;
        private Panel? _scrollThumb;
        private bool _draggingThumb = false;
        private int _dragOffsetY = 0;

        private readonly Color _scrollTrackColor = Color.FromArgb(18, 8, 35);
        private readonly Color _scrollThumbColor = Color.FromArgb(140, 90, 255);
        private readonly Color _scrollThumbHoverColor = Color.FromArgb(170, 130, 255);

        public ServiceEventsForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            // Security
            RoleGuard.RequireLogin(this);
            RoleGuard.ApplySidebarRestrictions(ManageUserBTN, pictureBox1);

            // ✅ Remove the "hole" left by the hidden Manage User item (Staff UI).
            RoleGuard.RunOnceOnShown(this, () =>
            {
                RoleGuard.ReflowSidebarForStaff(
                    gap: 12,
                    (pictureBoxIcon, DashboardBTN),
                    (pictureBox1, ManageUserBTN),
                    (pictureBox2, MangeClientBTN),
                    (pictureBox3, ServiceEventsBTN),
                    (pictureBox4, PaymentsBTN),
                    (pictureBox5, ReportsBTN)
                );
            });

            _serviceEventController = new ServiceEventController(AppData.ServiceEventsRepo);

            // Hook events
            AddUsersBtn.Click += AddServiceEventBtn_Click;
            Search.TextChanged += Search_TextChanged;

            // Optional: Enter key triggers search refresh too
            Search.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ApplySearch();
                }
            };

            // Search textbox look
            Search.PlaceholderForeColor = Color.FromArgb(140, 140, 140);
            AddSearchIconInsideTextbox();
            Search.Resize += (s, e) => PositionSearchIcon();
            Search.LocationChanged += (s, e) => PositionSearchIcon();

            // Button look
            AddUsersBtn.FillColor = Color.FromArgb(140, 90, 255);
            AddUsersBtn.ForeColor = Color.White;
            AddUsersBtn.BorderRadius = 16;

            // Build UI
            BuildGrid();
            BuildPager();
            BuildThemedScrollbar();

            // Apply role restrictions AFTER grid exists
            ApplyRoleUI();

            // Data
            if (AppSession.IsStaff)
            {
                _filteredBookings = GetStaffBookings();
            }
            else
            {
                _filtered = _serviceEventController.GetAll();
            }

            _currentPage = 1;
            LoadPagedGrid();

            // Keep aligned on resize
            DailyPaymentsPanel.Resize += DailyPaymentsPanel_Resize;
        }

        // Designer wires this; keep as no-op
        private void AdminDashboardForm_Load(object sender, EventArgs e) { }

        // =========================
        // ROLE UI
        // =========================
        private void ApplyRoleUI()
        {
            if (!AppSession.IsStaff) return;

            // Staff should manage scheduling/assignment, not catalog setup.
            // Keep the original UI/button, but repurpose it to "Schedule".
            AddUsersBtn.Visible = true;
            AddUsersBtn.Text = "Schedule";

            if (_grid != null)
            {
                if (_grid.Columns.Contains("View")) _grid.Columns["View"].Visible = true;
                if (_grid.Columns.Contains("Edit")) _grid.Columns["Edit"].Visible = true;
                if (_grid.Columns.Contains("Toggle")) _grid.Columns["Toggle"].Visible = false;
            }
        }

        private static List<Booking> GetStaffBookings()
        {
            var userId = AppSession.CurrentUser?.Id ?? 0;
            return userId <= 0
                ? new List<Booking>()
                : AppData.BookingsRepo.GetByCreator(userId);
        }

        // =========================
        // NAV BUTTONS
        // =========================
        private void DashboardBTN_Click(object sender, EventArgs e)
        {
            Form frm = AppSession.IsStaff ? new StaffDashboardForm() : new AdminDashboardForm();
            frm.Show();
            this.Hide();
        }

        private void ManageUserBTN_Click_1(object sender, EventArgs e)
        {
            if (!RoleGuard.RequireAdmin(this)) return;
            var frm = new ManageUsersForm();
            frm.Show();
            this.Hide();
        }

        private void MangeClientBTN_Click(object sender, EventArgs e)
        {
            var frm = new ManageClientsForm();
            frm.Show();
            this.Hide();
        }

        private void ServiceEventsBTN_Click(object sender, EventArgs e)
        {
            var frm = new ServiceEventsForm();
            frm.Show();
            this.Hide();
        }

        private void PaymentsBTN_Click(object sender, EventArgs e)
        {
            var frm = new PaymentsForm();
            frm.Show();
            this.Hide();
        }

        private void ReportsBTN_Click(object sender, EventArgs e)
        {
            var frm = new ReportsForm();
            frm.Show();
            this.Hide();
        }

        private void LogoutBTN_Click(object sender, EventArgs e)
        {
            AppSession.SignOut();
            var frm = new LoginForm();
            frm.Show();
            this.Hide();
        }

        // Unused designer events kept as no-op to avoid errors
        private void guna2HtmlLabel9_Click(object sender, EventArgs e) { }
        private void DailyPaymentsPanel_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel8_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void guna2HtmlLabel10_Click(object sender, EventArgs e) { }
        private void DailyPaymentsPanel_Paint_1(object sender, PaintEventArgs e) { }
    }
}
