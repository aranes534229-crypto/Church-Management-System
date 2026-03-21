using System;
using System.Drawing;
using System.Windows.Forms;
using ChurchMS1.Models;
using ChurchMS1.Repositories;

namespace ChurchMS1.Views.Dialogs
{
    public partial class ViewClientDialog : Form
    {
        private Client? _client;


        private readonly Label lblFeedbackHeader = new Label();
        private readonly Label lblFeedbackRating = new Label();
        private readonly Label lblFeedbackChannel = new Label();
        private readonly Label lblFeedbackDate = new Label();
        private readonly Label lblFeedbackComment = new Label();

        // ✅ parameterless constructor for designer
        public ViewClientDialog()
        {
            InitializeComponent();
            btnClose.Click += BtnClose_Click;
            BuildFeedbackSection();
        }

        public ViewClientDialog(Client client) : this()
        {
            SetClient(client);
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private static string Display(string? value)
            => string.IsNullOrWhiteSpace(value) ? "-" : value.Trim();


        private void BuildFeedbackSection()
        {
            ClientSize = new Size(520, 565);

            lblReadOnlyNote.Top = 330;
            btnClose.Top = 500;

            lblFeedbackHeader.AutoSize = true;
            lblFeedbackHeader.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
            lblFeedbackHeader.ForeColor = Color.White;
            lblFeedbackHeader.Location = new Point(20, 375);
            lblFeedbackHeader.Text = "Latest Client Feedback";

            void StyleValue(Label l, int y, int h = 22)
            {
                l.Font = new Font("Comic Sans MS", 9.5F, FontStyle.Regular);
                l.ForeColor = Color.White;
                l.Location = new Point(36, y);
                l.Size = new Size(464, h);
                l.Text = "-";
            }

            StyleValue(lblFeedbackRating, 404);
            StyleValue(lblFeedbackChannel, 428);
            StyleValue(lblFeedbackDate, 452);
            StyleValue(lblFeedbackComment, 476, 44);

            Controls.Add(lblFeedbackHeader);
            Controls.Add(lblFeedbackRating);
            Controls.Add(lblFeedbackChannel);
            Controls.Add(lblFeedbackDate);
            Controls.Add(lblFeedbackComment);

            lblFeedbackHeader.BringToFront();
            lblFeedbackRating.BringToFront();
            lblFeedbackChannel.BringToFront();
            lblFeedbackDate.BringToFront();
            lblFeedbackComment.BringToFront();
            btnClose.BringToFront();
        }

        public void SetClient(Client client)
        {
            _client = client;

            lblIdValue.Text = client.Id.ToString();
            lblFullNameValue.Text = Display(client.FullName);
            lblServiceTypeValue.Text = Display(client.ServiceType);
            lblContactNoValue.Text = Display(client.ContactNo);
            lblEmailValue.Text = Display(client.Email);
            lblAddressValue.Text = Display(client.Address);
            lblNotesValue.Text = Display(client.Notes);

            var latestFeedback = AppData.ClientFeedbackRepo.GetLatestForClient(client.Id);
            if (latestFeedback == null)
            {
                lblFeedbackRating.Text = "Rating: -";
                lblFeedbackChannel.Text = "Channel: -";
                lblFeedbackDate.Text = "Recorded: -";
                lblFeedbackComment.Text = "Comment: No feedback recorded yet.";
                return;
            }

            string followUpText = string.Empty;
            if (latestFeedback.FollowUpNeeded)
                followUpText = latestFeedback.IsFollowUpResolved ? "  •  Follow-up resolved" : "  •  Follow-up pending";

            lblFeedbackRating.Text = $"Rating: {latestFeedback.Rating}/5" + followUpText;
            lblFeedbackChannel.Text = $"Channel: {Display(latestFeedback.FeedbackChannel)}";
            lblFeedbackDate.Text = $"Recorded: {latestFeedback.CreatedAt:MMM dd, yyyy hh:mm tt}";
            lblFeedbackComment.Text = $"Comment: {Display(latestFeedback.Comment)}";
        }
    }
}