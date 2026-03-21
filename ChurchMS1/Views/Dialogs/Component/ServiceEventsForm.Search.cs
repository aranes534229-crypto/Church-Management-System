using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ChurchMS1.Repositories;

namespace ChurchMS1.Views
{
    public partial class ServiceEventsForm
    {
        // =========================
        // SEARCH + ICON INSIDE TEXTBOX
        // =========================
        private void AddSearchIconInsideTextbox()
        {
            if (Search.Height < 36) Search.Height = 36;

            Search.TextOffset = new Point(28, 0);
            Search.PlaceholderText = Security.AppSession.IsStaff
                ? "Search by client, service/event, notes, date"
                : "Search by id, name, category, status";
            Search.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            if (_searchIconLabel == null)
            {
                _searchIconLabel = new Label
                {
                    AutoSize = false,
                    Text = "\uE721", // search icon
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
        }

        private void PositionSearchIcon()
        {
            if (_searchIconLabel == null) return;
            _searchIconLabel.Left = 6;
            _searchIconLabel.Top = (Search.Height - _searchIconLabel.Height) / 2;
        }

        private void Search_TextChanged(object? sender, System.EventArgs e) => ApplySearch();

        private void ApplySearch()
        {
            var keyword = Search.Text ?? string.Empty;

            if (Security.AppSession.IsStaff)
            {
                var all = AppData.BookingsRepo.GetForStaff(Security.AppSession.CurrentUser?.Id ?? 0);
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    _filteredBookings = all;
                }
                else
                {
                    var k = keyword.Trim().ToLowerInvariant();
                    _filteredBookings = all.Where(b =>
                    {
                        var client = AppData.ClientsRepo.GetById(b.ClientId);
                        var svc = AppData.ServiceEventsRepo.GetById(b.ServiceEventId);
                        var clientName = (client?.FullName ?? string.Empty).ToLowerInvariant();
                        var svcName = (svc?.Name ?? string.Empty).ToLowerInvariant();
                        var notes = (b.Notes ?? string.Empty).ToLowerInvariant();
                        var date = b.ScheduledDate.ToString("yyyy-MM-dd HH:mm").ToLowerInvariant();

                        return clientName.Contains(k)
                            || svcName.Contains(k)
                            || notes.Contains(k)
                            || date.Contains(k)
                            || b.Id.ToString().Contains(k);
                    }).ToList();
                }
            }
            else
            {
                _filtered = _serviceEventController.Search(keyword);
            }

            _currentPage = 1;
            LoadPagedGrid();
        }
    }
}
