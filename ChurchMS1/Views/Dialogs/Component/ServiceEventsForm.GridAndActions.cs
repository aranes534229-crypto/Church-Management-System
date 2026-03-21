using ChurchMS1.Models;
using ChurchMS1.Views.Dialogs;
using ChurchMS1.Repositories;
using ChurchMS1.Security;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ChurchMS1.Views
{
    public partial class ServiceEventsForm
    {
        // =========================
        // GRID BUILD + LAYOUT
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
                Left = 35,
                Top = 290,
                // Reserve space for the custom scrollbar (same as ManageClients)
                Width = DailyPaymentsPanel.Width - 70 - 18,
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

                ShowCellToolTips = true,

                // ✅ Hide default scrollbars (we use custom)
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
            _grid.RowTemplate.Height = 34;

            // Columns
            _grid.Columns.Clear();

            if (AppSession.IsStaff)
            {
                BuildBookingColumns();
            }
            else
            {
                BuildCatalogColumns();
            }

            // Actions: View + Edit + Toggle
            // NOTE:
            //  - Admin uses: View (eye), Edit (pencil), Toggle (active/inactive)
            //  - Staff uses: View (eye), Edit (pencil), Toggle (trash/delete)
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

            var toggleBtn = new DataGridViewButtonColumn
            {
                Name = "Toggle",
                HeaderText = "",
                Text = "",
                UseColumnTextForButtonValue = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 96
            };

            _grid.Columns.Add(viewBtn);
            _grid.Columns.Add(editBtn);
            _grid.Columns.Add(toggleBtn);

            _grid.CellPainting += Grid_CellPainting;
            _grid.CellContentClick += Grid_CellContentClick;

            // ✅ sync thumb when grid scrolls (mouse wheel)
            _grid.Scroll += (s, e) => UpdateThemedScrollbar();
            _grid.MouseWheel += Grid_MouseWheel;

            DailyPaymentsPanel.Controls.Add(_grid);
            _grid.BringToFront();

            AlignGrid();
        }

        private void BuildCatalogColumns()
        {
            if (_grid == null) return;
            _grid.Columns.Add("Id", "ID");
            _grid.Columns.Add("Name", "Name");
            _grid.Columns.Add("Category", "Category");
            _grid.Columns.Add("Price", "Price");
            _grid.Columns.Add("Date", "Date");
            _grid.Columns.Add("Status", "Status");

            _grid.Columns["Id"].FillWeight = 30;
            _grid.Columns["Name"].FillWeight = 120;
            _grid.Columns["Category"].FillWeight = 70;
            _grid.Columns["Price"].FillWeight = 70;
            _grid.Columns["Date"].FillWeight = 70;
            _grid.Columns["Status"].FillWeight = 60;

            foreach (DataGridViewColumn col in _grid.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        
            // Prevent user header-click sorting from overriding our Id DESC ordering
            foreach (DataGridViewColumn col in _grid.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
}

        private void BuildBookingColumns()
        {
            if (_grid == null) return;
            _grid.Columns.Add("Id", "ID");
            _grid.Columns.Add("Client", "Client");
            _grid.Columns.Add("ServiceEvent", "Service/Event");
            _grid.Columns.Add("AssignedTo", "Assigned To");
            _grid.Columns.Add("ScheduledDate", "Scheduled Date");
            _grid.Columns.Add("Notes", "Notes");
            _grid.Columns.Add("CreatedAt", "Created At");

            _grid.Columns["Id"].FillWeight = 25;
            _grid.Columns["Client"].FillWeight = 80;
            _grid.Columns["ServiceEvent"].FillWeight = 90;
            _grid.Columns["AssignedTo"].FillWeight = 70;
            _grid.Columns["ScheduledDate"].FillWeight = 70;
            _grid.Columns["Notes"].FillWeight = 120;
            _grid.Columns["CreatedAt"].FillWeight = 60;

            foreach (DataGridViewColumn col in _grid.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void AlignGrid()
        {
            if (_grid == null) return;
            _grid.Left = 35;
            _grid.Top = 290;
            _grid.Width = DailyPaymentsPanel.Width - 70 - 18;
            _grid.Height = Math.Max(150, DailyPaymentsPanel.Height - 410);
        }

        // =========================
        // LOAD PAGE DATA INTO GRID
        // =========================
        private void LoadPagedGrid()
        {
            if (_grid == null) return;

            if (AppSession.IsStaff)
            {
                LoadPagedGrid_Bookings();
                return;
            }

            _totalItems = _filtered?.Count ?? 0;

            int totalPages = GetTotalPages();
            if (totalPages < 1) totalPages = 1;
            if (_currentPage > totalPages) _currentPage = totalPages;
            if (_currentPage < 1) _currentPage = 1;

            var pageData = (_filtered ?? new List<ServiceEventItem>())
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            _grid.Rows.Clear();

            foreach (var item in pageData)
            {
                var today = DateTime.Today;

                string dateText = BuildDateText(item);

                // Promotion/Discount: show effective price when promotion is active
                var effectivePrice = item.GetEffectivePrice(today);
                string priceText = effectivePrice.ToString("0.00", CultureInfo.InvariantCulture);

                bool promoActive = item.IsPromotionActive(today) && effectivePrice != item.BasePrice;

                int rowIndex = _grid.Rows.Add(
                    item.Id,
                    item.Name,
                    item.Category,
                    priceText,
                    dateText,
                    item.Status
                );

                // Helpful tooltip on price
                if (item.PromotionEnabled)
                {
                    var start = item.PromoStartDate?.ToString("MM/dd/yyyy") ?? "(no start)";
                    var end = item.PromoEndDate?.ToString("MM/dd/yyyy") ?? "(no end)";
                    var baseText = item.BasePrice.ToString("0.00", CultureInfo.InvariantCulture);

                    var within = item.IsWithinPromoWindow(today);
                    var state = promoActive
                        ? "Promo Active"
                        : (within ? "Promo Ready" : (today.Date < (item.PromoStartDate?.Date ?? today.Date) ? "Promo Scheduled" : "Promo Expired"));

                    _grid.Rows[rowIndex].Cells["Price"].ToolTipText =
                        $"{state}\nBase: {baseText}\nDiscount: {item.DiscountType} {item.DiscountValue}\nWindow: {start} - {end}";
                }
            }

            int startIndex = _totalItems == 0 ? 0 : ((_currentPage - 1) * _pageSize) + 1;
            int endIndex = Math.Min(_currentPage * _pageSize, _totalItems);

            if (_lblShowing != null)
                _lblShowing.Text = $"Showing {startIndex} - {endIndex} of {_totalItems}";

            RenderPagerButtons();
            UpdateThemedScrollbar();
        }

        private void LoadPagedGrid_Bookings()
        {
            if (_grid == null) return;

            _totalItems = _filteredBookings?.Count ?? 0;

            int totalPages = GetTotalPages();
            if (totalPages < 1) totalPages = 1;
            if (_currentPage > totalPages) _currentPage = totalPages;
            if (_currentPage < 1) _currentPage = 1;

            var pageData = (_filteredBookings ?? new List<Booking>())
                // Keep newest entries on top (matches Client List behavior)
                // Primary: Id DESC (most recent insert has highest Id)
                // Secondary: CreatedAt DESC (stable ordering if data is imported/reset)
                .OrderByDescending(b => b.Id)
                .ThenByDescending(b => b.CreatedAt)
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            _grid.Rows.Clear();

            foreach (var b in pageData)
            {
                var client = AppData.ClientsRepo.GetById(b.ClientId);
                var svc = AppData.ServiceEventsRepo.GetById(b.ServiceEventId);

                _grid.Rows.Add(
                    b.Id,
                    client?.FullName ?? "(unknown)",
                    svc == null ? "(unknown)" : $"{svc.Name} ({svc.Category})",
                    ResolveAssigneeName(b),
                    b.ScheduledDate.ToString("MM/dd/yyyy hh:mm tt"),
                    b.Notes ?? string.Empty,
                    b.CreatedAt.ToString("MM/dd/yyyy hh:mm tt")
                );
            }

            int startIndex = _totalItems == 0 ? 0 : ((_currentPage - 1) * _pageSize) + 1;
            int endIndex = Math.Min(_currentPage * _pageSize, _totalItems);
            if (_lblShowing != null)
                _lblShowing.Text = $"Showing {startIndex} - {endIndex} of {_totalItems}";

            RenderPagerButtons();
            UpdateThemedScrollbar();
        }

        private object ResolveAssigneeName(Booking b)
{
    // Show who is responsible for the booking.
    // If not explicitly assigned, treat as assigned to creator.
    var userId = b.AssignedToUserId ?? b.CreatedByUserId;

    var u = AppData.UsersRepo.GetById(userId);
    if (u == null) return "—";

    return string.IsNullOrWhiteSpace(u.FullName) ? u.Username : u.FullName;
}

        private static string BuildDateText(ServiceEventItem item)
        {
            // Event: show actual EventDate
            if (item.Category.Equals("Event", StringComparison.OrdinalIgnoreCase) && item.EventDate.HasValue)
                return item.EventDate.Value.ToString("MM/dd/yyyy");

            // Service (or Event without EventDate): show promo window only when promo enabled
            if (item.PromotionEnabled)
            {
                var start = item.PromoStartDate?.ToString("MM/dd/yyyy");
                var end = item.PromoEndDate?.ToString("MM/dd/yyyy");

                if (!string.IsNullOrWhiteSpace(start) && !string.IsNullOrWhiteSpace(end))
                    return $"{start} - {end}";
                if (!string.IsNullOrWhiteSpace(start))
                    return start!;
                if (!string.IsNullOrWhiteSpace(end))
                    return end!;
            }

            return "N/A";
        }

        // =========================
        // ADD / EDIT / TOGGLE / VIEW
        // =========================
        private void AddServiceEventBtn_Click(object? sender, EventArgs e)
        {
            if (AppSession.IsStaff)
            {
                using var dlg = new ScheduleBookingDialog(ScheduleBookingDialog.DialogMode.Add);
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ResultBooking != null)
                {
                    AppData.BookingsRepo.Add(dlg.ResultBooking);
                    _filteredBookings = AppData.BookingsRepo.GetForStaff(AppSession.CurrentUser?.Id ?? 0);
                    _currentPage = 1;
                    LoadPagedGrid();
                }
                return;
            }

            using var addDlg = new AddEditServiceEventDialog(AddEditServiceEventDialog.DialogMode.Add);
            if (addDlg.ShowDialog(this) == DialogResult.OK && addDlg.ResultItem != null)
            {
                _serviceEventController.Add(addDlg.ResultItem);
                _filtered = _serviceEventController.Search(Search.Text);
                _currentPage = 1;
                LoadPagedGrid();
            }
        }

        private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_grid == null) return;
            if (e.RowIndex < 0) return;

            var colName = _grid.Columns[e.ColumnIndex].Name;

            if (!int.TryParse(_grid.Rows[e.RowIndex].Cells["Id"].Value?.ToString(), out int id))
                return;

            // STAFF mode: view/edit/delete bookings
            if (AppSession.IsStaff)
            {
                var existing = AppData.BookingsRepo.GetById(id);
                if (existing == null) return;

                if (colName == "View")
                {
                    using var dlg = new ViewBookingDialog(existing);
                    dlg.ShowDialog(this);
                    return;
                }

                if (colName == "Edit")
                {
                    using var dlg = new ScheduleBookingDialog(ScheduleBookingDialog.DialogMode.Edit, existing: existing);
                    if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ResultBooking != null)
                    {
                        AppData.BookingsRepo.Update(dlg.ResultBooking);
                        _filteredBookings = AppData.BookingsRepo.GetForStaff(AppSession.CurrentUser?.Id ?? 0);
                        LoadPagedGrid();
                    }
                    return;
                }

                if (colName == "Toggle")
                {
                    // Safety: Staff can delete only their own entries
                    if (existing.CreatedByUserId != (AppSession.CurrentUser?.Id ?? 0))
                    {
                        MessageBox.Show("You can only delete your own schedules.", "Restricted",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (MessageBox.Show("Delete this scheduled record?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        AppData.BookingsRepo.Delete(id);
                        _filteredBookings = AppData.BookingsRepo.GetForStaff(AppSession.CurrentUser?.Id ?? 0);
                        LoadPagedGrid();
                    }
                    return;
                }

                return;
            }

            // ADMIN mode: catalog view/edit/toggle
            if (colName == "View")
            {
                var item = _serviceEventController.GetById(id);
                if (item == null) return;

                using var dlg = new ViewServiceEventDialog(item);
                dlg.ShowDialog(this);
                return;
            }

            if (colName == "Edit")
            {
                var existing = _serviceEventController.GetById(id);
                if (existing == null) return;

                using var dlg = new AddEditServiceEventDialog(AddEditServiceEventDialog.DialogMode.Edit, existing);
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ResultItem != null)
                {
                    _serviceEventController.Update(dlg.ResultItem);
                    _filtered = _serviceEventController.Search(Search.Text);
                    LoadPagedGrid();
                }
            }
            else if (colName == "Toggle")
            {
                _serviceEventController.ToggleStatus(id);
                _filtered = _serviceEventController.Search(Search.Text);
                LoadPagedGrid();
            }
        }

        // =========================
        // ACTION CELL PAINTING (View icon + Edit icon + Toggle switch)
        // =========================
        private void Grid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (_grid == null) return;
            if (e.RowIndex < 0) return;

            var colName = _grid.Columns[e.ColumnIndex].Name;
            if (colName != "View" && colName != "Edit" && colName != "Toggle")
                return;

            e.Handled = true;
            e.PaintBackground(e.CellBounds, true);

            if (colName == "View")
            {
                // Eye (view)
                string glyph = "\uE890";
                var drawRect = Rectangle.Inflate(e.CellBounds, -9, -9);
                TextRenderer.DrawText(
                    e.Graphics,
                    glyph,
                    _iconFont,
                    drawRect,
                    Color.FromArgb(180, 150, 255),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
                return;
            }

            if (colName == "Edit")
            {
                // Pencil (edit)
                string glyph = "\uE70F";
                var drawRect = Rectangle.Inflate(e.CellBounds, -9, -9);
                TextRenderer.DrawText(
                    e.Graphics,
                    glyph,
                    _iconFont,
                    drawRect,
                    Color.FromArgb(180, 150, 255),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
                return;
            }

            // Toggle cell
            if (AppSession.IsStaff)
            {
                // Staff: trash (delete)
                string glyph = "\uE74D";
                var drawRect = Rectangle.Inflate(e.CellBounds, -9, -9);
                TextRenderer.DrawText(
                    e.Graphics,
                    glyph,
                    _iconFont,
                    drawRect,
                    Color.FromArgb(180, 150, 255),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
                return;
            }

            string status = _grid.Rows[e.RowIndex].Cells["Status"].Value?.ToString() ?? "Inactive";
            bool isActive = status.Equals("Active", StringComparison.OrdinalIgnoreCase);

            int radius = 10;
            int circleX = e.CellBounds.Left + 12;
            int circleY = e.CellBounds.Top + (e.CellBounds.Height - radius) / 2;

            using (var brush = new SolidBrush(isActive ? Color.FromArgb(0, 200, 120) : Color.FromArgb(230, 70, 70)))
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(brush, circleX, circleY, radius, radius);
            }

            var textRect = new Rectangle(e.CellBounds.Left + 26, e.CellBounds.Top, e.CellBounds.Width - 28, e.CellBounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                "Toggle",
                _grid.DefaultCellStyle.Font,
                textRect,
                Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left
            );
        }
    }
}
