using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChurchMS1.Views
{
    public partial class ServiceEventsForm
    {
        // =========================
        // THEMED SCROLLBAR (match ManageClientsForm)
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
            int thumbTravel = trackHeight - _scrollThumb.Height - 4;
            int thumbTop = 2 + (int)Math.Round(ratio * thumbTravel);

            _scrollThumb.Top = Math.Max(2, Math.Min(trackHeight - _scrollThumb.Height - 2, thumbTop));
        }

        private void MoveThumbTo(int newTop)
        {
            if (_scrollTrack == null || _scrollThumb == null) return;

            int minTop = 2;
            int maxTop = _scrollTrack.Height - _scrollThumb.Height - 2;
            newTop = Math.Max(minTop, Math.Min(maxTop, newTop));

            _scrollThumb.Top = newTop;
            ScrollGridToThumb();
        }

        private void ScrollGridToThumb()
        {
            if (_grid == null || _scrollTrack == null || _scrollThumb == null) return;

            int totalRows = _grid.RowCount;
            int visibleRows = _grid.DisplayedRowCount(false);
            if (totalRows <= 0 || totalRows <= visibleRows) return;

            int maxFirst = Math.Max(1, totalRows - visibleRows);
            int thumbTravel = _scrollTrack.Height - _scrollThumb.Height - 4;
            if (thumbTravel <= 0) return;

            double ratio = (_scrollThumb.Top - 2) / (double)thumbTravel;
            int firstIndex = (int)Math.Round(ratio * maxFirst);
            firstIndex = Math.Max(0, Math.Min(maxFirst, firstIndex));
            _grid.FirstDisplayedScrollingRowIndex = firstIndex;
        }
    }
}
