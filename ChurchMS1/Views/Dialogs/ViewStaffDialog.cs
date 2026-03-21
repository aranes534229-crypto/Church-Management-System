using ChurchMS1.Models;
using System;
using System.Windows.Forms;

namespace ChurchMS1.Views.Dialogs
{
    public partial class ViewStaffDialog : Form
    {
        private User? _user;

        // ✅ Parameterless constructor for Designer
        public ViewStaffDialog()
        {
            InitializeComponent();
            WireEvents();
        }

        public ViewStaffDialog(User user) : this()
        {
            SetUser(user);
        }

        private void WireEvents()
        {
            btnClose.Click += BtnClose_Click;
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        public void SetUser(User user)
        {
            _user = user;

            lblIdValue.Text = user.Id.ToString();
            lblFullNameValue.Text = user.FullName ?? "";
            lblUsernameValue.Text = user.Username ?? "";
            lblRoleValue.Text = user.Role ?? "";
            lblStatusValue.Text = user.Status ?? "";
        }
    }
}