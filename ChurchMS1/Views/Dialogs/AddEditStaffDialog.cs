using ChurchMS1.Models;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ChurchMS1.Views.Dialogs
{
    public partial class AddEditStaffDialog : Form
    {
        public enum DialogMode { Add, Edit }

        public DialogMode Mode { get; private set; }
        public User? ResultUser { get; private set; }

        private int _editId;

        // ✅ Show/Hide password icon
        private Label? _pwdToggleLabel;
        private bool _passwordVisible = false;

        // ✅ Parameterless constructor for designer
        public AddEditStaffDialog()
        {
            InitializeComponent();
            Mode = DialogMode.Add;
            _editId = 0;

            WireEvents();
            LoadAddDefaults();
        }

        public AddEditStaffDialog(DialogMode mode, User? user = null)
        {
            InitializeComponent();

            Mode = mode;
            _editId = (mode == DialogMode.Edit && user != null) ? user.Id : 0;

            WireEvents();
            AddPasswordToggleIcon();

            if (mode == DialogMode.Edit && user != null)
                LoadUser(user);
            else
                LoadAddDefaults();
        }

        private void WireEvents()
        {
            // ✅ no lambdas required
            btnCancel.Click += BtnCancel_Click;
            btnSave.Click += BtnSave_Click;

            // icon placement
            txtPassword.Resize += TxtPassword_Resize;
            txtPassword.LocationChanged += TxtPassword_LocationChanged;
        }

        private void LoadAddDefaults()
        {
            lblTitle.Text = "Add New Staff";
            btnSave.Text = "Add Staff";

            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedItem = "Active";
            if (cmbRole.Items.Count > 0) cmbRole.SelectedItem = "Staff";

            AddPasswordToggleIcon();
            PositionPasswordIcon();
        }

        private void LoadUser(User user)
        {
            lblTitle.Text = "Edit Staff";
            btnSave.Text = "Update Staff";

            txtFullName.Text = user.FullName;
            txtUsername.Text = user.Username;
            txtPassword.Text = user.Password;

            cmbRole.SelectedItem = string.IsNullOrWhiteSpace(user.Role) ? "Staff" : user.Role;
            cmbStatus.SelectedItem = string.IsNullOrWhiteSpace(user.Status) ? "Active" : user.Status;

            AddPasswordToggleIcon();
            PositionPasswordIcon();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // ✅ Adds clickable eye icon inside password box
        private void AddPasswordToggleIcon()
        {
            if (_pwdToggleLabel != null)
                return;

            _pwdToggleLabel = new Label
            {
                AutoSize = false,
                Text = "\uE890", // View
                Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular),
                ForeColor = Color.FromArgb(90, 90, 90),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(28, 28),
                Cursor = Cursors.Hand
            };

            _pwdToggleLabel.Click += PwdToggleLabel_Click;

            _pwdToggleLabel.Parent = txtPassword;
            _pwdToggleLabel.BringToFront();

            PositionPasswordIcon();
        }

        private void PwdToggleLabel_Click(object? sender, EventArgs e)
        {
            TogglePasswordVisibility();
        }

        private void TxtPassword_Resize(object? sender, EventArgs e)
        {
            PositionPasswordIcon();
        }

        private void TxtPassword_LocationChanged(object? sender, EventArgs e)
        {
            PositionPasswordIcon();
        }

        private void PositionPasswordIcon()
        {
            if (_pwdToggleLabel == null) return;

            int x = txtPassword.Width - _pwdToggleLabel.Width - 8;
            int y = (txtPassword.Height - _pwdToggleLabel.Height) / 2;
            if (y < 0) y = 0;

            _pwdToggleLabel.Location = new Point(x, y);
        }

        private void TogglePasswordVisibility()
        {
            _passwordVisible = !_passwordVisible;

            if (_passwordVisible)
            {
                txtPassword.PasswordChar = '\0';
                if (_pwdToggleLabel != null) _pwdToggleLabel.Text = "\uE8F4"; // Hide
            }
            else
            {
                txtPassword.PasswordChar = '●';
                if (_pwdToggleLabel != null) _pwdToggleLabel.Text = "\uE890"; // View
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                var fullName = txtFullName.Text.Trim();
                var username = txtUsername.Text.Trim();
                var password = txtPassword.Text.Trim();
                var role = cmbRole.SelectedItem?.ToString() ?? "Staff";
                var status = cmbStatus.SelectedItem?.ToString() ?? "Active";

                if (string.IsNullOrWhiteSpace(fullName))
                    throw new Exception("Full name is required.");
                if (string.IsNullOrWhiteSpace(username))
                    throw new Exception("Username is required.");
                if (string.IsNullOrWhiteSpace(password))
                    throw new Exception("Password is required.");
                if (string.IsNullOrWhiteSpace(role))
                    throw new Exception("Role is required.");

                // ✅ Strong password validation
                var pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$";
                if (!Regex.IsMatch(password, pattern))
                    throw new Exception("Password must be at least 8 characters and include uppercase, lowercase, number, and special character.");

                ResultUser = new User
                {
                    Id = _editId,
                    FullName = fullName,
                    Username = username,
                    Password = password,
                    Role = role,
                    Status = string.IsNullOrWhiteSpace(status) ? "Active" : status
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