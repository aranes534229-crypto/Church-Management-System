using ChurchMS1.Models;
using ChurchMS1.Repositories;
using ChurchMS1.Security;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChurchMS1.Views.Dialogs
{
    public sealed class CaptureFeedbackDialog : Form
    {
        private readonly Booking _booking;
        private readonly Client? _client;
        private readonly ServiceEventItem? _serviceEvent;

        private readonly Label _lblClient = new Label();
        private readonly Label _lblService = new Label();
        private readonly NumericUpDown _numRating = new NumericUpDown();
        private readonly ComboBox _cmbChannel = new ComboBox();
        private readonly TextBox _txtComment = new TextBox();
        private readonly CheckBox _chkFollowUp = new CheckBox();
        private readonly Button _btnSave = new Button();
        private readonly Button _btnCancel = new Button();

        public bool FeedbackSaved { get; private set; }

        public CaptureFeedbackDialog(Booking booking)
        {
            _booking = booking;
            _client = AppData.ClientsRepo.GetById(booking.ClientId);
            _serviceEvent = AppData.ServiceEventsRepo.GetById(booking.ServiceEventId);

            Text = "Record Client Feedback";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(20, 10, 40);
            ForeColor = Color.White;
            ClientSize = new Size(560, 430);

            BuildUi();
        }

        private void BuildUi()
        {
            var lblTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Comic Sans MS", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(24, 18),
                Text = "Client Feedback"
            };

            var lblHelp = new Label
            {
                AutoSize = false,
                Font = new Font("Comic Sans MS", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(220, 220, 230),
                Location = new Point(24, 52),
                Size = new Size(505, 40),
                Text = "Record feedback gathered by staff after completing the booking. No separate customer login is required."
            };

            Label MakeLabel(string text, int y)
            {
                return new Label
                {
                    AutoSize = false,
                    Font = new Font("Comic Sans MS", 10F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(24, y),
                    Size = new Size(150, 26),
                    Text = text
                };
            }

            void StyleValueLabel(Label l, int y, string text)
            {
                l.AutoSize = false;
                l.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular);
                l.ForeColor = Color.White;
                l.Location = new Point(190, y);
                l.Size = new Size(330, 26);
                l.Text = text;
            }

            StyleValueLabel(_lblClient, 100, _client?.FullName ?? $"Client #{_booking.ClientId}");
            StyleValueLabel(_lblService, 136, _serviceEvent == null ? $"Service/Event #{_booking.ServiceEventId}" : $"{_serviceEvent.Name} ({_serviceEvent.Category})");

            _numRating.Location = new Point(190, 170);
            _numRating.Size = new Size(120, 30);
            _numRating.Minimum = 1;
            _numRating.Maximum = 5;
            _numRating.Value = 5;
            _numRating.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular);

            _cmbChannel.Location = new Point(190, 208);
            _cmbChannel.Size = new Size(220, 30);
            _cmbChannel.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbChannel.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular);
            _cmbChannel.Items.AddRange(new object[] { "In Person", "Phone Call", "SMS", "Email", "Social Media" });
            _cmbChannel.SelectedIndex = 0;

            _txtComment.Location = new Point(190, 248);
            _txtComment.Size = new Size(330, 90);
            _txtComment.Multiline = true;
            _txtComment.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular);

            _chkFollowUp.Location = new Point(190, 348);
            _chkFollowUp.AutoSize = true;
            _chkFollowUp.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular);
            _chkFollowUp.ForeColor = Color.White;
            _chkFollowUp.Text = "Needs staff follow-up";

            void StyleButton(Button b, string text, int x, Color back)
            {
                b.Text = text;
                b.Location = new Point(x, 380);
                b.Size = new Size(120, 34);
                b.BackColor = back;
                b.ForeColor = Color.White;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
                b.Cursor = Cursors.Hand;
            }

            StyleButton(_btnCancel, "Cancel", 274, Color.FromArgb(60, 45, 90));
            StyleButton(_btnSave, "Save", 400, Color.FromArgb(120, 90, 255));

            _btnCancel.Click += (_, __) => { DialogResult = DialogResult.Cancel; Close(); };
            _btnSave.Click += (_, __) => SaveFeedback();

            Controls.AddRange(new Control[]
            {
                lblTitle, lblHelp,
                MakeLabel("Client", 100), _lblClient,
                MakeLabel("Service / Event", 136), _lblService,
                MakeLabel("Rating (1-5)", 174), _numRating,
                MakeLabel("Channel", 212), _cmbChannel,
                MakeLabel("Comment", 252), _txtComment,
                _chkFollowUp,
                _btnCancel, _btnSave
            });
        }

        private void SaveFeedback()
        {
            if (!AppSession.IsSignedIn || AppSession.CurrentUser == null)
            {
                MessageBox.Show("Please login again.", "Session", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string comment = (_txtComment.Text ?? string.Empty).Trim();
            if (comment.Length == 0)
            {
                var ask = MessageBox.Show(
                    "No comment was entered. Save rating-only feedback?",
                    "Client Feedback",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (ask != DialogResult.Yes) return;
            }

            var feedback = new ClientFeedback
            {
                ClientId = _booking.ClientId,
                BookingId = _booking.Id,
                Rating = Convert.ToInt32(_numRating.Value),
                Comment = comment,
                FeedbackChannel = _cmbChannel.SelectedItem?.ToString() ?? "In Person",
                FollowUpNeeded = _chkFollowUp.Checked,
                RecordedByUserId = AppSession.CurrentUser.Id,
                CreatedAt = DateTime.Now
            };

            AppData.ClientFeedbackRepo.Add(feedback);
            FeedbackSaved = true;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
