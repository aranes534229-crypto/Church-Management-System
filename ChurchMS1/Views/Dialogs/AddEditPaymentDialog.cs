using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ChurchMS1.Models;
using ChurchMS1.Repositories;
using ChurchMS1.Security;
using Guna.UI2.WinForms;

namespace ChurchMS1.Views.Dialogs
{
    // Styled to match Add/Edit Staff dialog theme
    public class AddEditPaymentDialog : Form
    {
        private sealed class BookingItem
        {
            public int Id { get; set; }
            public string Text { get; set; } = string.Empty;
        }

        private readonly Payment? _existing;

        private readonly Label lblTitle = new Label();
        private readonly Label lblClient = new Label();
        private readonly Label lblService = new Label();
        private readonly Label lblBooking = new Label();
        private readonly Label lblAmount = new Label();
        private readonly Label lblPaidAt = new Label();
        private readonly Label lblNote = new Label();

        private readonly Guna2ComboBox cmbClient = new Guna2ComboBox();
        private readonly Guna2ComboBox cmbServiceEvent = new Guna2ComboBox();
        private readonly Guna2ComboBox cmbBooking = new Guna2ComboBox();
        private readonly Guna2NumericUpDown numAmount = new Guna2NumericUpDown();
        private readonly Guna2DateTimePicker dtPaidAt = new Guna2DateTimePicker();
        private readonly Guna2TextBox txtNote = new Guna2TextBox();

        private readonly Guna2Button btnCancel = new Guna2Button();
        private readonly Guna2Button btnSave = new Guna2Button();

        public Payment? Result { get; private set; }

        public AddEditPaymentDialog(Payment? existing = null)
        {
            _existing = existing;

            Text = existing == null ? "Record Payment" : "Edit Payment";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(20, 10, 40);
            ForeColor = Color.White;
            ClientSize = new Size(560, 460);

            BuildUi();
            LoadData();
            BindExisting();
        }

        private void BuildUi()
        {
            // Title
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Comic Sans MS", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 18);
            lblTitle.Text = _existing == null ? "Record Payment" : "Edit Payment";

            // helper for labels
            void StyleLabel(Label l, string text, int x, int y)
            {
                l.AutoSize = false;
                l.Text = text;
                l.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
                l.ForeColor = Color.White;
                l.Location = new Point(x, y);
                l.Size = new Size(150, 28);
            }

            StyleLabel(lblClient, "Client", 24, 72);
            StyleLabel(lblService, "Service / Event", 24, 126);
            StyleLabel(lblBooking, "Linked Schedule", 24, 180);
            StyleLabel(lblAmount, "Amount", 24, 234);
            StyleLabel(lblPaidAt, "Payment Date", 24, 288);
            StyleLabel(lblNote, "Notes (optional)", 24, 342);

            // helper for inputs
            void StyleCombo(Guna2ComboBox c, int x, int y)
            {
                c.Location = new Point(x, y);
                c.Size = new Size(360, 36);
                c.BorderRadius = 10;
                c.FillColor = Color.FromArgb(35, 20, 65);
                c.ForeColor = Color.White;
                c.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular);
                c.DrawMode = DrawMode.OwnerDrawFixed;
                c.DropDownStyle = ComboBoxStyle.DropDownList;
                c.ItemHeight = 30;
            }

            StyleCombo(cmbClient, 190, 68);
            StyleCombo(cmbServiceEvent, 190, 122);
            StyleCombo(cmbBooking, 190, 176);

            numAmount.Location = new Point(190, 230);
            numAmount.Size = new Size(360, 36);
            numAmount.BorderRadius = 10;
            numAmount.FillColor = Color.FromArgb(35, 20, 65);
            numAmount.ForeColor = Color.White;
            numAmount.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular);
            numAmount.DecimalPlaces = 2;
            numAmount.Maximum = 100000000;
            numAmount.Minimum = 0;

