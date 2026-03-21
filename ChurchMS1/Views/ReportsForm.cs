
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ChurchMS1.Security;

namespace ChurchMS1.Views
{
    public partial class ReportsForm : Form
    {
        private DataGridView? _grid;
        private readonly BindingSource _bs = new BindingSource();

        private Panel? _gridHost;

        private bool _isLoaded = false;

        private int _currentPage = 1;
        private readonly int _pageSize = 10;
        private int _totalItems = 0;

        private Panel? _pagerPanel;
        private Button? _btnPrev;
        private Button? _btnNext;
        private FlowLayoutPanel? _pagerButtons;
        private Label? _lblShowing;

        private readonly System.Windows.Forms.Timer _filterDebounceTimer = new System.Windows.Forms.Timer();

        

// Sidebar reflow (Staff UI): when admin-only items are hidden, close the gap.
private bool _sidebarReflowing = false;

private void ReflowSidebarMenu()
{
    if (_sidebarReflowing) return;
    _sidebarReflowing = true;

    try
    {
        // Keep menu spacing consistent (matches other forms like PaymentsForm).
        RoleGuard.ReflowSidebarForStaff(
            gap: 12,
            (pictureBoxIcon, DashboardBTN),
            (pictureBox1, ManageUserBTN),
            (pictureBox2, MangeClientBTN),
            (pictureBox3, ServiceEventsBTN),
            (pictureBox4, PaymentsBTN),
            (pictureBox5, ReportsBTN)
        );
    }
    finally
    {
        _sidebarReflowing = false;
    }
}

// Cached rows for paging
        private List<DataRow> _allRows = new();
        private DataTable? _table;

        public ReportsForm()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;

            

            // Ensure sidebar items "collapse" upward for Staff when admin-only items are hidden.
            Shown += (_, __) => ReflowSidebarMenu();
            guna2CustomGradientPanel1.Layout += (_, __) => ReflowSidebarMenu();
// Ensure load is wired
            Load += ReportsForm_Load;

            // Wire events (Designer sometimes doesn't)

            checkBox1.CheckedChanged += ReportType_CheckedChanged;
            checkBox2.CheckedChanged += ReportType_CheckedChanged;
            checkBox3.CheckedChanged += ReportType_CheckedChanged;
            checkBox4.CheckedChanged += ReportType_CheckedChanged;

            // Debounce filters
            _filterDebounceTimer.Interval = 350;
            _filterDebounceTimer.Tick += (_, __) =>
            {
                _filterDebounceTimer.Stop();
                GenerateReportAndBind(resetToFirstPage: true);
            };

            // Filter inputs
            txtUsername.TextChanged += (_, __) => DebounceRegen();
            guna2TextBox1.TextChanged += (_, __) => DebounceRegen();
            guna2DateTimePicker1.ValueChanged += (_, __) => DebounceRegen();
            guna2DateTimePicker2.ValueChanged += (_, __) => DebounceRegen();

            // Default dates
            guna2DateTimePicker1.Value = DateTime.Today.AddDays(-7);
            guna2DateTimePicker2.Value = DateTime.Today;
        }

        private void DebounceRegen()
        {
            if (!_isLoaded) return;
            _filterDebounceTimer.Stop();
            _filterDebounceTimer.Start();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            RoleGuard.RequireLogin(this);

            // Staff can access Reports but not Manage Users.
            RoleGuard.ApplySidebarRestrictions(ManageUserBTN, pictureBox1);

            

            // Immediately reflow (in case Shown doesn't fire in some navigation paths).
            ReflowSidebarMenu();
// Default report: Payments
            if (!checkBox1.Checked && !checkBox2.Checked && !checkBox3.Checked && !checkBox4.Checked)
                checkBox1.Checked = true;

            EnsureGrid();
            _isLoaded = true;

            GenerateReportAndBind(resetToFirstPage: true);
        }

        private void ReportType_CheckedChanged(object? sender, EventArgs e)
        {
            if (!_isLoaded) return;
            if (sender is not CheckBox cb || !cb.Checked) return;

            // Single-select behavior
            foreach (var other in new[] { checkBox1, checkBox2, checkBox3, checkBox4 })
                if (other != cb) other.Checked = false;

            GenerateReportAndBind(resetToFirstPage: true);
        }

