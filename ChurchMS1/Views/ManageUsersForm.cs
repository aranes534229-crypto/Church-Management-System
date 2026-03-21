using ChurchMS1.Controllers;
using ChurchMS1.Repositories;
using ChurchMS1.Views.Dialogs;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ChurchMS1.Security;
using Guna.UI2.WinForms;

namespace ChurchMS1.Views
{
    public partial class ManageUsersForm : Form
    {
        private readonly UserController _userController;
        private DataGridView? _grid;

        // ✅ Icon font like ManageClientsForm
        private readonly Font _iconFont = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular);

        // ✅ Search icon inside textbox
        private Label? _searchIconLabel;

        // =========================
        // PAGING
        // =========================
        private int _pageSize = 10;
        private int _currentPage = 1;

        private System.Collections.Generic.List<ChurchMS1.Models.User> _filtered = new();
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

        private readonly Color _scrollTrackColor = Color.FromArgb(18, 8, 35);
        private readonly Color _scrollThumbColor = Color.FromArgb(140, 90, 255);
        private readonly Color _scrollThumbHoverColor = Color.FromArgb(170, 130, 255);

        public ManageUsersForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            

            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;
AddSecurityRecoveryButtons();

            // ✅ Controller (same style as clients)
            _userController = new UserController(AppData.UsersRepo);

            // Hook events
            AddUsersBtn.Click += AddUsersBtn_Click;
            Search.TextChanged += Search_TextChanged;

            // Search placeholder style
            Search.PlaceholderForeColor = Color.FromArgb(140, 140, 140);

            // Add search icon
            AddSearchIconInsideTextbox();

            // Button theme
            AddUsersBtn.FillColor = Color.FromArgb(140, 90, 255);
            AddUsersBtn.ForeColor = Color.White;
            AddUsersBtn.BorderRadius = 16;

            // Show admin-only buttons (created in Designer)
            btnResetRequests.Visible = AppSession.IsAdmin;
            btnRecovery.Visible = AppSession.IsAdmin;

            btnResetRequests.Click += (_, __) =>
            {
                using var dlg = new PasswordResetRequestsDialog();
                dlg.ShowDialog(this);
            };

            btnRecovery.Click += (_, __) =>
            {
                if (AppSession.CurrentUser == null) return;
                using var dlg = new SetRecoveryQuestionDialog(AppSession.CurrentUser.Id);
                dlg.ShowDialog(this);
            };

            BuildGrid();
            BuildPager();
            BuildThemedScrollbar();

            // initial load
            _filtered = _userController.GetAll();
            _currentPage = 1;
            LoadPagedGrid();

            // keep aligned on resize
            DailyPaymentsPanel.Resize += DailyPaymentsPanel_Resize;