            dtPaidAt.Location = new Point(190, 284);
            dtPaidAt.Size = new Size(360, 36);
            dtPaidAt.BorderRadius = 10;
            dtPaidAt.FillColor = Color.FromArgb(35, 20, 65);
            dtPaidAt.ForeColor = Color.White;
            dtPaidAt.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular);
            dtPaidAt.Format = DateTimePickerFormat.Custom;
            dtPaidAt.CustomFormat = "MM/dd/yyyy hh:mm tt";

            txtNote.Location = new Point(190, 338);
            txtNote.Size = new Size(360, 70);
            txtNote.BorderRadius = 10;
            txtNote.FillColor = Color.FromArgb(35, 20, 65);
            txtNote.ForeColor = Color.White;
            txtNote.Font = new Font("Comic Sans MS", 10F, FontStyle.Regular);
            txtNote.Multiline = true;

            // buttons (match Add/Edit Staff)
            void StyleButton(Guna2Button b, string text, int x, int y, Color fill)
            {
                b.Text = text;
                b.Location = new Point(x, y);
                b.Size = new Size(120, 40);
                b.BorderRadius = 16;
                b.FillColor = fill;
                b.Font = new Font("Comic Sans MS", 11F, FontStyle.Bold);
                b.ForeColor = Color.White;
                b.Cursor = Cursors.Hand;
            }

            StyleButton(btnCancel, "Cancel", 300, 412, Color.FromArgb(60, 45, 90));
            StyleButton(btnSave, "Save", 430, 412, Color.FromArgb(120, 90, 255));

            btnCancel.Click += (_, __) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += (_, __) => Save();

            cmbBooking.SelectedIndexChanged += (_, __) => OnBookingChanged();

            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblClient, cmbClient,
                lblService, cmbServiceEvent,
                lblBooking, cmbBooking,
                lblAmount, numAmount,
                lblPaidAt, dtPaidAt,
                lblNote, txtNote,
                btnCancel, btnSave
            });
        }

        private void LoadData()
        {
            var clients = AppData.ClientsRepo.GetAll().OrderBy(x => x.Id).ToList();
            cmbClient.DataSource = clients;
            cmbClient.DisplayMember = "FullName";
            cmbClient.ValueMember = "Id";

            var services = AppData.ServiceEventsRepo.GetAll()
                .Where(x => x.Status.Trim().Equals("Active", StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.Id)
                .Select(x => new { Id = x.Id, Text = $"{x.Name} ({x.Category})" })
                .ToList();
            cmbServiceEvent.DataSource = services;
            cmbServiceEvent.DisplayMember = "Text";
            cmbServiceEvent.ValueMember = "Id";

            var bookings = AppSession.IsAdmin
                ? AppData.BookingsRepo.GetAll()
                : AppData.BookingsRepo.GetForStaff(AppSession.CurrentUser!.Id);

            var bookingItems = bookings
                .OrderByDescending(x => x.Id)
                .Select(b =>
                {
                    var c = AppData.ClientsRepo.GetById(b.ClientId);
                    var s = AppData.ServiceEventsRepo.GetById(b.ServiceEventId);
                    var sText = s == null ? "Unknown" : $"{s.Name} ({s.Category})";
                    return new BookingItem
                    {
                        Id = b.Id,
                        Text = $"#{b.Id} - {c?.FullName ?? "Unknown"} - {sText} - {b.ScheduledDate:MM/dd/yyyy hh:mm tt}"
                    };
                }).ToList();

            bookingItems.Insert(0, new BookingItem { Id = 0, Text = "(None)" });

            cmbBooking.DisplayMember = nameof(BookingItem.Text);
            cmbBooking.ValueMember = nameof(BookingItem.Id);
            cmbBooking.DataSource = bookingItems;
        }

        private void BindExisting()
        {
            if (_existing == null)
            {
                dtPaidAt.Value = DateTime.Now;
                return;
            }

            cmbClient.SelectedValue = _existing.ClientId;
            cmbServiceEvent.SelectedValue = _existing.ServiceEventId;
            cmbBooking.SelectedValue = _existing.BookingId ?? 0;
            numAmount.Value = _existing.Amount;
            dtPaidAt.Value = _existing.PaidAt;
            txtNote.Text = "";
        }

        private void OnBookingChanged()
        {
            if (_existing != null) return; // don't override when editing

            var bookingId = Convert.ToInt32(cmbBooking.SelectedValue ?? 0);
            if (bookingId <= 0) return;

            var b = AppData.BookingsRepo.GetById(bookingId);
            if (b == null) return;

            cmbClient.SelectedValue = b.ClientId;
            cmbServiceEvent.SelectedValue = b.ServiceEventId;
        }

        private void Save()
        {
            if (!AppSession.IsSignedIn)
            {
                MessageBox.Show("Please login again.", "Session", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbClient.SelectedValue == null || cmbServiceEvent.SelectedValue == null)
            {
                MessageBox.Show("Please select a client and a service/event.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var clientId = (int)cmbClient.SelectedValue;
            var serviceEventId = (int)cmbServiceEvent.SelectedValue;
            var bookingId = Convert.ToInt32(cmbBooking.SelectedValue ?? 0);
            int? linkedBooking = bookingId > 0 ? bookingId : null;

            var payment = _existing ?? new Payment();
            payment.ClientId = clientId;
            payment.ServiceEventId = serviceEventId;
            payment.BookingId = linkedBooking;
            payment.Amount = numAmount.Value;
            payment.PaidAt = dtPaidAt.Value;

            if (_existing == null)
            {
                payment.CreatedByUserId = AppSession.CurrentUser!.Id;
                payment.CreatedAt = DateTime.Now;
                AppData.PaymentsRepo.Add(payment);
            }
            else
            {
                AppData.PaymentsRepo.Update(payment);
            }

            Result = payment;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
