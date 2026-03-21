using System;
using System.Linq;
using System.Windows.Forms;
using ChurchMS1.Repositories;
using ChurchMS1.Security;
using ChurchMS1.Models;
using ChurchMS1.Views.Dialogs;

namespace ChurchMS1.Views
{
    public partial class PaymentsForm : Form
    {
                private readonly System.Drawing.Font _iconFont = new System.Drawing.Font("Segoe MDL2 Assets", 12F, System.Drawing.FontStyle.Regular);

private DataGridView _grid = new DataGridView();
        private BindingSource _bs = new BindingSource();

        // paging (match ServiceEventsForm behavior)
        private int _pageSize = 10;
        private int _currentPage = 1;
        private int _totalItems = 0;

        private Panel? _pagerPanel;
        private Label? _lblShowing;
        private Button? _btnPrev;
        private Button? _btnNext;
        private FlowLayoutPanel? _pagerButtons;

        public PaymentsForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            // wire up
            AddUsersBtn.Click += AddUsersBtn_Click;
            Search.TextChanged += Search_TextChanged;

            BuildGrid();
            BuildPager();

            DailyPaymentsPanel.Resize += DailyPaymentsPanel_Resize;
        }

        private void PaymentsForm_Load(object sender, EventArgs e)
        {
            RoleGuard.RequireLogin(this);
            // Staff should not see admin-only Manage User (button + icon).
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
_currentPage = 1;
            LoadPagedPayments();
        }

        private void BuildGrid()
        {
            if (_grid != null)
            {
                DailyPaymentsPanel.Controls.Remove(_grid);
                _grid.Dispose();
            }

            _grid = new DataGridView
            {
                Parent = DailyPaymentsPanel,
                Left = 35,
                Top = 290,
                Width = DailyPaymentsPanel.Width - 70 - 18,
                Height = Math.Max(150, DailyPaymentsPanel.Height - 410),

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

                BackgroundColor = System.Drawing.Color.FromArgb(20, 10, 40),
                GridColor = System.Drawing.Color.FromArgb(55, 35, 90),
                EnableHeadersVisualStyles = false,

                ShowCellToolTips = true,
                ScrollBars = ScrollBars.None
            };

            // Header style
            _grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(35, 20, 65);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold);
            _grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _grid.ColumnHeadersHeight = 42;

