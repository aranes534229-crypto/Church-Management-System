namespace ChurchMS1.Views.Dialogs
{
    partial class AddEditStaffDialog
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Label lblFullName;
        private Guna.UI2.WinForms.Guna2TextBox txtFullName;

        private System.Windows.Forms.Label lblUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;

        private System.Windows.Forms.Label lblPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;

        private System.Windows.Forms.Label lblRole;
        private Guna.UI2.WinForms.Guna2ComboBox cmbRole;

        private System.Windows.Forms.Label lblStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatus;

        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.lblTitle = new System.Windows.Forms.Label();

            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new Guna.UI2.WinForms.Guna2ComboBox();

            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new Guna.UI2.WinForms.Guna2ComboBox();

            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();

            this.SuspendLayout();

            // ===== Form =====
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 420);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = System.Drawing.Color.FromArgb(20, 10, 40);
            this.ForeColor = System.Drawing.Color.White;
            this.Text = "Add/Edit Staff";

            // ===== Title =====
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Text = "Add New Staff";

            // ===== Label style helper (manual assignments) =====
            // Full Name label
            this.lblFullName.AutoSize = false;
            this.lblFullName.Text = "Full name";
            this.lblFullName.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.White;
            this.lblFullName.Location = new System.Drawing.Point(24, 70);
            this.lblFullName.Size = new System.Drawing.Size(120, 28);

            // Username label
            this.lblUsername.AutoSize = false;
            this.lblUsername.Text = "Username";
            this.lblUsername.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.White;
            this.lblUsername.Location = new System.Drawing.Point(24, 122);
            this.lblUsername.Size = new System.Drawing.Size(120, 28);

            // Password label
            this.lblPassword.AutoSize = false;
            this.lblPassword.Text = "Password";
            this.lblPassword.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.White;
            this.lblPassword.Location = new System.Drawing.Point(24, 174);
            this.lblPassword.Size = new System.Drawing.Size(120, 28);

            // Role label
            this.lblRole.AutoSize = false;
            this.lblRole.Text = "Role";
            this.lblRole.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.White;
            this.lblRole.Location = new System.Drawing.Point(24, 226);
            this.lblRole.Size = new System.Drawing.Size(120, 28);

            // Status label
            this.lblStatus.AutoSize = false;
            this.lblStatus.Text = "Status";
            this.lblStatus.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(330, 226);
            this.lblStatus.Size = new System.Drawing.Size(60, 28);

            // ===== Textboxes =====
            // txtFullName
            this.txtFullName.BorderRadius = 10;
            this.txtFullName.FillColor = System.Drawing.Color.Gainsboro;
            this.txtFullName.ForeColor = System.Drawing.Color.Black;
            this.txtFullName.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.txtFullName.Location = new System.Drawing.Point(144, 64);
            this.txtFullName.Size = new System.Drawing.Size(340, 34);

            // txtUsername
            this.txtUsername.BorderRadius = 10;
            this.txtUsername.FillColor = System.Drawing.Color.Gainsboro;
            this.txtUsername.ForeColor = System.Drawing.Color.Black;
            this.txtUsername.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.txtUsername.Location = new System.Drawing.Point(144, 116);
            this.txtUsername.Size = new System.Drawing.Size(340, 34);

            // txtPassword
            this.txtPassword.BorderRadius = 10;
            this.txtPassword.FillColor = System.Drawing.Color.Gainsboro;
            this.txtPassword.ForeColor = System.Drawing.Color.Black;
            this.txtPassword.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.txtPassword.Location = new System.Drawing.Point(144, 168);
            this.txtPassword.Size = new System.Drawing.Size(340, 34);
            this.txtPassword.PasswordChar = '●';

            // ===== ComboBoxes =====
            // cmbRole
            this.cmbRole.BorderRadius = 10;
            this.cmbRole.FillColor = System.Drawing.Color.Gainsboro;
            this.cmbRole.ForeColor = System.Drawing.Color.Black;
            this.cmbRole.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.cmbRole.Location = new System.Drawing.Point(144, 220);
            this.cmbRole.Size = new System.Drawing.Size(170, 34);
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Items.AddRange(new object[] { "Staff", "Admin" });

            // cmbStatus
            this.cmbStatus.BorderRadius = 10;
            this.cmbStatus.FillColor = System.Drawing.Color.Gainsboro;
            this.cmbStatus.ForeColor = System.Drawing.Color.Black;
            this.cmbStatus.Font = new System.Drawing.Font("Comic Sans MS", 8F);
            this.cmbStatus.Location = new System.Drawing.Point(394, 220);
            this.cmbStatus.Size = new System.Drawing.Size(90, 34);
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });

            // ===== Buttons =====
            // btnCancel
            this.btnCancel.Text = "Cancel";
            this.btnCancel.BorderRadius = 12;
            this.btnCancel.FillColor = System.Drawing.Color.FromArgb(35, 20, 65);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.Location = new System.Drawing.Point(230, 315);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnSave
            this.btnSave.Text = "Add Staff";
            this.btnSave.BorderRadius = 12;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(140, 90, 255);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.Location = new System.Drawing.Point(360, 315);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;

            // ===== Add to form =====
            this.Controls.Add(this.lblTitle);

            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.txtFullName);

            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);

            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);

            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.cmbRole);

            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);

            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}