using ChurchMS1.Models;
using ChurchMS1.Repositories;
using ChurchMS1.Security;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ChurchMS1.Views.Dialogs
{
    public partial class ScheduleBookingDialog : Form
    {
        public enum DialogMode { Add, Edit }

        private readonly DialogMode _mode;
        private readonly Booking? _existing;

        public Booking? ResultBooking { get; private set; }

        public ScheduleBookingDialog(DialogMode mode, int? preselectedServiceEventId = null, Booking? existing = null)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;

            _mode = mode;
            _existing = existing;

            Text = mode == DialogMode.Add ? "Schedule Service / Event" : "Update Scheduled Service / Event";
            btnSave.Text = mode == DialogMode.Add ? "Save" : "Update";

            // Load clients
            var clients = AppData.ClientsRepo.GetAll()
                .OrderBy(c => c.FullName)
                .ToList();
            cboClient.DisplayMember = "FullName";
            cboClient.ValueMember = "Id";
            cboClient.DataSource = clients;

            // Load active services/events
            var services = AppData.ServiceEventsRepo.GetAll()
                .Where(s => (s.Status ?? "").Equals("Active", StringComparison.OrdinalIgnoreCase))
                .OrderBy(s => s.Name)
                .ToList();
            cboServiceEvent.DisplayMember = "Name";
            cboServiceEvent.ValueMember = "Id";
            cboServiceEvent.DataSource = services;

            // Load assignees (staff). Admin can assign to any active staff; Staff is assigned to self.
            var allUsers = AppData.UsersRepo.GetAll()
                .Where(u => (u.Status ?? "").Equals("Active", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var staffUsers = allUsers
                .Where(u => (u.Role ?? "").Equals("Staff", StringComparison.OrdinalIgnoreCase) || (u.Role ?? "").Equals("Employee", StringComparison.OrdinalIgnoreCase))
                .OrderBy(u => u.FullName)
                .ToList();

            // Allow assigning to Admin as well (optional), but default is staff.
            if (AppSession.IsAdmin)
            {
                cboAssignee.DisplayMember = "FullName";
                cboAssignee.ValueMember = "Id";
                cboAssignee.DataSource = staffUsers;
                cboAssignee.Enabled = true;
            }
            else
            {
                // Staff: force assignee to self
                cboAssignee.DisplayMember = "FullName";
                cboAssignee.ValueMember = "Id";
                cboAssignee.DataSource = allUsers.Where(u => u.Id == AppSession.CurrentUser!.Id).ToList();
                cboAssignee.Enabled = false;
            }


            // Prefill
            if (mode == DialogMode.Edit && existing != null)
            {
                cboClient.SelectedValue = existing.ClientId;
                cboServiceEvent.SelectedValue = existing.ServiceEventId;
                dtpScheduled.Value = existing.ScheduledDate;
                txtNotes.Text = existing.Notes ?? string.Empty;
                cboAssignee.SelectedValue = existing.AssignedToUserId ?? existing.CreatedByUserId;
            }
            else
            {
                if (preselectedServiceEventId.HasValue)
                    cboServiceEvent.SelectedValue = preselectedServiceEventId.Value;
                dtpScheduled.Value = DateTime.Now;
                cboAssignee.SelectedValue = AppSession.CurrentUser?.Id;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!AppSession.IsSignedIn)
            {
                MessageBox.Show("You must be logged in.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cboClient.SelectedValue == null || cboServiceEvent.SelectedValue == null)
            {
                MessageBox.Show("Please select a client and a service/event.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int clientId = Convert.ToInt32(cboClient.SelectedValue);
            int serviceEventId = Convert.ToInt32(cboServiceEvent.SelectedValue);
            int assigneeId = cboAssignee.SelectedValue == null ? AppSession.CurrentUser!.Id : Convert.ToInt32(cboAssignee.SelectedValue);

            if (_mode == DialogMode.Add)
            {
                ResultBooking = new Booking
                {
                    ClientId = clientId,
                    ServiceEventId = serviceEventId,
                    ScheduledDate = dtpScheduled.Value,
                    Notes = txtNotes.Text ?? string.Empty,
                    CreatedByUserId = AppSession.CurrentUser!.Id,
                    AssignedToUserId = assigneeId,
                    CreatedAt = DateTime.Now
                };
            }
            else
            {
                if (_existing == null)
                {
                    MessageBox.Show("Missing booking record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ResultBooking = new Booking
                {
                    Id = _existing.Id,
                    ClientId = clientId,
                    ServiceEventId = serviceEventId,
                    ScheduledDate = dtpScheduled.Value,
                    Notes = txtNotes.Text ?? string.Empty,
                    CreatedByUserId = _existing.CreatedByUserId,
                    AssignedToUserId = assigneeId,
                    CreatedAt = _existing.CreatedAt
                };
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
