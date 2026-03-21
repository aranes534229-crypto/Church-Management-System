using ChurchMS1.Models;
using ChurchMS1.Repositories;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChurchMS1.Views.Dialogs
{
    public partial class ViewBookingDialog : Form
    {
        public ViewBookingDialog(Booking booking)
        {
            InitializeComponent();

            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.BackColor = Color.Transparent;
            btnClose.ForeColor = Color.White;
            btnClose.FlatAppearance.BorderColor = Color.White;
            btnClose.FlatAppearance.BorderSize = 2;
            btnClose.Click += (s, e) => Close();

            Bind(booking);
        }

        private void Bind(Booking booking)
        {
            var client = AppData.ClientsRepo.GetById(booking.ClientId);
            var svc = AppData.ServiceEventsRepo.GetById(booking.ServiceEventId);

            lblIdValue.Text = booking.Id.ToString();
            lblClientValue.Text = client?.FullName ?? "(unknown)";
            lblServiceValue.Text = svc == null ? "(unknown)" : $"{svc.Name} ({svc.Category})";
            lblScheduledValue.Text = booking.ScheduledDate.ToString("MM/dd/yyyy hh:mm tt");
            lblNotesValue.Text = string.IsNullOrWhiteSpace(booking.Notes) ? "-" : booking.Notes;
            lblCreatedAtValue.Text = booking.CreatedAt.ToString("MM/dd/yyyy hh:mm tt");
        }
    }
}