            // Row style
            _grid.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 10, 40);
            _grid.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            _grid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(70, 45, 120);
            _grid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            _grid.DefaultCellStyle.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular);
            _grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _grid.RowTemplate.Height = 34;

            _grid.AutoGenerateColumns = false;
            _grid.Columns.Clear();

            var colId = new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", DataPropertyName = "Id" };
            var colClient = new DataGridViewTextBoxColumn { Name = "Client", HeaderText = "Client", DataPropertyName = "ClientName" };
            var colService = new DataGridViewTextBoxColumn { Name = "ServiceEvent", HeaderText = "Service/Event", DataPropertyName = "ServiceName" };
            var colAmount = new DataGridViewTextBoxColumn { Name = "Amount", HeaderText = "Amount", DataPropertyName = "AmountText" };
            var colPaidAt = new DataGridViewTextBoxColumn { Name = "PaidAt", HeaderText = "Date", DataPropertyName = "PaidAtText" };

            _grid.Columns.Add(colId);
            _grid.Columns.Add(colClient);
            _grid.Columns.Add(colService);
            _grid.Columns.Add(colAmount);
            _grid.Columns.Add(colPaidAt);

            if (AppSession.IsAdmin)
            {
                var colVerified = new DataGridViewTextBoxColumn { Name = "Verified", HeaderText = "Verified", DataPropertyName = "VerifiedText" };
                _grid.Columns.Add(colVerified);
            }

            var viewBtn = new DataGridViewButtonColumn
            {
                Name = "View",
                HeaderText = "Actions",
                Text = "",
                UseColumnTextForButtonValue = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 52
            };

            var editBtn = new DataGridViewButtonColumn
            {
                Name = "Edit",
                HeaderText = "",
                Text = "",
                UseColumnTextForButtonValue = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 52
            };

            _grid.Columns.Add(viewBtn);
            _grid.Columns.Add(editBtn);

            if (AppSession.IsAdmin)
            {
                var verifyBtn = new DataGridViewButtonColumn
                {
                    Name = "Verify",
                    HeaderText = "",
                    Text = "",
                    UseColumnTextForButtonValue = false,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    Width = 72
                };
                _grid.Columns.Add(verifyBtn);
            }

            var deleteBtn = new DataGridViewButtonColumn
            {
                Name = "Delete",
                HeaderText = "",
                Text = "",
                UseColumnTextForButtonValue = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 52
            };

            _grid.Columns.Add(deleteBtn);

            colId.FillWeight = 25;
            colClient.FillWeight = 80;
            colService.FillWeight = 95;
            colAmount.FillWeight = 45;
            colPaidAt.FillWeight = 65;
            if (AppSession.IsAdmin)
                _grid.Columns["Verified"].FillWeight = 40;

            foreach (DataGridViewColumn col in _grid.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            _grid.CellPainting += Grid_CellPainting;
            _grid.CellContentClick += Grid_CellContentClick;

            _grid.DataSource = _bs;
            _grid.BringToFront();
        }

        private void DailyPaymentsPanel_Resize(object? sender, EventArgs e)
        {
            if (_grid == null) return;

            // keep grid height above pager
            _grid.Width = DailyPaymentsPanel.Width - 70 - 18;
            _grid.Height = Math.Max(150, DailyPaymentsPanel.Height - 410);

            if (_pagerPanel != null)
            {
                _pagerPanel.Left = 25;
                _pagerPanel.Width = DailyPaymentsPanel.Width - 50;
                _pagerPanel.Top = DailyPaymentsPanel.Height - 70;
            }
        }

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
                Left = 25,
                Width = DailyPaymentsPanel.Width - 50,
                Top = DailyPaymentsPanel.Height - 70,
                BackColor = System.Drawing.Color.Transparent
            };

            _lblShowing = new Label
            {
                AutoSize = true,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular),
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
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.FromArgb(35, 20, 65)
            };
            _btnPrev.FlatAppearance.BorderSize = 0;
            _btnPrev.Click += (s, e) =>
            {
                if (_currentPage > 1)
                {
                    _currentPage--;
                    LoadPagedPayments();
                }
            };

            _btnNext = new Button
            {
                Text = "Next",
                Width = 55,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.FromArgb(35, 20, 65)
            };
            _btnNext.FlatAppearance.BorderSize = 0;
            _btnNext.Click += (s, e) =>
            {
                int totalPages = GetTotalPages();
                if (_currentPage < totalPages)
                {
                    _currentPage++;
                    LoadPagedPayments();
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
                    ForeColor = System.Drawing.Color.White,
                    BackColor = (page == _currentPage)
                        ? System.Drawing.Color.FromArgb(0, 120, 215)
                        : System.Drawing.Color.FromArgb(35, 20, 65),
                    Margin = new Padding(3, 0, 3, 0)
                };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (s, e) =>
                {
                    _currentPage = page;
                    LoadPagedPayments();
                };
                _pagerButtons.Controls.Add(b);
            }

            void AddEllipsis()
            {
                var l = new Label
                {
                    Text = "...",
                    AutoSize = true,
                    ForeColor = System.Drawing.Color.White,
                    Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold),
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

        private void LoadPagedPayments()
        {
            if (!AppSession.IsSignedIn) return;

            var q = (Search.Text ?? string.Empty).Trim();

            var items = AppSession.IsAdmin
                ? AppData.PaymentsRepo.GetAll()
                : AppData.PaymentsRepo.GetByCreator(AppSession.CurrentUser!.Id);

            // map to view rows
            var rows = items.Select(p =>
            {
                var c = AppData.ClientsRepo.GetById(p.ClientId);
                var s = AppData.ServiceEventsRepo.GetById(p.ServiceEventId);
                return new
                {
                    p.Id,
                    ClientName = c?.FullName ?? "Unknown",
                    ServiceName = s == null ? "Unknown" : $"{s.Name} ({s.Category})",
                    AmountText = p.Amount.ToString("0.00"),
                    PaidAtText = p.PaidAt.ToString("MM/dd/yyyy hh:mm tt"),
                    VerifiedText = p.IsVerified ? "Yes" : "No",
                    p.IsVerified,
                    Payment = p
                };
            }).ToList();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var qq = q.ToLowerInvariant();
                rows = rows.Where(r =>
                    (r.ClientName ?? "").ToLowerInvariant().Contains(qq) ||
                    (r.ServiceName ?? "").ToLowerInvariant().Contains(qq) ||
                    r.Id.ToString().Contains(qq)
                ).ToList();
            }

            // always newest first
            rows = rows.OrderByDescending(r => r.Id).ToList();

            _totalItems = rows.Count;
            int totalPages = GetTotalPages();
            if (_currentPage > totalPages) _currentPage = totalPages;
            if (_currentPage < 1) _currentPage = 1;

            var pageRows = rows
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            _bs.DataSource = pageRows;

            int startIndex = _totalItems == 0 ? 0 : ((_currentPage - 1) * _pageSize) + 1;
            int endIndex = Math.Min(_currentPage * _pageSize, _totalItems);
            if (_lblShowing != null)
                _lblShowing.Text = $"Showing {startIndex} - {endIndex} of {_totalItems}";

            RenderPagerButtons();
        }

        private void AddUsersBtn_Click(object? sender, EventArgs e)
        {
            var dlg = new AddEditPaymentDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                _currentPage = 1;
                LoadPagedPayments();
            }
        }

        private void Search_TextChanged(object? sender, EventArgs e)
        {
            _currentPage = 1;
            LoadPagedPayments();
        }

        private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex < 0) return;

            var row = _bs[e.RowIndex];
            var paymentProp = row.GetType().GetProperty("Payment");
            var payment = paymentProp?.GetValue(row) as Payment;
            if (payment == null) return;

            var colName = _grid.Columns[e.ColumnIndex].Name;

            if (colName == "View")
            {
                new ViewPaymentDialog(payment).ShowDialog(this);
                return;
            }

            if (colName == "Edit")
            {
                if (!AppSession.IsAdmin && payment.CreatedByUserId != AppSession.CurrentUser!.Id)
                {
                    MessageBox.Show("You can only edit your own transactions.", "Access", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dlg = new AddEditPaymentDialog(payment);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    LoadPagedPayments();
                return;
            }

            if (colName == "Verify")
            {
                if (!AppSession.IsAdmin) return;

                if (payment.IsVerified)
                    AppData.PaymentsRepo.Unverify(payment.Id);
                else
                    AppData.PaymentsRepo.Verify(payment.Id, AppSession.CurrentUser!.Id);

                LoadPagedPayments();
                return;
            }

            if (colName == "Delete")
            {
                if (!AppSession.IsAdmin && payment.CreatedByUserId != AppSession.CurrentUser!.Id)
                {
                    MessageBox.Show("You can only delete your own transactions.", "Access", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Delete this payment record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    AppData.PaymentsRepo.Delete(payment.Id);
                    LoadPagedPayments();
                }
                return;
            }
        }

        
        private void Grid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var colName = _grid.Columns[e.ColumnIndex].Name;
            if (colName != "View" && colName != "Edit" && colName != "Delete" && colName != "Verify")
                return;

            e.Handled = true;
            e.PaintBackground(e.CellBounds, true);

            string glyph = colName switch
            {
                "View" => "\uE890",   // eye
                "Edit" => "\uE70F",   // pencil
                "Delete" => "\uE74D", // trash
                "Verify" => "\uE73E", // check
                _ => ""
            };

            var drawRect = System.Drawing.Rectangle.Inflate(e.CellBounds, -9, -9);
            TextRenderer.DrawText(
                e.Graphics,
                glyph,
                _iconFont,
                drawRect,
                System.Drawing.Color.FromArgb(180, 150, 255),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );

            if (colName == "Verify")
            {
                var rowObj = _bs[e.RowIndex];
                var paymentProp = rowObj.GetType().GetProperty("Payment");
                var payment = paymentProp?.GetValue(rowObj) as Payment;
                if (payment != null && payment.IsVerified)
                {
                    using var b = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0, 200, 120));
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.FillEllipse(b, e.CellBounds.Right - 14, e.CellBounds.Top + 6, 6, 6);
                }
            }
        }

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
            // role-based routing (Admin catalog, Staff schedule)
            Form frm = AppSession.IsAdmin ? new ServiceEventsForm() : new ServiceEventsForm();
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

        // -----------------------------------------------------------------
        // WinForms Designer event handlers
        // -----------------------------------------------------------------
        // These are referenced by PaymentsForm.Designer.cs. If they are missing,
        // Visual Studio cannot open the designer surface.
        private void guna2HtmlLabel9_Click(object sender, EventArgs e)
        {
            // header label click (no action needed)
        }

        private void guna2HtmlLabel14_Click(object sender, EventArgs e)
        {
            // label click (no action needed)
        }
    }
}
