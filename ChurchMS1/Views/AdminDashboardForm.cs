using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ChurchMS1.Security;
using ChurchMS1.Repositories;
using ChurchMS1.Models;
using System.Linq;
using Guna.UI2.WinForms;
using ChurchMS1.Views.Dialogs;

namespace ChurchMS1.Views
{
    public partial class AdminDashboardForm : Form
    {
        private PictureBox? _lineChart;
        private PictureBox? _barChart;
        private TableLayoutPanel? _dailyPaymentsTable;
        private Label? _dpTodayPayments;
        private Label? _dpMonthPayments;
        private Label? _dpAllPayments;
        private Label? _dpTodayUnverified;
        private Label? _dpMonthUnverified;
        private Label? _dpAllUnverified;
        private bool _chartsInitialized = false;
        private readonly ToolTip _kpiToolTip = new ToolTip();
        private Guna2Button? _btnAuditLogs;
        public AdminDashboardForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            EnsureAuditLogsShortcut();
            SetupClickableKpis();
            this.Shown += (_, __) => { EnsureCharts(); EnsureDailyPaymentsSummary(); RefreshDashboard(); };
            this.Resize += (_, __) => { if (_chartsInitialized) RenderCharts(); };
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            RoleGuard.RequireLogin(this);
            // Staff should not see admin-only modules
            // Hide BOTH the button and its icon for Staff so the sidebar doesn't look "half done".
            RoleGuard.ApplySidebarRestrictions(ManageUserBTN, pictureBox1);

            // ✅ Remove the "hole" left by the hidden Manage User item (Staff UI).
            RoleGuard.RunOnceOnShown(this, () =>
            {
                RoleGuard.ReflowSidebarForStaff(
                    gap: 12,
                    (pictureBoxIcon, DashboardBTN),
                    (pictureBox1, ManageUserBTN),
                    (pictureBox2, ManageClientBTN),
                    (pictureBox3, ServiceEventsBTN),
                    (pictureBox4, PaymentsBTN),
                    (pictureBox5, ReportsBTN)
                );
            });
        }

        private void guna2HtmlLabel9_Click(object sender, EventArgs e)
        {

        }



        private void DashboardBTN_Click(object sender, EventArgs e)
        {
            var frm = new AdminDashboardForm();
            frm.Show();
            this.Hide();
        }

        private void ManageUserBTN_Click(object sender, EventArgs e)
        {
            OpenUsersModule();
        }

        private void ManageClientBTN_Click(object sender, EventArgs e)
        {
            OpenClientsModule();
        }

        private void ServiceEventsBTN_Click(object sender, EventArgs e)
        {
            OpenServicesEventsModule();
        }

        private void PaymentsBTN_Click(object sender, EventArgs e)
        {
            OpenPaymentsModule();
        }

        private void ReportsBTN_Click(object sender, EventArgs e)
        {
            var frm = new ReportsForm();
            frm.Show();
            this.Hide();
        }



