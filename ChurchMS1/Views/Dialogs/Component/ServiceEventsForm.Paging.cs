using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChurchMS1.Views
{
    public partial class ServiceEventsForm
    {
        // =========================
        // RESIZE (grid + pager + scrollbar)
        // =========================
        private void DailyPaymentsPanel_Resize(object? sender, EventArgs e)
        {
            if (_grid == null) return;

            AlignGrid();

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
        // PAGER UI (match ManageClientsForm)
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
                    BackColor = (page == _currentPage)
                        ? Color.FromArgb(0, 120, 215)
                        : Color.FromArgb(35, 20, 65),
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
    }
}