        private void GenerateBTN_Click(object? sender, EventArgs e)
        {
            if (!_isLoaded) return;
            GenerateReportAndBind(resetToFirstPage: true);
        }

        private void EnsureGrid()
        {
            if (_grid != null) return;

            _gridHost = new Panel
            {
                Left = 25,
                Top = 180,
                Width = DailyPaymentsPanel.Width - 50,
                Height = DailyPaymentsPanel.Height - 260,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            };

            DailyPaymentsPanel.Controls.Add(_gridHost);
            _gridHost.BringToFront();

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                DataSource = _bs,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.FromArgb(20, 10, 40),
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                EnableHeadersVisualStyles = false,
                RowHeadersVisible = false,
                GridColor = Color.FromArgb(45, 25, 75),
            };

            TryEnableDoubleBuffering(_grid);

            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35, 20, 70);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
            _grid.ColumnHeadersHeight = 36;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            _grid.DefaultCellStyle.BackColor = Color.FromArgb(20, 10, 40);
            _grid.DefaultCellStyle.ForeColor = Color.White;
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(90, 60, 170);
            _grid.DefaultCellStyle.SelectionForeColor = Color.White;
            _grid.DefaultCellStyle.Font = new Font("Comic Sans MS", 9.5F, FontStyle.Regular);
            _grid.RowTemplate.Height = 34;

            _grid.DataBindingComplete += (_, __) =>
            {
                foreach (DataGridViewColumn c in _grid.Columns)
                {
                    c.SortMode = DataGridViewColumnSortMode.NotSortable;
                    c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            };

            _gridHost.Controls.Add(_grid);
            _grid.BringToFront();

            DailyPaymentsPanel.Resize += (_, __) =>
            {
                if (_gridHost == null) return;
                _gridHost.Left = 25;
                _gridHost.Width = DailyPaymentsPanel.Width - 50;
                _gridHost.Top = 180;
                _gridHost.Height = DailyPaymentsPanel.Height - 260;
                PositionPager();
            };

            EnsurePager();
        }

        private static void TryEnableDoubleBuffering(DataGridView grid)
        {
            try
            {
                typeof(DataGridView).InvokeMember(
                    "DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                    null,
                    grid,
                    new object[] { true }
                );
            }
            catch { }
        }

        private void EnsurePager()
        {
            if (_pagerPanel != null) return;

            _pagerPanel = new Panel
            {
                Height = 44,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            _lblShowing = new Label
            {
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Comic Sans MS", 9.5F, FontStyle.Regular),
                Left = 0,
                Top = 12,
                Text = "Showing 0 - 0 of 0",
            };

            _btnPrev = new Button
            {
                Text = "Prev",
                Width = 60,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(35, 20, 70),
            };
            _btnPrev.FlatAppearance.BorderSize = 0;
            _btnPrev.Click += (_, __) =>
            {
                if (_currentPage <= 1) return;
                _currentPage--;
                BindCurrentPage();
            };

            _btnNext = new Button
            {
                Text = "Next",
                Width = 60,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(35, 20, 70),
            };
            _btnNext.FlatAppearance.BorderSize = 0;
            _btnNext.Click += (_, __) =>
            {
                if (_currentPage >= TotalPages()) return;
                _currentPage++;
                BindCurrentPage();
            };

            _pagerButtons = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0),
            };

            var rightPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0),
            };

            rightPanel.Controls.Add(_btnPrev);
            rightPanel.Controls.Add(_pagerButtons);
            rightPanel.Controls.Add(_btnNext);

            _pagerPanel.Controls.Add(_lblShowing);
            _pagerPanel.Controls.Add(rightPanel);

            DailyPaymentsPanel.Controls.Add(_pagerPanel);
            _pagerPanel.BringToFront();

            PositionPager();
        }

        private void PositionPager()
        {
            if (_pagerPanel == null) return;

            if (_gridHost != null)
            {
                if (_pagerPanel.Parent != _gridHost)
                {
                    _pagerPanel.Parent = _gridHost;
                    _pagerPanel.Dock = DockStyle.Bottom;
                }
                _pagerPanel.Width = _gridHost.Width;
            }
            else
            {
                _pagerPanel.Left = 25;
                _pagerPanel.Width = DailyPaymentsPanel.Width - 50;
                _pagerPanel.Top = DailyPaymentsPanel.Height - 70;
            }

            if (_pagerPanel.Controls.Count < 2) return;
            var rightPanel = _pagerPanel.Controls[1] as Control;
            if (rightPanel == null) return;
            rightPanel.Left = _pagerPanel.Width - rightPanel.PreferredSize.Width;
            rightPanel.Top = 6;
        }

        private int TotalPages()
        {
            if (_pageSize <= 0) return 1;
            return (int)Math.Ceiling(_totalItems / (double)_pageSize);
        }

        private void GenerateReportAndBind(bool resetToFirstPage)
        {
            EnsureGrid();
            if (resetToFirstPage) _currentPage = 1;

            _table = BuildReportTable();
            _allRows = _table.Rows.Cast<DataRow>().ToList();
            _totalItems = _allRows.Count;

            RenderPagerButtons();
            BindCurrentPage();
        }

        private void RenderPagerButtons()
        {
            if (_pagerButtons == null || _btnPrev == null || _btnNext == null) return;

            _pagerButtons.Controls.Clear();
            int totalPages = TotalPages();

            void AddPageButton(int page)
            {
                var b = new Button
                {
                    Text = page.ToString(),
                    Width = 34,
                    Height = 32,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    BackColor = (page == _currentPage) ? Color.FromArgb(0, 120, 215) : Color.FromArgb(35, 20, 70),
                    Margin = new Padding(6, 0, 0, 0)
                };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (_, __) =>
                {
                    _currentPage = page;
                    BindCurrentPage();
                };
                _pagerButtons.Controls.Add(b);
            }

            int start = Math.Max(1, _currentPage - 3);
            int end = Math.Min(totalPages, start + 6);
            start = Math.Max(1, end - 6);

            for (int p = start; p <= end; p++) AddPageButton(p);

            _btnPrev.Enabled = _currentPage > 1;
            _btnNext.Enabled = _currentPage < totalPages;

            PositionPager();
        }

        private void BindCurrentPage()
        {
            if (_table == null || _lblShowing == null) return;

            int skip = (_currentPage - 1) * _pageSize;
            var pageRows = _allRows.Skip(skip).Take(_pageSize).ToList();

            var pageTable = _table.Clone();
            foreach (var r in pageRows) pageTable.ImportRow(r);

            _bs.DataSource = pageTable;

            int startIndex = _totalItems == 0 ? 0 : skip + 1;
            int endIndex = Math.Min(skip + _pageSize, _totalItems);
            _lblShowing.Text = $"Showing {startIndex} - {endIndex} of {_totalItems}";

            RenderPagerButtons();
        }

        // -------------------------
        // REPORT BUILDER (SQL VIEWS)
        // -------------------------
        private DataTable BuildReportTable()
        {
            bool wantPayments = checkBox1.Checked;
            bool wantService = checkBox2.Checked;
            bool wantClient = checkBox3.Checked;
            bool wantStaff = checkBox4.Checked;

            DateTime from = guna2DateTimePicker1.Value.Date;
            DateTime to = guna2DateTimePicker2.Value.Date.AddDays(1).AddTicks(-1);

            string staffFilter = (txtUsername.Text ?? "").Trim(); // for Payments/Staff filters
            string keyword = (guna2TextBox1.Text ?? "").Trim();

            if (wantPayments)
                return BuildPaymentsReportFromView(from, to, staffFilter, keyword);

            if (wantService)
                return BuildServiceEventsReportFromView(from, to, keyword);

            if (wantClient)
                return BuildClientsReportFromView(from, to, keyword);

            if (wantStaff)
                return BuildStaffActivityReportFromView(staffFilter, keyword);

            var dt = new DataTable();
            dt.Columns.Add("Info", typeof(string));
            dt.Rows.Add("Select a report type then click Generate.");
            return dt;
        }

        private DataTable BuildPaymentsReportFromView(DateTime from, DateTime to, string staffFilter, string keyword)
        {
            var dt = new DataTable();

            string sql = @"
SELECT
    Id,
    BookingId,
    ClientId,
    ClientName,
    ServiceEventId,
    ServiceEventName,
    ServiceEventCategory,
    Amount,
    PaidAt,
    CreatedByUserId,
    CreatedByUsername,
    CreatedByFullName,
    IsVerified
FROM dbo.vw_ReportPayments
WHERE PaidAt >= @from AND PaidAt <= @to
";

            if (AppSession.IsStaff && AppSession.CurrentUser != null)
                sql += " AND CreatedByUserId = @staffUserId ";

            if (!string.IsNullOrWhiteSpace(staffFilter))
                sql += " AND (CreatedByUsername LIKE @staffFilter OR CreatedByFullName LIKE @staffFilter) ";

            if (!string.IsNullOrWhiteSpace(keyword))
                sql += " AND (ClientName LIKE @kw OR ServiceEventName LIKE @kw OR ServiceEventCategory LIKE @kw) ";

            sql += " ORDER BY Id DESC;";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@from", from);
                cmd.Parameters.AddWithValue("@to", to);

                if (AppSession.IsStaff && AppSession.CurrentUser != null)
                    cmd.Parameters.AddWithValue("@staffUserId", AppSession.CurrentUser.Id);

                if (!string.IsNullOrWhiteSpace(staffFilter))
                    cmd.Parameters.AddWithValue("@staffFilter", "%" + staffFilter + "%");

                if (!string.IsNullOrWhiteSpace(keyword))
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }

            if (dt.Columns.Contains("ServiceEventName"))
                dt.Columns["ServiceEventName"].ColumnName = "Service/Event";
            if (dt.Columns.Contains("ServiceEventCategory"))
                dt.Columns["ServiceEventCategory"].ColumnName = "Category";
            if (dt.Columns.Contains("CreatedByUsername"))
                dt.Columns["CreatedByUsername"].ColumnName = "Recorded By";
            if (dt.Columns.Contains("PaidAt"))
                dt.Columns["PaidAt"].ColumnName = "Paid At";
            if (dt.Columns.Contains("IsVerified"))
                dt.Columns["IsVerified"].ColumnName = "Verified";

            return dt;
        }

        private DataTable BuildServiceEventsReportFromView(DateTime from, DateTime to, string keyword)
        {
            var dt = new DataTable();

            string sql = @"
SELECT
    ServiceEventId,
    ServiceEventName,
    Category,
    PaymentCount,
    TotalAmount
FROM dbo.vw_ReportServiceEvents
WHERE 1 = 1
";

            if (!string.IsNullOrWhiteSpace(keyword))
                sql += " AND (ServiceEventName LIKE @kw OR Category LIKE @kw) ";

            sql += " ORDER BY TotalAmount DESC;";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(keyword))
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }

            if (dt.Columns.Contains("ServiceEventName"))
                dt.Columns["ServiceEventName"].ColumnName = "Service/Event";
            if (dt.Columns.Contains("PaymentCount"))
                dt.Columns["PaymentCount"].ColumnName = "Payments";
            if (dt.Columns.Contains("TotalAmount"))
                dt.Columns["TotalAmount"].ColumnName = "Total Amount";

            return dt;
        }

        // ✅ CLIENT REPORT
        private DataTable BuildClientsReportFromView(DateTime from, DateTime to, string keyword)
        {
            var dt = new DataTable();

            string sql = @"
SELECT
    ClientId,
    ClientName,
    PaymentCount,
    TotalAmount,
    LastPaidAt
FROM dbo.vw_ReportClients
WHERE 1 = 1
";

            if (!string.IsNullOrWhiteSpace(keyword))
                sql += " AND (ClientName LIKE @kw) ";

            sql += " ORDER BY TotalAmount DESC;";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(keyword))
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }

            if (dt.Columns.Contains("PaymentCount"))
                dt.Columns["PaymentCount"].ColumnName = "Payments";
            if (dt.Columns.Contains("TotalAmount"))
                dt.Columns["TotalAmount"].ColumnName = "Total Amount";
            if (dt.Columns.Contains("LastPaidAt"))
                dt.Columns["LastPaidAt"].ColumnName = "Last Payment";

            return dt;
        }

        // ✅ STAFF ACTIVITY REPORT (NEW)
        private DataTable BuildStaffActivityReportFromView(string staffFilter, string keyword)
        {
            // Expected view columns:
            // StaffUserId, StaffUsername, StaffFullName, PaymentCount, TotalAmount, LastPaymentAt,
            // BookingCount, BookingsCreated, BookingsAssigned

            var dt = new DataTable();

            string sql = @"
SELECT
    StaffUserId,
    StaffUsername,
    StaffFullName,
    PaymentCount,
    TotalAmount,
    LastPaymentAt,
    BookingCount,
    BookingsCreated,
    BookingsAssigned
FROM dbo.vw_ReportStaffActivity
WHERE 1 = 1
";

            // Staff users should only see their own row
            if (AppSession.IsStaff && AppSession.CurrentUser != null)
                sql += " AND StaffUserId = @staffId ";

            // Admin staff filter textbox (username/fullname)
            if (!string.IsNullOrWhiteSpace(staffFilter))
                sql += " AND (StaffUsername LIKE @staffFilter OR StaffFullName LIKE @staffFilter) ";

            // Keyword: allow searching by name too
            if (!string.IsNullOrWhiteSpace(keyword))
                sql += " AND (StaffUsername LIKE @kw OR StaffFullName LIKE @kw) ";

            sql += " ORDER BY TotalAmount DESC, PaymentCount DESC;";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (AppSession.IsStaff && AppSession.CurrentUser != null)
                    cmd.Parameters.AddWithValue("@staffId", AppSession.CurrentUser.Id);

                if (!string.IsNullOrWhiteSpace(staffFilter))
                    cmd.Parameters.AddWithValue("@staffFilter", "%" + staffFilter + "%");

                if (!string.IsNullOrWhiteSpace(keyword))
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }

            // Friendly headers
            if (dt.Columns.Contains("StaffUsername")) dt.Columns["StaffUsername"].ColumnName = "Username";
            if (dt.Columns.Contains("StaffFullName")) dt.Columns["StaffFullName"].ColumnName = "Full Name";
            if (dt.Columns.Contains("PaymentCount")) dt.Columns["PaymentCount"].ColumnName = "Payments";
            if (dt.Columns.Contains("TotalAmount")) dt.Columns["TotalAmount"].ColumnName = "Total Amount";
            if (dt.Columns.Contains("LastPaymentAt")) dt.Columns["LastPaymentAt"].ColumnName = "Last Payment";
            if (dt.Columns.Contains("BookingCount")) dt.Columns["BookingCount"].ColumnName = "Bookings";
            if (dt.Columns.Contains("BookingsCreated")) dt.Columns["BookingsCreated"].ColumnName = "Bookings Created";
            if (dt.Columns.Contains("BookingsAssigned")) dt.Columns["BookingsAssigned"].ColumnName = "Bookings Assigned";

            return dt;
        }

        // -------------------------
        // Sidebar navigation
        // -------------------------
        private void DashboardBTN_Click(object sender, EventArgs e)
        {
            Form frm = AppSession.IsStaff ? new StaffDashboardForm() : new AdminDashboardForm();
            frm.Show();
            Hide();
        }

        private void ManageUserBTN_Click_1(object sender, EventArgs e)
        {
            if (!RoleGuard.RequireAdmin(this)) return;
            var frm = new ManageUsersForm();
            frm.Show();
            Hide();
        }

        private void MangeClientBTN_Click(object sender, EventArgs e)
        {
            var frm = new ManageClientsForm();
            frm.Show();
            Hide();
        }

        private void ServiceEventsBTN_Click(object sender, EventArgs e)
        {
            var frm = new ServiceEventsForm();
            frm.Show();
            Hide();
        }

        private void PaymentsBTN_Click(object sender, EventArgs e)
        {
            var frm = new PaymentsForm();
            frm.Show();
            Hide();
        }

        private void ReportsBTN_Click(object sender, EventArgs e)
        {
            var frm = new ReportsForm();
            frm.Show();
            Hide();
        }

        private void LogoutBTN_Click(object sender, EventArgs e)
        {
            AppSession.SignOut();
            var frm = new LoginForm();
            frm.Show();
            Hide();
        }

        // Designer event handlers (safe no-op)
        private void guna2HtmlLabel9_Click(object sender, EventArgs e) { }
        private void guna2HtmlLabel16_Click(object sender, EventArgs e) { }
        private void guna2HtmlLabel14_Click(object sender, EventArgs e) { }
    }
}