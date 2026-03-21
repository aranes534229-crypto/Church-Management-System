using ChurchMS1.Controllers;
using ChurchMS1.Repositories;
using ChurchMS1.Views.Dialogs;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ChurchMS1.Security;

namespace ChurchMS1.Views
{
    public partial class ManageClientsForm : Form
    {
        private readonly ClientController _clientController;
        private DataGridView? _grid;

        // ✅ Icon font for consistent action icons (SMALLER NOW)
        private readonly Font _iconFont = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular);

        // ✅ Search icon label (inside Search textbox)
        private Label? _searchIconLabel;

        // =========================
        // PAGING FIELDS
        // =========================
        private int _pageSize = 10;
        private int _currentPage = 1;

        private System.Collections.Generic.List<ChurchMS1.Models.Client> _filtered = new();
        private int _totalItems = 0;

        private Panel? _pagerPanel;
        private Label? _lblShowing;
        private FlowLayoutPanel? _pagerButtons;
        private Button? _btnPrev;
        private Button? _btnNext;

        // =========================
        // THEMED SCROLLBAR (CUSTOM)
        // =========================
        private Panel? _scrollTrack;
        private Panel? _scrollThumb;
        private bool _draggingThumb = false;
        private int _dragOffsetY = 0;

        // Theme colors (matches your vibe)
        private readonly Color _scrollTrackColor = Color.FromArgb(18, 8, 35);
        private readonly Color _scrollThumbColor = Color.FromArgb(140, 90, 255);
        private readonly Color _scrollThumbHoverColor = Color.FromArgb(170, 130, 255);

        // =========================
        // LAYOUT CONSTANTS (to avoid big gaps)
        // =========================
        private const int ContentPaddingLeft = 35;
        private const int ContentPaddingRight = 35;
        private const int ContentPaddingBottom = 20;
        // NOTE: Users felt there was still too much vertical whitespace.
        // Tighten the spacing so the list starts closer to the search area.
        private const int GapAfterSearch = 20;        // space between search box and "Client Lists"
        private const int GapAfterSectionTitle = 10;  // space between "Client Lists" and grid
        private const int GridToPagerGap = 12;        // space between grid and pager
        private const int ScrollReserve = 18;         // space for custom scrollbar track

        public ManageClientsForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            // Repo/controller
            _clientController = new ClientController(AppData.ClientsRepo);

            // Hook events
            AddClientsBtn.Click += AddClientsBtn_Click;
            Search.TextChanged += Search_TextChanged;

            // Search placeholder style (Guna2TextBox)
            Search.PlaceholderForeColor = Color.FromArgb(140, 140, 140);

            // ✅ Add Search icon inside the Search textbox
            AddSearchIconInsideTextbox();

            // Theme polish
            AddClientsBtn.FillColor = Color.FromArgb(140, 90, 255);
            AddClientsBtn.ForeColor = Color.White;
            AddClientsBtn.BorderRadius = 16;

            BuildGrid();
            BuildPager();
            BuildThemedScrollbar(); // ✅ add scrollbar

            // ✅ tighten layout (removes the large empty gap)
            ApplyLayout();

            // initial load (paged)
            _filtered = _clientController.GetAll();
            _currentPage = 1;
            LoadPagedGrid();

            // Keep grid + pager + scrollbar aligned on resize
            DailyPaymentsPanel.Resize += DailyPaymentsPanel_Resize;