        private void EnsureAuditLogsShortcut()
        {
            if (_btnAuditLogs != null) return;

            _btnAuditLogs = new Guna2Button
            {
                Text = "Audit Logs",
                Size = new Size(132, 38),
                Location = new Point(Math.Max(680, guna2Panel8.Width - 154), 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderColor = Color.FromArgb(20, 10, 40),
                BorderRadius = 18,
                BorderThickness = 2,
                FillColor = Color.FromArgb(92, 72, 170),
                ForeColor = Color.White,
                Font = new Font("Comic Sans MS", 9.3F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            _btnAuditLogs.HoverState.FillColor = Color.FromArgb(112, 88, 195);
            _btnAuditLogs.HoverState.BorderColor = Color.FromArgb(20, 10, 40);
            _btnAuditLogs.Click += (_, __) => OpenAuditLogs();
            _kpiToolTip.SetToolTip(_btnAuditLogs, "View audit trail");

            guna2Panel8.Controls.Add(_btnAuditLogs);
            _btnAuditLogs.BringToFront();
        }

        private void SetupClickableKpis()
        {
            _kpiToolTip.AutomaticDelay = 180;
            _kpiToolTip.InitialDelay = 180;
            _kpiToolTip.ReshowDelay = 80;
            _kpiToolTip.AutoPopDelay = 2200;
            _kpiToolTip.ShowAlways = true;
            _kpiToolTip.IsBalloon = false;

            WireKpiCard(NumClientsPanel, OpenClientsModule, "Click to open");
            WireKpiCard(NumUsersPanel, OpenUsersModule, "Click to open");
            WireKpiCard(NumEventsPanel, OpenServicesEventsModule, "Click to open");
            WireKpiCard(TotalPaymentsPanel, OpenPaymentsModule, "Click to open");
        }

        private void WireKpiCard(Control card, Action onClick, string hoverHint)
        {
            BindClickRecursive(card, onClick);
            BindHoverRecursive(card, card);
            BindToolTipRecursive(card, hoverHint);
            card.Cursor = Cursors.Hand;
        }

        private void BindClickRecursive(Control control, Action onClick)
        {
            control.Cursor = Cursors.Hand;
            control.Click += (_, __) => onClick();
            foreach (Control child in control.Controls)
                BindClickRecursive(child, onClick);
        }

        private void BindHoverRecursive(Control control, Control card)
        {
            control.MouseEnter += (_, __) => ApplyKpiHoverState(card, true);
            control.MouseLeave += (_, __) =>
            {
                var stillInsideCard = card.ClientRectangle.Contains(card.PointToClient(Cursor.Position));
                ApplyKpiHoverState(card, stillInsideCard);
            };
            foreach (Control child in control.Controls)
                BindHoverRecursive(child, card);
        }

        private void BindToolTipRecursive(Control control, string hoverHint)
        {
            _kpiToolTip.SetToolTip(control, hoverHint);
            foreach (Control child in control.Controls)
                BindToolTipRecursive(child, hoverHint);
        }

        private void ApplyKpiHoverState(Control card, bool hovered)
        {
            if (card is Guna.UI2.WinForms.Guna2Panel panel)
            {
                panel.BorderColor = hovered ? Color.FromArgb(163, 198, 255) : Color.FromArgb(20, 10, 40);
                panel.BorderThickness = hovered ? 6 : 5;
            }
        }

        private void OpenClientsModule()
        {
            var frm = new ManageClientsForm();
            frm.Show();
            this.Hide();
        }

        private void OpenUsersModule()
        {
            if (!RoleGuard.RequireAdmin(this)) return;
            var frm = new ManageUsersForm();
            frm.Show();
            this.Hide();
        }

        private void OpenServicesEventsModule()
        {
            var frm = new ServiceEventsForm();
            frm.Show();
            this.Hide();
        }

        private void OpenPaymentsModule()
        {
            var frm = new PaymentsForm();
            frm.Show();
            this.Hide();
        }


        private void OpenAuditLogs()
        {
            if (!RoleGuard.RequireAdmin(this)) return;
            using var dlg = new AuditLogsDialog();
            dlg.ShowDialog(this);
        }

        private void RefreshDashboard()
        {
            try
            {
                // KPIs
                var clients = AppData.ClientsRepo.GetAll();
                var users = AppData.UsersRepo.GetAll();
                var eventsItems = AppData.ServiceEventsRepo.GetAll();
                var payments = AppData.PaymentsRepo.GetAll();

                // Total clients
                guna2HtmlLabel17.Text = clients.Count.ToString("N0");

                // Active users (based on Status == "Active")
                var activeUsers = users.Count(u => string.Equals(u.Status, "Active", StringComparison.OrdinalIgnoreCase));
                guna2HtmlLabel18.Text = activeUsers.ToString("N0");

                // Services / Events (Active)
                // - Services: count active services
                // - Events: count active upcoming events (EventDate >= today)
                var today = DateTime.Today;
                var activeServiceCount = eventsItems
                    .Where(x => string.Equals(x.Status, "Active", StringComparison.OrdinalIgnoreCase))
                    .Count(x => string.Equals(x.Category, "Service", StringComparison.OrdinalIgnoreCase));

                var activeUpcomingEventCount = eventsItems
                    .Where(x => string.Equals(x.Status, "Active", StringComparison.OrdinalIgnoreCase))
                    .Where(x => string.Equals(x.Category, "Event", StringComparison.OrdinalIgnoreCase))
                    .Count(x => x.EventDate.HasValue && x.EventDate.Value.Date >= today);

                guna2HtmlLabel19.Text = (activeServiceCount + activeUpcomingEventCount).ToString("N0");

                // Payments summary
                var verifiedCount = payments.Count(p => p.IsVerified);
                var unverifiedCount = payments.Count - verifiedCount;

                guna2HtmlLabel4.Text = verifiedCount.ToString("N0");
                guna2HtmlLabel5.Text = unverifiedCount.ToString("N0");

                var percentVerified = payments.Count == 0 ? 0 : (int)Math.Round((verifiedCount * 100.0) / payments.Count);
                guna2CircleProgressBar1.Value = Math.Max(guna2CircleProgressBar1.Minimum, Math.Min(100, percentVerified));
                guna2HtmlLabel20.Text = $"{percentVerified}%";

                // Daily Payments summary table
                RenderDailyPaymentsSummary(payments);

                // Charts
                RenderCharts();
            }
            catch
            {
                // Avoid crashing the dashboard if something goes wrong with rendering or data.
            }
        }

        private void EnsureCharts()
        {
            if (_chartsInitialized) return;

            // Monthly Sales Trend area (line) + last 7 days (bar) inside DailyPaymentsPanel
            _lineChart = new PictureBox
            {
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Normal,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(12, 55),
            };

            _barChart = new PictureBox
            {
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Normal,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right,
                Location = new Point(0, 55), // will be positioned in LayoutCharts()
            };

            DailyPaymentsPanel.Controls.Add(_lineChart);
            DailyPaymentsPanel.Controls.Add(_barChart);

            LayoutCharts();

            _chartsInitialized = true;
        }

        private void EnsureDailyPaymentsSummary()
        {
            // guna2Panel1 is the "Daily Payments" card (see Designer)
            if (_dailyPaymentsTable != null) return;

            _dailyPaymentsTable = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 3,
                BackColor = Color.Transparent,
                Location = new Point(12, 55),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Size = new Size(guna2Panel1.Width - 24, guna2Panel1.Height - 67),
            };
            _dailyPaymentsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110)); // row header
            _dailyPaymentsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));  // Today
            _dailyPaymentsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));  // This Month
            _dailyPaymentsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));  // All-Time
            _dailyPaymentsTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            _dailyPaymentsTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            _dailyPaymentsTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

            // Header row
            _dailyPaymentsTable.Controls.Add(MakeCell("", bold: true), 0, 0);
            _dailyPaymentsTable.Controls.Add(MakeCell("Today", bold: true, alignCenter: true), 1, 0);
            _dailyPaymentsTable.Controls.Add(MakeCell("This Month", bold: true, alignCenter: true), 2, 0);
            _dailyPaymentsTable.Controls.Add(MakeCell("All-Time", bold: true, alignCenter: true), 3, 0);

            // Row headers
            _dailyPaymentsTable.Controls.Add(MakeCell("Payments", bold: true), 0, 1);
            _dailyPaymentsTable.Controls.Add(MakeCell("Unverified", bold: true), 0, 2);

            _dpTodayPayments = MakeValueCell();
            _dpMonthPayments = MakeValueCell();
            _dpAllPayments = MakeValueCell();
            _dpTodayUnverified = MakeValueCell();
            _dpMonthUnverified = MakeValueCell();
            _dpAllUnverified = MakeValueCell();

            _dailyPaymentsTable.Controls.Add(_dpTodayPayments, 1, 1);
            _dailyPaymentsTable.Controls.Add(_dpMonthPayments, 2, 1);
            _dailyPaymentsTable.Controls.Add(_dpAllPayments, 3, 1);
            _dailyPaymentsTable.Controls.Add(_dpTodayUnverified, 1, 2);
            _dailyPaymentsTable.Controls.Add(_dpMonthUnverified, 2, 2);
            _dailyPaymentsTable.Controls.Add(_dpAllUnverified, 3, 2);

            guna2Panel1.Controls.Add(_dailyPaymentsTable);

            // keep layout responsive
            guna2Panel1.Resize += (_, __) =>
            {
                if (_dailyPaymentsTable == null) return;
                _dailyPaymentsTable.Size = new Size(guna2Panel1.Width - 24, guna2Panel1.Height - 67);
            };
        }

        private static Label MakeCell(string text, bool bold = false, bool alignCenter = false)
        {
            return new Label
            {
                Text = text,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = alignCenter ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                Font = new Font("Comic Sans MS", 9.5f, bold ? FontStyle.Bold : FontStyle.Regular),
                BackColor = Color.Transparent,
                Padding = new Padding(6, 0, 6, 0)
            };
        }

        private static Label MakeValueCell()
        {
            return new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("Comic Sans MS", 10f, FontStyle.Bold),
                BackColor = Color.Transparent
            };
        }

        private void RenderDailyPaymentsSummary(List<Payment> payments)
        {
            if (_dpTodayPayments == null) return;

            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);

            var todayPayments = payments.Where(p => p.PaidAt.Date == today).ToList();
            var monthPayments = payments.Where(p => p.PaidAt.Date >= monthStart && p.PaidAt.Date <= today).ToList();

            var allPayments = payments;

            SetSummaryCell(_dpTodayPayments, todayPayments);
            SetSummaryCell(_dpMonthPayments!, monthPayments);
            SetSummaryCell(_dpAllPayments!, allPayments);

            SetSummaryCell(_dpTodayUnverified!, todayPayments.Where(p => !p.IsVerified).ToList(), labelColor: Color.Crimson);
            SetSummaryCell(_dpMonthUnverified!, monthPayments.Where(p => !p.IsVerified).ToList(), labelColor: Color.Crimson);
            SetSummaryCell(_dpAllUnverified!, allPayments.Where(p => !p.IsVerified).ToList(), labelColor: Color.Crimson);
        }

        private static void SetSummaryCell(Label label, List<Payment> payments, Color? labelColor = null)
        {
            var count = payments.Count;
            var total = payments.Sum(p => p.Amount);

            label.Text = $"{count}\n₱{decimal.Round(total, 0):N0}";
            if (labelColor.HasValue)
                label.ForeColor = labelColor.Value;
        }

        private void LayoutCharts()
        {
            if (_lineChart == null || _barChart == null) return;

            // Give ~75% width to line chart and ~25% to bar chart
            var padding = 12;
            var top = 55;
            var availableW = DailyPaymentsPanel.Width - (padding * 2);
            var availableH = DailyPaymentsPanel.Height - top - padding;

            var barW = Math.Max(160, (int)(availableW * 0.25));
            var lineW = Math.Max(200, availableW - barW - padding);

            _lineChart.Location = new Point(padding, top);
            _lineChart.Size = new Size(lineW, availableH);

            _barChart.Location = new Point(padding + lineW + padding, top);
            _barChart.Size = new Size(barW, availableH);
        }

        private void RenderCharts()
        {
            if (!_chartsInitialized) return;
            if (_lineChart == null || _barChart == null) return;

            LayoutCharts();

            var payments = AppData.PaymentsRepo.GetAll();

            // Line chart: last 6 months totals (including current)
            var monthly = GetMonthlyTotals(payments, monthsBack: 6);

            _lineChart.Image?.Dispose();
            _lineChart.Image = DrawLineChart(
                width: Math.Max(1, _lineChart.Width),
                height: Math.Max(1, _lineChart.Height),
                points: monthly.Select(x => (x.Label, x.Value)).ToList(),
                valuePrefix: "₱"
            );

            // Bar chart: last 7 days totals
            var daily = GetDailyTotals(payments, daysBack: 7);

            _barChart.Image?.Dispose();
            _barChart.Image = DrawBarChart(
                width: Math.Max(1, _barChart.Width),
                height: Math.Max(1, _barChart.Height),
                bars: daily.Select(x => (x.Label, x.Value)).ToList(),
                valuePrefix: "₱"
            );
        }

        private static List<(string Label, decimal Value)> GetMonthlyTotals(List<Payment> payments, int monthsBack)
        {
            var end = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var start = end.AddMonths(-(monthsBack - 1));

            var months = new List<(string Label, decimal Value)>();
            for (int i = 0; i < monthsBack; i++)
            {
                var m = start.AddMonths(i);
                var label = m.ToString("MMM");
                var total = payments
                    .Where(p => p.PaidAt.Year == m.Year && p.PaidAt.Month == m.Month)
                    .Sum(p => p.Amount);
                months.Add((label, total));
            }
            return months;
        }

        private static List<(string Label, decimal Value)> GetDailyTotals(List<Payment> payments, int daysBack)
        {
            var start = DateTime.Today.AddDays(-(daysBack - 1));
            var days = new List<(string Label, decimal Value)>();

            for (int i = 0; i < daysBack; i++)
            {
                var d = start.AddDays(i).Date;
                var label = d.ToString("ddd");
                var total = payments
                    .Where(p => p.PaidAt.Date == d)
                    .Sum(p => p.Amount);
                days.Add((label, total));
            }
            return days;
        }

        private static Bitmap DrawLineChart(int width, int height, List<(string Label, decimal Value)> points, string valuePrefix)
        {
            var bmp = new Bitmap(width, height);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            var padL = 42;
            var padR = 10;
            var padT = 10;
            var padB = 28;

            var plotW = Math.Max(1, width - padL - padR);
            var plotH = Math.Max(1, height - padT - padB);

            // Background grid
            using var gridPen = new Pen(Color.FromArgb(45, Color.White), 1);
            for (int i = 0; i <= 4; i++)
            {
                var y = padT + (plotH * i / 4f);
                g.DrawLine(gridPen, padL, y, padL + plotW, y);
            }

            var max = points.Count == 0 ? 0m : points.Max(p => p.Value);
            if (max <= 0) max = 1m;

            // Axes labels
            using var lblFont = new Font("Segoe UI", 8F, FontStyle.Regular);
            using var lblBrush = new SolidBrush(Color.FromArgb(230, Color.White));

            // Y labels (0..max)
            for (int i = 0; i <= 4; i++)
            {
                var val = max * (4 - i) / 4m;
                var y = padT + (plotH * i / 4f);
                var s = $"{valuePrefix}{decimal.Round(val, 0):N0}";
                var size = g.MeasureString(s, lblFont);
                g.DrawString(s, lblFont, lblBrush, padL - size.Width - 6, y - (size.Height / 2));
            }

            if (points.Count < 2) return bmp;

            // Build points
            var pts = new PointF[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                var x = padL + (plotW * i / (float)(points.Count - 1));
                var y = padT + plotH - (float)((points[i].Value / max) * (decimal)plotH);
                pts[i] = new PointF(x, y);

                // X label
                var xl = points[i].Label;
                var sz = g.MeasureString(xl, lblFont);
                g.DrawString(xl, lblFont, lblBrush, x - (sz.Width / 2), padT + plotH + 6);
            }

            using var linePen = new Pen(Color.FromArgb(255, 120, 255, 200), 2.5f);
            g.DrawLines(linePen, pts);

            // Dots
            using var dotBrush = new SolidBrush(Color.FromArgb(255, 255, 255, 255));
            using var dotPen = new Pen(Color.FromArgb(255, 120, 255, 200), 2f);
            foreach (var p in pts)
            {
                g.FillEllipse(dotBrush, p.X - 3.5f, p.Y - 3.5f, 7, 7);
                g.DrawEllipse(dotPen, p.X - 3.5f, p.Y - 3.5f, 7, 7);
            }

            return bmp;
        }

        private static Bitmap DrawBarChart(int width, int height, List<(string Label, decimal Value)> bars, string valuePrefix)
        {
            var bmp = new Bitmap(width, height);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            var padL = 10;
            var padR = 10;
            var padT = 10;
            var padB = 28;

            var plotW = Math.Max(1, width - padL - padR);
            var plotH = Math.Max(1, height - padT - padB);

            using var lblFont = new Font("Segoe UI", 8F, FontStyle.Regular);
            using var lblBrush = new SolidBrush(Color.FromArgb(230, Color.White));

            var max = bars.Count == 0 ? 0m : bars.Max(b => b.Value);
            if (max <= 0) max = 1m;

            // Title
            var title = "Payments (Last 7 Days)";
            using var titleFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            g.DrawString(title, titleFont, lblBrush, padL, padT);
            var titleH = (int)g.MeasureString(title, titleFont).Height + 6;

            var innerT = padT + titleH;
            var innerH = Math.Max(1, height - innerT - padB);

            var n = Math.Max(1, bars.Count);
            var gap = 6;
            var barW = Math.Max(10, (plotW - (gap * (n - 1))) / n);

            using var barBrush = new SolidBrush(Color.FromArgb(220, 255, 255, 255));
            using var barPen = new Pen(Color.FromArgb(255, 120, 255, 200), 1.5f);

            for (int i = 0; i < bars.Count; i++)
            {
                var val = bars[i].Value;
                var h = (float)((val / max) * innerH);
                var x = padL + i * (barW + gap);
                var y = innerT + (innerH - h);

                var rect = new RectangleF(x, y, barW, h);
                g.FillRectangle(barBrush, rect);
                g.DrawRectangle(barPen, rect.X, rect.Y, rect.Width, rect.Height);

                // label
                var lab = bars[i].Label;
                var sz = g.MeasureString(lab, lblFont);
                g.DrawString(lab, lblFont, lblBrush, x + (barW / 2) - (sz.Width / 2), innerT + innerH + 6);
            }

            // Max label in corner
            var maxLabel = $"{valuePrefix}{decimal.Round(max, 0):N0}";
            var maxSz = g.MeasureString(maxLabel, lblFont);
            g.DrawString(maxLabel, lblFont, lblBrush, width - padR - maxSz.Width, innerT - maxSz.Height);

            return bmp;
        }

        private void LogoutBTN_Click(object sender, EventArgs e)
        {
            AppSession.SignOut();
            var frm = new LoginForm();
            frm.Show();
            this.Hide();
        }
    }
}