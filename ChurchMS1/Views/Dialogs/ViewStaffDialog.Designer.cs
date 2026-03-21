namespace ChurchMS1.Views.Dialogs
{
    partial class ViewStaffDialog
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblStatus;

        private System.Windows.Forms.Label lblIdValue;
        private System.Windows.Forms.Label lblFullNameValue;
        private System.Windows.Forms.Label lblUsernameValue;
        private System.Windows.Forms.Label lblRoleValue;
        private System.Windows.Forms.Label lblStatusValue;

        private System.Windows.Forms.Label lblPasswordNote;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblId = new Label();
            lblFullName = new Label();
            lblUsername = new Label();
            lblRole = new Label();
            lblStatus = new Label();
            lblIdValue = new Label();
            lblFullNameValue = new Label();
            lblUsernameValue = new Label();
            lblRoleValue = new Label();
            lblStatusValue = new Label();
            lblPasswordNote = new Label();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Comic Sans MS", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(137, 27);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Staff Details";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
            lblId.ForeColor = Color.White;
            lblId.Location = new Point(20, 70);
            lblId.Name = "lblId";
            lblId.Size = new Size(33, 19);
            lblId.TabIndex = 1;
            lblId.Text = "ID:";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
            lblFullName.ForeColor = Color.White;
            lblFullName.Location = new Point(20, 100);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(83, 19);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name:";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
            lblUsername.ForeColor = Color.White;
            lblUsername.Location = new Point(20, 130);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(81, 19);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "Username:";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
            lblRole.ForeColor = Color.White;
            lblRole.Location = new Point(20, 160);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(43, 19);
            lblRole.TabIndex = 4;
            lblRole.Text = "Role:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(20, 190);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(61, 19);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status:";
            // 
            // lblIdValue
            // 
            lblIdValue.AutoSize = true;
            lblIdValue.Font = new Font("Comic Sans MS", 10F);
            lblIdValue.ForeColor = Color.White;
            lblIdValue.Location = new Point(160, 70);
            lblIdValue.Name = "lblIdValue";
            lblIdValue.Size = new Size(14, 19);
            lblIdValue.TabIndex = 6;
            lblIdValue.Text = "-";
            // 
            // lblFullNameValue
            // 
            lblFullNameValue.AutoSize = true;
            lblFullNameValue.Font = new Font("Comic Sans MS", 10F);
            lblFullNameValue.ForeColor = Color.White;
            lblFullNameValue.Location = new Point(160, 100);
            lblFullNameValue.Name = "lblFullNameValue";
            lblFullNameValue.Size = new Size(14, 19);
            lblFullNameValue.TabIndex = 7;
            lblFullNameValue.Text = "-";
            // 
            // lblUsernameValue
            // 
            lblUsernameValue.AutoSize = true;
            lblUsernameValue.Font = new Font("Comic Sans MS", 10F);
            lblUsernameValue.ForeColor = Color.White;
            lblUsernameValue.Location = new Point(160, 130);
            lblUsernameValue.Name = "lblUsernameValue";
            lblUsernameValue.Size = new Size(14, 19);
            lblUsernameValue.TabIndex = 8;
            lblUsernameValue.Text = "-";
            // 
            // lblRoleValue
            // 
            lblRoleValue.AutoSize = true;
            lblRoleValue.Font = new Font("Comic Sans MS", 10F);
            lblRoleValue.ForeColor = Color.White;
            lblRoleValue.Location = new Point(160, 160);
            lblRoleValue.Name = "lblRoleValue";
            lblRoleValue.Size = new Size(14, 19);
            lblRoleValue.TabIndex = 9;
            lblRoleValue.Text = "-";
            // 
            // lblStatusValue
            // 
            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new Font("Comic Sans MS", 10F);
            lblStatusValue.ForeColor = Color.White;
            lblStatusValue.Location = new Point(160, 190);
            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Size = new Size(14, 19);
            lblStatusValue.TabIndex = 10;
            lblStatusValue.Text = "-";
            // 
            // lblPasswordNote
            // 
            lblPasswordNote.Font = new Font("Comic Sans MS", 9F, FontStyle.Italic);
            lblPasswordNote.ForeColor = Color.FromArgb(210, 210, 220);
            lblPasswordNote.Location = new Point(20, 222);
            lblPasswordNote.Name = "lblPasswordNote";
            lblPasswordNote.Size = new Size(410, 30);
            lblPasswordNote.TabIndex = 11;
            lblPasswordNote.Text = "Password is hidden for safety.";
            // 
            // btnClose
            // 
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderColor = Color.Blue;
            btnClose.Location = new Point(328, 272);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 36);
            btnClose.TabIndex = 41;
            btnClose.Text = "Close";
            // 
            // ViewStaffDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 10, 40);
            ClientSize = new Size(460, 320);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Controls.Add(lblId);
            Controls.Add(lblFullName);
            Controls.Add(lblUsername);
            Controls.Add(lblRole);
            Controls.Add(lblStatus);
            Controls.Add(lblIdValue);
            Controls.Add(lblFullNameValue);
            Controls.Add(lblUsernameValue);
            Controls.Add(lblRoleValue);
            Controls.Add(lblStatusValue);
            Controls.Add(lblPasswordNote);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ViewStaffDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "View Staff";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
    }
}