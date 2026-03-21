namespace ChurchMS1.Views.Dialogs
{
    partial class ScheduleBookingDialog
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Label lblServiceEvent;
        private System.Windows.Forms.Label lblScheduled;
        private System.Windows.Forms.Label lblAssignee;
        private System.Windows.Forms.Label lblNotes;

        private Guna.UI2.WinForms.Guna2ComboBox cboClient;
        private Guna.UI2.WinForms.Guna2ComboBox cboServiceEvent;
        private Guna.UI2.WinForms.Guna2ComboBox cboAssignee;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpScheduled;
        private Guna.UI2.WinForms.Guna2TextBox txtNotes;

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
            this.lblClient = new System.Windows.Forms.Label();
            this.lblServiceEvent = new System.Windows.Forms.Label();
            this.lblScheduled = new System.Windows.Forms.Label();
            this.lblAssignee = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();

            this.cboClient = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cboServiceEvent = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cboAssignee = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dtpScheduled = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.txtNotes = new Guna.UI2.WinForms.Guna2TextBox();

            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();

            this.SuspendLayout();

            // ===== Form =====
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 470);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = System.Drawing.Color.FromArgb(20, 10, 40);
            this.ForeColor = System.Drawing.Color.White;
            this.Text = "Schedule Service / Event";

            // ===== Title =====
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Text = "Schedule Service / Event";

            // ===== Labels =====
            var labelFont = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold);

            this.lblClient.AutoSize = false;
            this.lblClient.Text = "Client";
            this.lblClient.Font = labelFont;
            this.lblClient.ForeColor = System.Drawing.Color.White;
            this.lblClient.Location = new System.Drawing.Point(24, 70);
            this.lblClient.Size = new System.Drawing.Size(120, 28);

            this.lblServiceEvent.AutoSize = false;
            this.lblServiceEvent.Text = "Service/Event";
            this.lblServiceEvent.Font = labelFont;
            this.lblServiceEvent.ForeColor = System.Drawing.Color.White;
            this.lblServiceEvent.Location = new System.Drawing.Point(24, 122);
            this.lblServiceEvent.Size = new System.Drawing.Size(120, 28);

            this.lblAssignee.AutoSize = false;
            this.lblAssignee.Text = "Assigned To";
            this.lblAssignee.Font = labelFont;
            this.lblAssignee.ForeColor = System.Drawing.Color.White;
            this.lblAssignee.Location = new System.Drawing.Point(24, 174);
            this.lblAssignee.Size = new System.Drawing.Size(120, 28);

            this.lblScheduled.AutoSize = false;
            this.lblScheduled.Text = "Schedule Date";
            this.lblScheduled.Font = labelFont;
            this.lblScheduled.ForeColor = System.Drawing.Color.White;
            this.lblScheduled.Location = new System.Drawing.Point(24, 226);
            this.lblScheduled.Size = new System.Drawing.Size(120, 28);

            this.lblNotes.AutoSize = false;
            this.lblNotes.Text = "Notes";
            this.lblNotes.Font = labelFont;
            this.lblNotes.ForeColor = System.Drawing.Color.White;
            this.lblNotes.Location = new System.Drawing.Point(24, 278);
            this.lblNotes.Size = new System.Drawing.Size(120, 28);

            // ===== Inputs =====
            // cboClient
            this.cboClient.BorderRadius = 10;
            this.cboClient.FillColor = System.Drawing.Color.Gainsboro;
            this.cboClient.ForeColor = System.Drawing.Color.Black;
            this.cboClient.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.cboClient.Location = new System.Drawing.Point(144, 64);
            this.cboClient.Size = new System.Drawing.Size(340, 34);
            this.cboClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // cboServiceEvent
            this.cboServiceEvent.BorderRadius = 10;
            this.cboServiceEvent.FillColor = System.Drawing.Color.Gainsboro;
            this.cboServiceEvent.ForeColor = System.Drawing.Color.Black;
            this.cboServiceEvent.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.cboServiceEvent.Location = new System.Drawing.Point(144, 116);
            this.cboServiceEvent.Size = new System.Drawing.Size(340, 34);
            this.cboServiceEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;


            // cboAssignee
            this.cboAssignee.BorderRadius = 10;
            this.cboAssignee.FillColor = System.Drawing.Color.Gainsboro;
            this.cboAssignee.ForeColor = System.Drawing.Color.Black;
            this.cboAssignee.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.cboAssignee.Location = new System.Drawing.Point(144, 168);
            this.cboAssignee.Size = new System.Drawing.Size(340, 34);
            this.cboAssignee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // dtpScheduled
            this.dtpScheduled.BorderRadius = 10;
            this.dtpScheduled.FillColor = System.Drawing.Color.Gainsboro;
            this.dtpScheduled.ForeColor = System.Drawing.Color.Black;
            this.dtpScheduled.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.dtpScheduled.Location = new System.Drawing.Point(144, 220);
            this.dtpScheduled.Size = new System.Drawing.Size(340, 34);
            this.dtpScheduled.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpScheduled.CustomFormat = "MM/dd/yyyy hh:mm tt";

            // txtNotes
            this.txtNotes.BorderRadius = 10;
            this.txtNotes.FillColor = System.Drawing.Color.Gainsboro;
            this.txtNotes.ForeColor = System.Drawing.Color.Black;
            this.txtNotes.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.txtNotes.Location = new System.Drawing.Point(144, 272);
            this.txtNotes.Size = new System.Drawing.Size(340, 76);
            this.txtNotes.Multiline = true;
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // ===== Buttons =====
            this.btnCancel.Text = "Cancel";
            this.btnCancel.BorderRadius = 12;
            this.btnCancel.FillColor = System.Drawing.Color.FromArgb(35, 20, 65);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.Location = new System.Drawing.Point(230, 367);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.btnSave.Text = "Save";
            this.btnSave.BorderRadius = 12;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(140, 90, 255);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.Location = new System.Drawing.Point(360, 367);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // ===== Add to form =====
            this.Controls.Add(this.lblTitle);

            this.Controls.Add(this.lblClient);
            this.Controls.Add(this.cboClient);

            this.Controls.Add(this.lblServiceEvent);
            this.Controls.Add(this.cboServiceEvent);

            this.Controls.Add(this.lblAssignee);
            this.Controls.Add(this.cboAssignee);

            this.Controls.Add(this.lblScheduled);
            this.Controls.Add(this.dtpScheduled);

            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.txtNotes);

            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