            // keep icon aligned on search resize/move
            Search.Resize += (s, e) => PositionSearchIcon();
            Search.LocationChanged += (s, e) => PositionSearchIcon();
        }

        // This exists because Designer wires Load += ManageUsersForm_Load;
        private void ManageUsersForm_Load(object sender, EventArgs e)
        {
            RoleGuard.RequireLogin(this);
            if (!AppSession.IsAdmin)
            {
                MessageBox.Show("Access denied. Admin only.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                var dash = new AdminDashboardForm();
                dash.Show();
                this.Hide();
                return;
            }

            // Admin sees all items (no restrictions)
        }

        // =========================
        // SEARCH ICON INSIDE GUNA2TEXTBOX
        // =========================
        private void AddSearchIconInsideTextbox()
        {
            if (Search.Height < 36) Search.Height = 36;

            Search.TextOffset = new Point(28, 0);
            Search.PlaceholderText = "Search by id, name, username, role, status";
            Search.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            if (_searchIconLabel == null)
            {
                _searchIconLabel = new Label
                {
                    AutoSize = false,
                    Text = "\uE721",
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

            Search.Resize -= Search_AlignIcon;
            Search.Resize += Search_AlignIcon;

            Search.LocationChanged -= Search_AlignIcon;
            Search.LocationChanged += Search_AlignIcon;
        }

        private void Search_AlignIcon(object? sender, EventArgs e) => PositionSearchIcon();

        private void PositionSearchIcon()
        {
            if (_searchIconLabel == null) return;

            int x = 6;
            int y = (Search.Height - _searchIconLabel.Height) / 2;
            y -= 1;
            if (y < 0) y = 0;

            _searchIconLabel.Location = new Point(x, y);
        }

        // =========================
        // RESIZE (grid + pager + scrollbar)
        // =========================
        private void DailyPaymentsPanel_Resize(object? sender, EventArgs e)
        {
            if (_grid == null) return;

            int gridTop = guna2HtmlLabel12.Bottom + 18;

            _grid.Left = 35;
            _grid.Top = gridTop;
            _grid.Width = DailyPaymentsPanel.Width - 70 - 18;
            _grid.Height = DailyPaymentsPanel.Height - (gridTop + 120);

            if (_pagerPanel != null)
            {
                _pagerPanel.Left = 35;
                _pagerPanel.Width = DailyPaymentsPanel.Width - 70;
                _pagerPanel.Top = DailyPaymentsPanel.Height - 95;
            }

            AlignScrollbar();
            UpdateThemedScrollbar();
        }

        // =========================
        // GRID BUILD (LIKE ManageClients)
        // =========================
        private void BuildGrid()
        {
            if (_grid != null)
            {
                DailyPaymentsPanel.Controls.Remove(_grid);
                _grid.Dispose();
                _grid = null;
            }

            int gridTop = guna2HtmlLabel12.Bottom + 18;

            _grid = new DataGridView
            {
                Left = 35,
                Top = gridTop,
                Width = DailyPaymentsPanel.Width - 70 - 18,
                Height = DailyPaymentsPanel.Height - (gridTop + 120),

                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,

                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,

                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(55, 35, 90),

                BackgroundColor = Color.FromArgb(20, 10, 40),
                EnableHeadersVisualStyles = false,

                ScrollBars = ScrollBars.None,

                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ShowCellToolTips = false
            };

            _grid.ColumnHeadersVisible = true;
            _grid.ColumnHeadersHeight = 45;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 25, 80);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            _grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            _grid.DefaultCellStyle.BackColor = Color.FromArgb(20, 10, 40);
            _grid.DefaultCellStyle.ForeColor = Color.White;
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 45, 120);
            _grid.DefaultCellStyle.SelectionForeColor = Color.White;
            _grid.DefaultCellStyle.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular);
            _grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            _grid.RowTemplate.Height = 34;

            _grid.Columns.Clear();

            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", FillWeight = 20 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Full Name", FillWeight = 70 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Role", HeaderText = "Role", FillWeight = 55 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Status", FillWeight = 45 });

            // ✅ Actions: 3 columns but ONLY the first has header "Actions"
            var viewBtn = new DataGridViewButtonColumn
            {
                Name = "View",
                HeaderText = "Actions",
                Text = "",
                UseColumnTextForButtonValue = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 70 // ✅ increased from 52 so "Actions" won't get cut
            };

            var editBtn = new DataGridViewButtonColumn
            {
                Name = "Edit",
                HeaderText = "",
                Text = "",
                UseColumnTextForButtonValue = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 40
            };

            var deleteBtn = new DataGridViewButtonColumn
            {
                Name = "Delete",
                HeaderText = "",
                Text = "",
                UseColumnTextForButtonValue = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 40
            };

            _grid.Columns.Add(viewBtn);
            _grid.Columns.Add(editBtn);
            _grid.Columns.Add(deleteBtn);

            // Align ID + Status
            _grid.Columns["Id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _grid.Columns["Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            _grid.Columns["Status"].DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            // Align action buttons center
            _grid.Columns["View"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _grid.Columns["Edit"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _grid.Columns["Delete"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // ✅ ACTIONS HEADER FIX: move the "Actions" header a bit LEFT
            _grid.Columns["View"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            _grid.Columns["View"].HeaderCell.Style.Padding = new Padding(6, 0, 0, 0);

            // ✅ events
            _grid.CellPainting += Grid_CellPainting;
            _grid.CellContentClick += Grid_CellContentClick;
            _grid.CellMouseMove += Grid_CellMouseMove;
            _grid.MouseLeave += Grid_MouseLeave;

            _grid.Scroll += (s, e) => UpdateThemedScrollbar();
            _grid.MouseWheel += Grid_MouseWheel;

            DailyPaymentsPanel.Controls.Add(_grid);
            _grid.BringToFront();
        }

        // =========================
        // THEMED SCROLLBAR (same as clients)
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

            _scrollTrack.Left = _grid.Right + 6;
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
        // PAGER (same as clients)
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
                Left = 35,
                Width = DailyPaymentsPanel.Width - 70,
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

            var pageData = (_filtered ?? new System.Collections.Generic.List<ChurchMS1.Models.User>())
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            _grid.Rows.Clear();
            foreach (var u in pageData)
            {
                _grid.Rows.Add(u.Id, u.FullName, u.Role, u.Status);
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
        // PAINT ICON BUTTONS (same as clients)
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

            var drawRect = Rectangle.Inflate(e.CellBounds, -9, -9);

            int xOffset = 0;
            if (colName == "View") xOffset = +4;
            if (colName == "Edit") xOffset = -12;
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
        // ADD STAFF (UPDATED: try/catch)
        // =========================
        private void AddUsersBtn_Click(object? sender, EventArgs e)
        {
            using var dlg = new AddEditStaffDialog(AddEditStaffDialog.DialogMode.Add);

            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ResultUser != null)
            {
                try
                {
                    var u = dlg.ResultUser;

                    _userController.Add(u.FullName, u.Username, u.Password, u.Role, u.Status);

                    _filtered = string.IsNullOrWhiteSpace(Search.Text)
                        ? _userController.GetAll()
                        : _userController.Search(Search.Text);

                    _currentPage = 1;
                    LoadPagedGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // =========================
        // VIEW / EDIT / DELETE (UPDATED: try/catch for Edit/Delete)
        // =========================
        private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_grid == null) return;
            if (e.RowIndex < 0) return;

            var columnName = _grid.Columns[e.ColumnIndex].Name;
            int id = Convert.ToInt32(_grid.Rows[e.RowIndex].Cells["Id"].Value);

            var staff = _userController.GetAll().FirstOrDefault(x => x.Id == id);
            if (staff == null)
            {
                MessageBox.Show("Staff not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (columnName == "View")
            {
                using var dlg = new ViewStaffDialog(staff);
                dlg.ShowDialog(this);
                return;
            }

            if (columnName == "Edit")
            {
                using var dlg = new AddEditStaffDialog(AddEditStaffDialog.DialogMode.Edit, staff);

                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ResultUser != null)
                {
                    try
                    {
                        var u = dlg.ResultUser;

                        _userController.Update(
                            id,
                            u.FullName,
                            u.Username,
                            u.Password,
                            u.Role,
                            u.Status
                        );

                        _filtered = string.IsNullOrWhiteSpace(Search.Text)
                            ? _userController.GetAll()
                            : _userController.Search(Search.Text);

                        LoadPagedGrid();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                return;
            }

            if (columnName == "Delete")
            {
                var confirm = MessageBox.Show(
                    "Are you sure you want to delete this staff?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        _userController.Delete(id);

                        _filtered = string.IsNullOrWhiteSpace(Search.Text)
                            ? _userController.GetAll()
                            : _userController.Search(Search.Text);

                        int totalPages = GetTotalPages();
                        if (_currentPage > totalPages) _currentPage = totalPages;

                        LoadPagedGrid();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                return;
            }
        }

        // =========================
        // SEARCH (PAGED) same as clients
        // =========================
        private void Search_TextChanged(object? sender, EventArgs e)
        {
            var keyword = Search.Text;

            _filtered = _userController.Search(keyword);
            _currentPage = 1;
            LoadPagedGrid();
        }

        // =========================
        // YOUR SIDE NAV (unchanged)
        // =========================
        private void DashboardBTN_Click(object sender, EventArgs e)
        {
            var frm = new AdminDashboardForm();
            frm.Show();
            Hide();
        }

        private void ManageUserBTN_Click(object sender, EventArgs e)
        {
            var frm = new ManageUsersForm();
            frm.Show();
            Hide();
        }

        private void ManageClientBTN_Click(object sender, EventArgs e)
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

        // WinForms Designer event handler (referenced by ManageUsersForm.Designer.cs)
        private void guna2HtmlLabel9_Click(object sender, EventArgs e)
        {
            // header label click (no action needed)
        }

        // WinForms Designer event handler (referenced by ManageUsersForm.Designer.cs)
        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {
            // no custom painting required
        }

        private void AddSecurityRecoveryButtons()
        {
            if (!AppSession.IsAdmin) return;

            // Add clean buttons without touching Designer code.
            try
            {
                var parent = AddUsersBtn?.Parent;
                if (parent == null) return;

                // 1) Reset Requests
                var btnRequests = new Guna2Button
                {
                    Text = "Reset Requests",
                    BorderRadius = AddUsersBtn.BorderRadius,
                    BorderThickness = AddUsersBtn.BorderThickness,
                    FillColor = AddUsersBtn.FillColor,
                    ForeColor = AddUsersBtn.ForeColor,
                    Font = new Font(AddUsersBtn.Font.FontFamily, 10F, FontStyle.Bold),
                    BackColor = Color.Transparent,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Size = new Size(140, AddUsersBtn.Height),
                    Location = new Point(AddUsersBtn.Left - 140 - 10, AddUsersBtn.Top)
                };

                btnRequests.Click += (_, __) =>
                {
                    using var dlg = new PasswordResetRequestsDialog();
                    dlg.ShowDialog(this);
                };

                // 2) Recovery Settings (Admin)
                var btnRecovery = new Guna2Button
                {
                    Text = "Recovery",
                    BorderRadius = AddUsersBtn.BorderRadius,
                    BorderThickness = AddUsersBtn.BorderThickness,
                    FillColor = AddUsersBtn.FillColor,
                    ForeColor = AddUsersBtn.ForeColor,
                    Font = new Font(AddUsersBtn.Font.FontFamily, 10F, FontStyle.Bold),
                    BackColor = Color.Transparent,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Size = new Size(120, AddUsersBtn.Height),
                    Location = new Point(btnRequests.Left - 120 - 10, AddUsersBtn.Top)
                };

                btnRecovery.Click += (_, __) =>
                {
                    if (AppSession.CurrentUser == null) return;
                    using var dlg = new SetRecoveryQuestionDialog(AppSession.CurrentUser.Id);
                    dlg.ShowDialog(this);
                };

                parent.Controls.Add(btnRequests);
                parent.Controls.Add(btnRecovery);

                btnRequests.BringToFront();
                btnRecovery.BringToFront();
            }
            catch
            {
                // UI-only enhancement; ignore if anything goes wrong.
            }
        }

    }
}