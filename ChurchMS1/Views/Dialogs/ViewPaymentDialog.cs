using System;
using System.Drawing;
using System.Windows.Forms;
using ChurchMS1.Models;
using ChurchMS1.Repositories;
using Guna.UI2.WinForms;

namespace ChurchMS1.Views.Dialogs
{
    // Styled view modal to match the system's dark theme (similar to ViewStaffDialog)
    public class ViewPaymentDialog : Form
    {
        public ViewPaymentDialog(Payment item)
        {
            Text = "Payment Details";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(20, 10, 40);
            ForeColor = Color.White;
            ClientSize = new Size(560, 360);

            var client = AppData.ClientsRepo.GetById(item.ClientId);
            var svc = AppData.ServiceEventsRepo.GetById(item.ServiceEventId);
            var svcText = svc == null ? "Unknown" : $"{svc.Name} ({svc.Category})";

            var lblTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Comic Sans MS", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                Text = "Payment Details"
            };

            // helper for labels
            Label MakeLabel(string text, int y)
            {
                return new Label
                {
                    AutoSize = true,
                    Font = new Font("Comic Sans MS", 10F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(22, y),
                    Text = text
                };
            }

            Label MakeValue(string text, int y)
            {
                return new Label
                {
                    AutoSize = true,
                    Font = new Font("Comic Sans MS", 10F, FontStyle.Regular),
                    ForeColor = Color.White,
                    Location = new Point(170, y),
                    Text = text
                };
            }

            int y0 = 72;
            int step = 28;

            var l1 = MakeLabel("Payment ID:", y0);
            var v1 = MakeValue(item.Id.ToString(), y0);

            var l2 = MakeLabel("Client:", y0 + step);
            var v2 = MakeValue(client?.FullName ?? "Unknown", y0 + step);

            var l3 = MakeLabel("Service/Event:", y0 + step * 2);
            var v3 = MakeValue(svcText, y0 + step * 2);

            var l4 = MakeLabel("Amount:", y0 + step * 3);
            var v4 = MakeValue(item.Amount.ToString("0.00"), y0 + step * 3);

            var l5 = MakeLabel("Paid At:", y0 + step * 4);
            var v5 = MakeValue(item.PaidAt.ToString("MM/dd/yyyy hh:mm tt"), y0 + step * 4);

            var l6 = MakeLabel("Created At:", y0 + step * 5);
            var v6 = MakeValue(item.CreatedAt.ToString("MM/dd/yyyy hh:mm tt"), y0 + step * 5);

            var l7 = MakeLabel("Verified:", y0 + step * 6);
            var v7 = MakeValue(item.IsVerified ? "Yes" : "No", y0 + step * 6);

            var btnClose = new Guna2Button
            {
                Text = "Close",
                Location = new Point(430, 300),
                Size = new Size(110, 40),
                BorderRadius = 16,
                FillColor = Color.FromArgb(120, 90, 255),
                Font = new Font("Comic Sans MS", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnClose.Click += (_, __) => Close();

            Controls.Add(lblTitle);
            Controls.AddRange(new Control[] { l1, v1, l2, v2, l3, v3, l4, v4, l5, v5, l6, v6, l7, v7, btnClose });
        }
    }
}