            // ✅ keep icon aligned if Search textbox resizes/moves
            Search.Resize += (s, e) => PositionSearchIcon();
            Search.LocationChanged += (s, e) => PositionSearchIcon();
        }

        // =========================
        // SEARCH ICON INSIDE TEXTBOX
        // =========================
   
        // =========================
        // SEARCH ICON INSIDE GUNA2TEXTBOX (FIXED TEXT OFFSET)
        // =========================
        private void AddSearchIconInsideTextbox()
        {
            // Make textbox tall enough so text won't look "low"
            if (Search.Height < 36) Search.Height = 36;

            // ✅ Move placeholder + typed text to the right properly (Guna2 way)
            Search.TextOffset = new Point(28, 0);   // <-- this fixes "sink/left cut"
            Search.PlaceholderText = "Search by name or id";

            // Optional: ensure good text baseline
            Search.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // Create icon label only once
            if (_searchIconLabel == null)
            {
                _searchIconLabel = new Label
                {
                    AutoSize = false,
                    Text = "\uE721", // 🔍 (Segoe MDL2 search)
                    Font = new Font("Segoe MDL2 Assets", 11F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(140, 140, 140),
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = new Size(22, 22)
                };

                _searchIconLabel.Parent = Search;
                _searchIconLabel.BringToFront();
            }

            PositionSearchIcon();

            // Keep aligned always
            Search.Resize -= Search_AlignIcon;
            Search.Resize += Search_AlignIcon;

            Search.LocationChanged -= Search_AlignIcon;
            Search.LocationChanged += Search_AlignIcon;
        }

        private void Search_AlignIcon(object? sender, EventArgs e)
        {
            PositionSearchIcon();
        }

        private void PositionSearchIcon()
        {
            if (_searchIconLabel == null) return;

            int x = 6;
            int y = (Search.Height - _searchIconLabel.Height) / 2;

            // small lift for better centering
            y -= 1;
            if (y < 0) y = 0;

            _searchIconLabel.Location = new Point(x, y);
        }


        // =========================
        // RESIZE
        // =========================
        private void DailyPaymentsPanel_Resize(object? sender, EventArgs e)
        {
            ApplyLayout();
        }

        /// <summary>
        /// Keeps the content aligned and removes the big empty vertical gap by positioning
        /// the "Client Lists" section directly under the Search area, then letting the grid
        /// expand down to the pager.
        /// </summary>
        private void ApplyLayout()
        {
            // Move section title closer to Search
            if (guna2HtmlLabel12 != null && Search != null)
            {
                guna2HtmlLabel12.Top = Search.Bottom + GapAfterSearch;
                guna2HtmlLabel12.Left = ContentPaddingLeft + 2;
            }

            // Pager stays near the bottom
            if (_pagerPanel != null)
            {
                _pagerPanel.Left = ContentPaddingLeft;
                _pagerPanel.Width = DailyPaymentsPanel.Width - (ContentPaddingLeft + ContentPaddingRight);
                _pagerPanel.Top = DailyPaymentsPanel.Height - _pagerPanel.Height - ContentPaddingBottom;
            }

            // Grid fills the space between title and pager
            if (_grid != null)
            {
                int gridTop = (guna2HtmlLabel12?.Bottom ?? 0) + GapAfterSectionTitle;
                int pagerTop = _pagerPanel?.Top ?? (DailyPaymentsPanel.Height - 80);
                int gridHeight = Math.Max(120, pagerTop - gridTop - GridToPagerGap);

                _grid.Left = ContentPaddingLeft;
                _grid.Top = gridTop;
                _grid.Width = DailyPaymentsPanel.Width - (ContentPaddingLeft + ContentPaddingRight) - ScrollReserve;
                _grid.Height = gridHeight;
            }

            // ✅ keep scrollbar aligned
            AlignScrollbar();
            UpdateThemedScrollbar();
        }

        // =========================
        // NAVIGATION BUTTONS
        // =========================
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
            // already here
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

        private void ManageClientsForm_Load(object sender, EventArgs e)
        {
            RoleGuard.RequireLogin(this);
            // Keep sidebar consistent for Staff: hide the admin-only Manage User button AND its icon.
            RoleGuard.ApplySidebarRestrictions(ManageUserBTN, pictureBox1);

            // ✅ Ensure runtime positioning wins over any designer-time positions.
            // (BeginInvoke waits until the form has performed its initial layout.)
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

                ApplyLayout();
            });
        }

        private void guna2Panel8_Paint(object sender, PaintEventArgs e)
        {
            // optional
        }

        private void guna2HtmlLabel9_Click(object sender, EventArgs e)
        {
            // optional
        }

        // =========================
        // GRID BUILD
        // =========================
        private void BuildGrid()
        {
            if (_grid != null)
            {
                DailyPaymentsPanel.Controls.Remove(_grid);
                _grid.Dispose();
                _grid = null;
            }

            _grid = new DataGridView
            {
                Left = ContentPaddingLeft,
                Top = 290,
                Width = DailyPaymentsPanel.Width - (ContentPaddingLeft + ContentPaddingRight) - ScrollReserve,
                Height = DailyPaymentsPanel.Height - 410,

                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,

                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,

                BackgroundColor = Color.FromArgb(20, 10, 40),
                GridColor = Color.FromArgb(55, 35, 90),
                EnableHeadersVisualStyles = false,

                // ✅ No annoying selection tint for icon cells
                ShowCellToolTips = false,

                // ✅ Hide default scrollbars (we will add custom)
                ScrollBars = ScrollBars.None
            };

            // Header style
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35, 20, 65);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
            _grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _grid.ColumnHeadersHeight = 42;

            // Row style
            _grid.DefaultCellStyle.BackColor = Color.FromArgb(20, 10, 40);
            _grid.DefaultCellStyle.ForeColor = Color.White;
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 45, 120);
            _grid.DefaultCellStyle.SelectionForeColor = Color.White;
            _grid.DefaultCellStyle.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular);
            _grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // ✅ Slightly smaller row height so icons look tighter
            _grid.RowTemplate.Height = 34;

            // Columns
            _grid.Columns.Clear();
            _grid.Columns.Add("Id", "ID");
            _grid.Columns.Add("FullName", "Full Name");
            _grid.Columns.Add("ServiceType", "Service Type");
            _grid.Columns.Add("ContactNo", "Contact No.");
            _grid.Columns.Add("Email", "Email");
            _grid.Columns.Add("Address", "Address");
            _grid.Columns.Add("Notes", "Notes");

            // balance sizes
            _grid.Columns["Id"].FillWeight = 30;
            _grid.Columns["FullName"].FillWeight = 120;
            _grid.Columns["ServiceType"].FillWeight = 90;
            _grid.Columns["ContactNo"].FillWeight = 90;
            _grid.Columns["Email"].FillWeight = 110;
            _grid.Columns["Address"].FillWeight = 120;
            _grid.Columns["Notes"].FillWeight = 120;

            foreach (DataGridViewColumn col in _grid.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // ACTIONS: 3 button columns, ONLY the first has "Actions" header
            // ✅ Narrower so icons fit perfectly
            var viewBtn = new DataGridViewButtonColumn
            {
                Name = "View",
                HeaderText = "Actions",
                Text = "",
                UseColumnTextForButtonValue = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 52   // was 35
            };

            var editBtn = new DataGridViewButtonColumn
            {
                Name = "Edit",
                HeaderText = "",
                Text = "",
                UseColumnTextForButtonValue = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 40   // was 35
            };

            var deleteBtn = new DataGridViewButtonColumn
            {
                Name = "Delete",
                HeaderText = "",
                Text = "",
                UseColumnTextForButtonValue = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 40  // was 35
            };
            _grid.Columns.Add(viewBtn);
            _grid.Columns.Add(editBtn);
            _grid.Columns.Add(deleteBtn);

            _grid.Columns["View"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _grid.Columns["View"].HeaderCell.Style.Padding = new Padding(0);
            _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(0);

            _grid.Columns["Edit"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _grid.Columns["Delete"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            _grid.Columns["View"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _grid.Columns["Edit"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _grid.Columns["Delete"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // ✅ tighter padding so icons are not huge / not floating
            _grid.Columns["View"].DefaultCellStyle.Padding = new Padding(0);
            _grid.Columns["Edit"].DefaultCellStyle.Padding = new Padding(0);
            _grid.Columns["Delete"].DefaultCellStyle.Padding = new Padding(0);

            // events
            _grid.CellPainting += Grid_CellPainting;
            _grid.CellContentClick += Grid_CellContentClick;
            _grid.CellMouseMove += Grid_CellMouseMove;
            _grid.MouseLeave += Grid_MouseLeave;

            // ✅ sync thumb when grid scrolls (mouse wheel)
            _grid.Scroll += (s, e) => UpdateThemedScrollbar();
            _grid.MouseWheel += Grid_MouseWheel;

            DailyPaymentsPanel.Controls.Add(_grid);
            _grid.BringToFront();

            // Ensure the grid uses the tightened layout immediately
            ApplyLayout();
        }

        // =========================
        // THEMED SCROLLBAR (BUILD)
        // =========================
        private void BuildThemedScrollbar()
        {
            if (_scrollTrack != null)
            {
                DailyPaymentsPanel.Controls.Remove(_scrollTrack);
                _scrollTrack.Dispose();
                _scrollTrack = null;
            }

            if (_scrollThumb != null)
            {
                _scrollThumb.Dispose();
                _scrollThumb = null;
            }

            if (_grid == null) return;

            _scrollTrack = new Panel
            {
                Width = 12,
                BackColor = _scrollTrackColor
            };

            _scrollThumb = new Panel
            {
                Width = 8,
                Height = 60,
                Left = 2,
                Top = 2,
                BackColor = _scrollThumbColor,
                Cursor = Cursors.Hand
            };

            _scrollThumb.MouseEnter += (s, e) => _scrollThumb.BackColor = _scrollThumbHoverColor;
            _scrollThumb.MouseLeave += (s, e) =>
            {
                if (!_draggingThumb)
                    _scrollThumb.BackColor = _scrollThumbColor;
            };

            _scrollThumb.MouseDown += (s, e) =>
            {
                _draggingThumb = true;
                _dragOffsetY = e.Y;
                _scrollThumb.BackColor = _scrollThumbHoverColor;
            };

            _scrollThumb.MouseUp += (s, e) =>
            {
                _draggingThumb = false;
                _scrollThumb.BackColor = _scrollThumbColor;
            };

            _scrollThumb.MouseMove += (s, e) =>
            {
                if (!_draggingThumb) return;
                MoveThumbTo(_scrollThumb.Top + (e.Y - _dragOffsetY));
            };

            _scrollTrack.MouseDown += (s, e) =>
            {
                if (_scrollThumb == null) return;
                MoveThumbTo(e.Y - (_scrollThumb.Height / 2));
            };

            _scrollTrack.Controls.Add(_scrollThumb);
            DailyPaymentsPanel.Controls.Add(_scrollTrack);
            _scrollTrack.BringToFront();

            AlignScrollbar();
            UpdateThemedScrollbar();
        }

        private void AlignScrollbar()
        {
            if (_grid == null || _scrollTrack == null) return;

            _scrollTrack.Left = _grid.Right + 6; // outside the grid
            _scrollTrack.Top = _grid.Top;
            _scrollTrack.Height = _grid.Height;
        }

        private void Grid_MouseWheel(object? sender, MouseEventArgs e)
        {
            if (_grid == null) return;
            if (_grid.RowCount == 0) return;

            int deltaRows = (e.Delta > 0) ? -3 : 3;
            int current = _grid.FirstDisplayedScrollingRowIndex;
            int target = Math.Max(0, Math.Min(_grid.RowCount - 1, current + deltaRows));

            _grid.FirstDisplayedScrollingRowIndex = target;
            UpdateThemedScrollbar();
        }

        private void UpdateThemedScrollbar()
        {
            if (_grid == null || _scrollTrack == null || _scrollThumb == null) return;

            int totalRows = _grid.RowCount;
            int visibleRows = _grid.DisplayedRowCount(false);

            if (totalRows <= 0 || totalRows <= visibleRows)
            {
                _scrollTrack.Visible = false;
                return;
            }

            _scrollTrack.Visible = true;

            int trackHeight = _scrollTrack.Height;
            int thumbMin = 40;
            int thumbHeight = (int)(trackHeight * (visibleRows / (double)totalRows));
            thumbHeight = Math.Max(thumbMin, Math.Min(trackHeight - 6, thumbHeight));
            _scrollThumb.Height = thumbHeight;

            int first = _grid.FirstDisplayedScrollingRowIndex;
            int maxFirst = Math.Max(1, totalRows - visibleRows);

            double ratio = first / (double)maxFirst;
            int maxTop = trackHeight - _scrollThumb.Height - 4;
            int thumbTop = 2 + (int)(ratio * maxTop);

            _scrollThumb.Top = Math.Max(2, Math.Min(2 + maxTop, thumbTop));
        }

        private void MoveThumbTo(int newTop)
        {
            if (_grid == null || _scrollTrack == null || _scrollThumb == null) return;

            int maxTop = _scrollTrack.Height - _scrollThumb.Height - 4;
            int clamped = Math.Max(2, Math.Min(2 + maxTop, newTop));
            _scrollThumb.Top = clamped;

            int totalRows = _grid.RowCount;
            int visibleRows = _grid.DisplayedRowCount(false);
            int maxFirst = Math.Max(1, totalRows - visibleRows);

            double ratio = (clamped - 2) / (double)maxTop;
            int firstIndex = (int)Math.Round(ratio * maxFirst);

            firstIndex = Math.Max(0, Math.Min(maxFirst, firstIndex));
            _grid.FirstDisplayedScrollingRowIndex = firstIndex;
        }

        // =========================
        // BUILD PAGER UI
        // =========================
        private void BuildPager()
        {
            if (_pagerPanel != null)
            {
                DailyPaymentsPanel.Controls.Remove(_pagerPanel);
                _pagerPanel.Dispose();
                _pagerPanel = null;
            }

            _pagerPanel = new Panel
            {
                Height = 40,
                Left = ContentPaddingLeft,
                Width = DailyPaymentsPanel.Width - (ContentPaddingLeft + ContentPaddingRight),
                Top = DailyPaymentsPanel.Height - 95,
                BackColor = Color.Transparent
            };

            _lblShowing = new Label
            {
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Comic Sans MS", 9F, FontStyle.Regular),
                Left = 0,
                Top = 10,
                Text = "Showing 0 - 0 of 0"
            };

            _btnPrev = new Button
            {
                Text = "Prev",
                Width = 55,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(35, 20, 65)
            };
            _btnPrev.FlatAppearance.BorderSize = 0;
            _btnPrev.Click += (s, e) =>
            {
                if (_currentPage > 1)
                {
                    _currentPage--;
                    LoadPagedGrid();
                }
            };

            _btnNext = new Button
            {
                Text = "Next",
                Width = 55,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(35, 20, 65)
            };
            _btnNext.FlatAppearance.BorderSize = 0;
            _btnNext.Click += (s, e) =>
            {
                int totalPages = GetTotalPages();
                if (_currentPage < totalPages)
                {
                    _currentPage++;
                    LoadPagedGrid();
                }
            };

            _pagerButtons = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Top = 6
            };

            var rightPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Top = 6
            };

            rightPanel.Controls.Add(_btnPrev);
            rightPanel.Controls.Add(_pagerButtons);
            rightPanel.Controls.Add(_btnNext);

            rightPanel.Left = _pagerPanel.Width - rightPanel.PreferredSize.Width;
            rightPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            _pagerPanel.Controls.Add(_lblShowing);
            _pagerPanel.Controls.Add(rightPanel);

            DailyPaymentsPanel.Controls.Add(_pagerPanel);
            _pagerPanel.BringToFront();

            // Ensure pager is placed correctly (and grid expands above it)
            ApplyLayout();
        }

        private int GetTotalPages()
        {
            if (_pageSize <= 0) return 1;
            return (int)Math.Ceiling(_totalItems / (double)_pageSize);
        }

        private void LoadPagedGrid()
        {
            if (_grid == null) return;

            _totalItems = _filtered?.Count ?? 0;

            int totalPages = GetTotalPages();
            if (totalPages < 1) totalPages = 1;
            if (_currentPage > totalPages) _currentPage = totalPages;
            if (_currentPage < 1) _currentPage = 1;

            var pageData = (_filtered ?? new System.Collections.Generic.List<ChurchMS1.Models.Client>())
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            _grid.Rows.Clear();
            foreach (var c in pageData)
            {
                _grid.Rows.Add(c.Id, c.FullName, c.ServiceType, c.ContactNo, c.Email, c.Address, c.Notes);
            }

            int start = _totalItems == 0 ? 0 : ((_currentPage - 1) * _pageSize) + 1;
            int end = Math.Min(_currentPage * _pageSize, _totalItems);

            if (_lblShowing != null)
                _lblShowing.Text = $"Showing {start} - {end} of {_totalItems}";

            RenderPagerButtons();
            UpdateThemedScrollbar();
        }

        private void RenderPagerButtons()
        {
            if (_pagerButtons == null || _btnPrev == null || _btnNext == null) return;

            _pagerButtons.Controls.Clear();

            int totalPages = GetTotalPages();
            _btnPrev.Enabled = _currentPage > 1;
            _btnNext.Enabled = _currentPage < totalPages;

            void AddPageButton(int page)
            {
                var b = new Button
                {
                    Text = page.ToString(),
                    Width = 34,
                    Height = 28,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    BackColor = (page == _currentPage) ? Color.FromArgb(0, 120, 215) : Color.FromArgb(35, 20, 65),
                    Margin = new Padding(3, 0, 3, 0)
                };
                b.FlatAppearance.BorderSize = 0;

                b.Click += (s, e) =>
                {
                    _currentPage = page;
                    LoadPagedGrid();
                };

                _pagerButtons.Controls.Add(b);
            }

            void AddEllipsis()
            {
                var l = new Label
                {
                    Text = "...",
                    AutoSize = true,
                    ForeColor = Color.White,
                    Font = new Font("Comic Sans MS", 10F, FontStyle.Bold),
                    Padding = new Padding(6, 4, 6, 0)
                };
                _pagerButtons.Controls.Add(l);
            }

            if (totalPages <= 7)
            {
                for (int i = 1; i <= totalPages; i++) AddPageButton(i);
                return;
            }

            AddPageButton(1);

            int start = Math.Max(2, _currentPage - 1);
            int end = Math.Min(totalPages - 1, _currentPage + 1);

            if (start > 2) AddEllipsis();

            for (int i = start; i <= end; i++) AddPageButton(i);

            if (end < totalPages - 1) AddEllipsis();

            AddPageButton(totalPages);
        }

        // =========================
        // HAND CURSOR ON ACTIONS
        // =========================
        private void Grid_CellMouseMove(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (_grid == null) return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                _grid.Cursor = Cursors.Default;
                return;
            }

            var colName = _grid.Columns[e.ColumnIndex].Name;
            _grid.Cursor = (colName == "View" || colName == "Edit" || colName == "Delete")
                ? Cursors.Hand
                : Cursors.Default;
        }

        private void Grid_MouseLeave(object? sender, EventArgs e)
        {
            if (_grid == null) return;
            _grid.Cursor = Cursors.Default;
        }

        // =========================
        // PAINT ICON BUTTONS (SMALLER)
        // =========================
        private void Grid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (_grid == null) return;
            if (e.RowIndex < 0) return;

            var colName = _grid.Columns[e.ColumnIndex].Name;
            if (colName != "View" && colName != "Edit" && colName != "Delete")
                return;

            e.Handled = true;
            e.PaintBackground(e.CellBounds, true);

            string glyph = "";
            Color iconColor = Color.White;

            if (colName == "View")
            {
                glyph = "\uE890"; // 👁
                iconColor = Color.FromArgb(0, 180, 255);
            }
            else if (colName == "Edit")
            {
                glyph = "\uE70F"; // ✏
                iconColor = Color.FromArgb(180, 150, 255);
            }
            else if (colName == "Delete")
            {
                glyph = "\uE74D"; // 🗑
                iconColor = Color.FromArgb(255, 120, 160);
            }

            // ✅ Base box
            var drawRect = Rectangle.Inflate(e.CellBounds, -9, -9);

            // ✅ Pull icons closer together WITHOUT shrinking columns
            // View moves right, Delete moves left, Edit stays center
            int xOffset = 0;
            if (colName == "View") xOffset = +10;
            if (colName == "Edit") xOffset = -5;
            if (colName == "Delete") xOffset = -13;

            drawRect.Offset(xOffset, -2);

            TextRenderer.DrawText(
                e.Graphics,
                glyph,
                _iconFont,
                drawRect,
                iconColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding
            );
        }

        // =========================
        // ADD CLIENT
        // =========================
        private void AddClientsBtn_Click(object? sender, EventArgs e)
        {
            using var dlg = new AddEditClientDialog(AddEditClientDialog.DialogMode.Add);

            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ResultClient != null)
            {
                var c = dlg.ResultClient;

                _clientController.Add(
                    c.FullName,
                    c.ServiceType,
                    c.ContactNo,
                    c.Email,
                    c.Address,
                    c.Notes
                );

                _filtered = string.IsNullOrWhiteSpace(Search.Text)
                    ? _clientController.GetAll()
                    : _clientController.Search(Search.Text);

                _currentPage = 1;
                LoadPagedGrid();
            }
        }

        // =========================
        // VIEW / EDIT / DELETE
        // =========================
        private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_grid == null) return;
            if (e.RowIndex < 0) return;

            var columnName = _grid.Columns[e.ColumnIndex].Name;
            int id = Convert.ToInt32(_grid.Rows[e.RowIndex].Cells["Id"].Value);

            if (columnName == "View")
            {
                var client = _clientController.GetAll().FirstOrDefault(x => x.Id == id);
                if (client == null)
                {
                    MessageBox.Show("Client not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using var dlg = new ViewClientDialog(client);
                dlg.ShowDialog(this);
                return;
            }

            if (columnName == "Edit")
            {
                var client = _clientController.GetAll().FirstOrDefault(x => x.Id == id);
                if (client == null)
                {
                    MessageBox.Show("Client not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using var dlg = new AddEditClientDialog(AddEditClientDialog.DialogMode.Edit, client);

                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ResultClient != null)
                {
                    var c = dlg.ResultClient;

                    _clientController.Update(
                        id,
                        c.FullName,
                        c.ServiceType,
                        c.ContactNo,
                        c.Email,
                        c.Address,
                        c.Notes
                    );

                    _filtered = string.IsNullOrWhiteSpace(Search.Text)
                        ? _clientController.GetAll()
                        : _clientController.Search(Search.Text);

                    LoadPagedGrid();
                }

                return;
            }

            if (columnName == "Delete")
            {
                var confirm = MessageBox.Show(
                    "Are you sure you want to delete this client?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm == DialogResult.Yes)
                {
                    _clientController.Delete(id);

                    _filtered = string.IsNullOrWhiteSpace(Search.Text)
                        ? _clientController.GetAll()
                        : _clientController.Search(Search.Text);

                    int totalPages = GetTotalPages();
                    if (_currentPage > totalPages) _currentPage = totalPages;

                    LoadPagedGrid();
                }

                return;
            }
        }

        // =========================
        // SEARCH (PAGED)
        // =========================
        private void Search_TextChanged(object? sender, EventArgs e)
        {
            var keyword = Search.Text;

            _filtered = _clientController.Search(keyword);
            _currentPage = 1;
            LoadPagedGrid();
        }
    }
}
