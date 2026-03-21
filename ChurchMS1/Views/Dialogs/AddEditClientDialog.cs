using ChurchMS1.Models;
using System.Windows.Forms;
using Guna.UI2.WinForms;

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace ChurchMS1.Views.Dialogs
{
    public partial class AddEditClientDialog : Form
    {
        public enum DialogMode { Add, Edit }

        public DialogMode Mode { get; }
        public Client? ResultClient { get; private set; }

        private readonly int _editId;

        public AddEditClientDialog(DialogMode mode, Client? client = null)
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Mode = mode;

            // ✅ CONTACT NO → Numbers only while typing
            txtContactNo.KeyPress += txtContactNo_KeyPress;

            if (mode == DialogMode.Edit && client != null)
            {
                _editId = client.Id;

                txtFullName.Text = client.FullName;
                txtServiceType.Text = client.ServiceType;

                txtContactNo.Text = client.ContactNo;
                txtEmail.Text = client.Email;

                txtAddress.Text = client.Address;
                txtNotes.Text = client.Notes;

                lblTitle.Text = "Update Client";
                btnSave.Text = "Update";
            }
            else
            {
                _editId = 0;
                lblTitle.Text = "Add Client";
                btnSave.Text = "Save";
            }
        }

        // ✅ BLOCK NON-NUMERIC INPUT
        private void txtContactNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // ✅ EMAIL VALIDATION METHOD
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var fullName = txtFullName.Text.Trim();
                var serviceType = txtServiceType.Text.Trim();
                var contactNo = txtContactNo.Text.Trim();
                var email = txtEmail.Text.Trim();
                var address = txtAddress.Text.Trim();
                var notes = txtNotes.Text.Trim();

                if (string.IsNullOrWhiteSpace(fullName))
                    throw new Exception("Full name is required.");

                if (string.IsNullOrWhiteSpace(serviceType))
                    throw new Exception("Service Type is required.");

                if (string.IsNullOrWhiteSpace(contactNo))
                    throw new Exception("Contact No. is required.");

                // ✅ Contact No must be 10–15 digits only
                if (!Regex.IsMatch(contactNo, @"^\d{11}$"))
                    throw new Exception("Contact No. must be 11 digits only.");

                if (string.IsNullOrWhiteSpace(email))
                    throw new Exception("Email is required.");

                // ✅ Email format validation
                if (!IsValidEmail(email))
                    throw new Exception("Please enter a valid email address.");

                if (string.IsNullOrWhiteSpace(address))
                    throw new Exception("Address is required.");

                ResultClient = new Client
                {
                    FullName = fullName,
                    ServiceType = serviceType,
                    ContactNo = contactNo,
                    Email = email,
                    Address = address,
                    Notes = notes,
                    Status = "Active"
                };

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
