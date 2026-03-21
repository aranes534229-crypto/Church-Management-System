namespace ChurchMS1.Views.Dialogs
{
    partial class ViewBookingDialog
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.Label lblScheduled;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label lblCreatedAt;

        private System.Windows.Forms.Label lblIdValue;
        private System.Windows.Forms.Label lblClientValue;
        private System.Windows.Forms.Label lblServiceValue;
        private System.Windows.Forms.Label lblScheduledValue;
        private System.Windows.Forms.Label lblNotesValue;
        private System.Windows.Forms.Label lblCreatedAtValue;

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlLine;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.lblClient = new System.Windows.Forms.Label();
            this.lblService = new System.Windows.Forms.Label();
            this.lblScheduled = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.lblCreatedAt = new System.Windows.Forms.Label();
            this.lblIdValue = new System.Windows.Forms.Label();
            this.lblClientValue = new System.Windows.Forms.Label();
            this.lblServiceValue = new System.Windows.Forms.Label();
            this.lblScheduledValue = new System.Windows.Forms.Label();
            this.lblNotesValue = new System.Windows.Forms.Label();
            this.lblCreatedAtValue = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlLine = new System.Windows.Forms.Panel();
            this.SuspendLayout();

            // Form
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 360);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = System.Drawing.Color.FromArgb(20, 10, 40);
            this.ForeColor = System.Drawing.Color.White;
            this.Text = "Schedule Details";

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Text = "Scheduled Service / Event";

            // Line
            this.pnlLine.BackColor = System.Drawing.Color.FromArgb(55, 35, 90);
            this.pnlLine.Location = new System.Drawing.Point(20, 46);
            this.pnlLine.Size = new System.Drawing.Size(520, 2);

            // Labels (left)
            var labelFont = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold);
            int leftX = 24;
            int valX = 150;
            int y = 64;
            int dy = 28;

            ConfigureLabel(this.lblId, "ID:", leftX, y, labelFont);
            ConfigureLabel(this.lblClient, "Client:", leftX, y += dy, labelFont);
            ConfigureLabel(this.lblService, "Service/Event:", leftX, y += dy, labelFont);
            ConfigureLabel(this.lblScheduled, "Scheduled:", leftX, y += dy, labelFont);
            ConfigureLabel(this.lblNotes, "Notes:", leftX, y += dy, labelFont);
            ConfigureLabel(this.lblCreatedAt, "Created At:", leftX, y += dy, labelFont);

            // Values (right)
            var valFont = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular);
            y = 64;
            ConfigureValue(this.lblIdValue, valX, y, valFont);
            ConfigureValue(this.lblClientValue, valX, y += dy, valFont);
            ConfigureValue(this.lblServiceValue, valX, y += dy, valFont);
            ConfigureValue(this.lblScheduledValue, valX, y += dy, valFont);

            // Notes value (wrap)
            this.lblNotesValue.Font = valFont;
            this.lblNotesValue.ForeColor = System.Drawing.Color.White;
            this.lblNotesValue.Location = new System.Drawing.Point(valX, y += dy);
            this.lblNotesValue.Size = new System.Drawing.Size(390, 56);
            this.lblNotesValue.Text = "-";

            // CreatedAt value
            this.lblCreatedAtValue.Font = valFont;
            this.lblCreatedAtValue.ForeColor = System.Drawing.Color.White;
            this.lblCreatedAtValue.Location = new System.Drawing.Point(valX, y += (dy + 30));
            this.lblCreatedAtValue.Size = new System.Drawing.Size(390, 22);
            this.lblCreatedAtValue.Text = "-";

            // Close button
            this.btnClose.Text = "Close";
            this.btnClose.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.Size = new System.Drawing.Size(120, 40);
            this.btnClose.Location = new System.Drawing.Point(420, 300);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlLine);

            this.Controls.Add(this.lblId);
            this.Controls.Add(this.lblClient);
            this.Controls.Add(this.lblService);
            this.Controls.Add(this.lblScheduled);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.lblCreatedAt);

            this.Controls.Add(this.lblIdValue);
            this.Controls.Add(this.lblClientValue);
            this.Controls.Add(this.lblServiceValue);
            this.Controls.Add(this.lblScheduledValue);
            this.Controls.Add(this.lblNotesValue);
            this.Controls.Add(this.lblCreatedAtValue);

            this.Controls.Add(this.btnClose);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private static void ConfigureLabel(System.Windows.Forms.Label lbl, string text, int x, int y, System.Drawing.Font font)
        {
            lbl.AutoSize = true;
            lbl.Text = text;
            lbl.Font = font;
            lbl.ForeColor = System.Drawing.Color.White;
            lbl.Location = new System.Drawing.Point(x, y);
        }

        private static void ConfigureValue(System.Windows.Forms.Label lbl, int x, int y, System.Drawing.Font font)
        {
            lbl.Font = font;
            lbl.ForeColor = System.Drawing.Color.White;
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.Size = new System.Drawing.Size(390, 22);
            lbl.Text = "-";
        }

        #endregion
    }
}
