namespace ChurchMS1.Views.Dialogs
{
    partial class AddEditServiceEventDialog
    {
        private System.ComponentModel.IContainer components = null;

        // ===== Controls (Designer managed) =====
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Label lblName;
        private Guna.UI2.WinForms.Guna2TextBox txtName;

        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.RadioButton rdoService;
        private System.Windows.Forms.RadioButton rdoEvent;

        private System.Windows.Forms.Label lblBasePrice;
        private Guna.UI2.WinForms.Guna2TextBox txtBasePrice;

        private System.Windows.Forms.Label lblEventDate;
        private System.Windows.Forms.DateTimePicker dtpEventDate;

        private System.Windows.Forms.Label lblPromoHeader;
        private System.Windows.Forms.Panel pnlLine;

        private System.Windows.Forms.CheckBox chkPromo;

        private System.Windows.Forms.Label lblDiscountType;
        private Guna.UI2.WinForms.Guna2ComboBox cboDiscountType;

        private System.Windows.Forms.Label lblDiscountValue;
        private Guna.UI2.WinForms.Guna2TextBox txtDiscountValue;

        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStart;

        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpEnd;

        private System.Windows.Forms.Label lblStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cboStatus;

        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            lblTitle = new Label();
            lblName = new Label();
            txtName = new Guna.UI2.WinForms.Guna2TextBox();
            lblCategory = new Label();
            rdoService = new RadioButton();
            rdoEvent = new RadioButton();
            lblBasePrice = new Label();
            txtBasePrice = new Guna.UI2.WinForms.Guna2TextBox();
            lblEventDate = new Label();
            dtpEventDate = new DateTimePicker();
            lblPromoHeader = new Label();
            pnlLine = new Panel();
            chkPromo = new CheckBox();
            lblDiscountType = new Label();
            cboDiscountType = new Guna.UI2.WinForms.Guna2ComboBox();
            lblDiscountValue = new Label();
            txtDiscountValue = new Guna.UI2.WinForms.Guna2TextBox();
            lblStartDate = new Label();
            dtpStart = new DateTimePicker();
            lblEndDate = new Label();
            dtpEnd = new DateTimePicker();
            lblStatus = new Label();
            cboStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            btnSave = new Guna.UI2.WinForms.Guna2Button();
            btnCancel = new Guna.UI2.WinForms.Guna2Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Comic Sans MS", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(520, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add Service / Event";
            // 
            // lblName
            // 
            lblName.BackColor = Color.Transparent;
            lblName.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(28, 86);
            lblName.Name = "lblName";
            lblName.Size = new Size(170, 26);
            lblName.TabIndex = 1;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.BorderRadius = 18;
            txtName.CustomizableEdges = customizableEdges1;
            txtName.DefaultText = "";
            txtName.FillColor = Color.FromArgb(230, 230, 230);
            txtName.Font = new Font("Comic Sans MS", 10.5F);
            txtName.ForeColor = Color.Black;
            txtName.Location = new Point(210, 78);
            txtName.Name = "txtName";
            txtName.PlaceholderForeColor = Color.FromArgb(140, 140, 140);
            txtName.PlaceholderText = "";
            txtName.SelectedText = "";
            txtName.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtName.Size = new Size(478, 40);
            txtName.TabIndex = 2;
            // 
            // lblCategory
            // 
            lblCategory.BackColor = Color.Transparent;
            lblCategory.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            lblCategory.ForeColor = Color.White;
            lblCategory.Location = new Point(28, 142);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(170, 26);
            lblCategory.TabIndex = 3;
            lblCategory.Text = "Category";
            // 
            // rdoService
            // 
            rdoService.BackColor = Color.Transparent;
            rdoService.Font = new Font("Comic Sans MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoService.ForeColor = Color.White;
            rdoService.Location = new Point(210, 144);
            rdoService.Name = "rdoService";
            rdoService.Size = new Size(110, 24);
            rdoService.TabIndex = 4;
            rdoService.Text = "Service";
            rdoService.UseVisualStyleBackColor = false;
            // 
            // rdoEvent
            // 
            rdoEvent.BackColor = Color.Transparent;
            rdoEvent.Font = new Font("Comic Sans MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoEvent.ForeColor = Color.White;
            rdoEvent.Location = new Point(350, 144);
            rdoEvent.Name = "rdoEvent";
            rdoEvent.Size = new Size(110, 24);
            rdoEvent.TabIndex = 5;
            rdoEvent.Text = "Event";
            rdoEvent.UseVisualStyleBackColor = false;
            // 
            // lblBasePrice
            // 
            lblBasePrice.BackColor = Color.Transparent;
            lblBasePrice.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            lblBasePrice.ForeColor = Color.White;
            lblBasePrice.Location = new Point(28, 198);
            lblBasePrice.Name = "lblBasePrice";
            lblBasePrice.Size = new Size(170, 26);
            lblBasePrice.TabIndex = 6;
            lblBasePrice.Text = "Base Price";
            // 
            // txtBasePrice
            // 
            txtBasePrice.BorderRadius = 18;
            txtBasePrice.CustomizableEdges = customizableEdges3;
            txtBasePrice.DefaultText = "";
            txtBasePrice.FillColor = Color.FromArgb(230, 230, 230);
            txtBasePrice.Font = new Font("Comic Sans MS", 10.5F);
            txtBasePrice.ForeColor = Color.Black;
            txtBasePrice.Location = new Point(210, 190);
            txtBasePrice.Name = "txtBasePrice";
            txtBasePrice.PlaceholderForeColor = Color.FromArgb(140, 140, 140);
            txtBasePrice.PlaceholderText = "";
            txtBasePrice.SelectedText = "";
            txtBasePrice.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtBasePrice.Size = new Size(240, 40);
            txtBasePrice.TabIndex = 7;
            // 
            // lblEventDate
            // 
            lblEventDate.BackColor = Color.Transparent;
            lblEventDate.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            lblEventDate.ForeColor = Color.White;
            lblEventDate.Location = new Point(28, 254);
            lblEventDate.Name = "lblEventDate";
            lblEventDate.Size = new Size(170, 26);
            lblEventDate.TabIndex = 8;
            lblEventDate.Text = "Event Date";
            // 
            // dtpEventDate
            // 
            dtpEventDate.Font = new Font("Comic Sans MS", 10F);
            dtpEventDate.Format = DateTimePickerFormat.Short;
            dtpEventDate.Location = new Point(210, 252);
            dtpEventDate.Name = "dtpEventDate";
            dtpEventDate.Size = new Size(240, 26);
            dtpEventDate.TabIndex = 9;
            // 
            // lblPromoHeader
            // 
            lblPromoHeader.BackColor = Color.Transparent;
            lblPromoHeader.Font = new Font("Comic Sans MS", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPromoHeader.ForeColor = Color.White;
            lblPromoHeader.Location = new Point(28, 318);
            lblPromoHeader.Name = "lblPromoHeader";
            lblPromoHeader.Size = new Size(660, 24);
            lblPromoHeader.TabIndex = 10;
            lblPromoHeader.Text = "Promotion / Discount Settings";
            // 
            // pnlLine
            // 
            pnlLine.BackColor = Color.FromArgb(120, 120, 160);
            pnlLine.Location = new Point(28, 348);
            pnlLine.Name = "pnlLine";
            pnlLine.Size = new Size(660, 1);
            pnlLine.TabIndex = 11;
            // 
            // chkPromo
            // 
            chkPromo.BackColor = Color.Transparent;
            chkPromo.Font = new Font("Comic Sans MS", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkPromo.ForeColor = Color.White;
            chkPromo.Location = new Point(210, 370);
            chkPromo.Name = "chkPromo";
            chkPromo.Size = new Size(220, 24);
            chkPromo.TabIndex = 12;
            chkPromo.Text = "Enable Promotion";
            chkPromo.UseVisualStyleBackColor = false;
            // 
            // lblDiscountType
            // 
            lblDiscountType.BackColor = Color.Transparent;
            lblDiscountType.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            lblDiscountType.ForeColor = Color.White;
            lblDiscountType.Location = new Point(28, 422);
            lblDiscountType.Name = "lblDiscountType";
            lblDiscountType.Size = new Size(170, 26);
            lblDiscountType.TabIndex = 13;
            lblDiscountType.Text = "Discount Type";
            // 
            // cboDiscountType
            // 
            cboDiscountType.BackColor = Color.Transparent;
            cboDiscountType.BorderRadius = 18;
            cboDiscountType.CustomizableEdges = customizableEdges5;
            cboDiscountType.DrawMode = DrawMode.OwnerDrawFixed;
            cboDiscountType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDiscountType.FocusedColor = Color.Empty;
            cboDiscountType.Font = new Font("Comic Sans MS", 10.5F);
            cboDiscountType.ForeColor = Color.Black;
            cboDiscountType.ItemHeight = 30;
            cboDiscountType.Items.AddRange(new object[] { "Percentage", "Fixed" });
            cboDiscountType.Location = new Point(210, 414);
            cboDiscountType.Name = "cboDiscountType";
            cboDiscountType.ShadowDecoration.CustomizableEdges = customizableEdges6;
            cboDiscountType.Size = new Size(240, 36);
            cboDiscountType.TabIndex = 14;
            // 
            // lblDiscountValue
            // 
            lblDiscountValue.BackColor = Color.Transparent;
            lblDiscountValue.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            lblDiscountValue.ForeColor = Color.White;
            lblDiscountValue.Location = new Point(28, 478);
            lblDiscountValue.Name = "lblDiscountValue";
            lblDiscountValue.Size = new Size(170, 26);
            lblDiscountValue.TabIndex = 15;
            lblDiscountValue.Text = "Discount Value";
            // 
            // txtDiscountValue
            // 
            txtDiscountValue.BorderRadius = 18;
            txtDiscountValue.CustomizableEdges = customizableEdges7;
            txtDiscountValue.DefaultText = "";
            txtDiscountValue.FillColor = Color.FromArgb(230, 230, 230);
            txtDiscountValue.Font = new Font("Comic Sans MS", 10.5F);
            txtDiscountValue.ForeColor = Color.Black;
            txtDiscountValue.Location = new Point(210, 470);
            txtDiscountValue.Name = "txtDiscountValue";
            txtDiscountValue.PlaceholderForeColor = Color.FromArgb(140, 140, 140);
            txtDiscountValue.PlaceholderText = "";
            txtDiscountValue.SelectedText = "";
            txtDiscountValue.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtDiscountValue.Size = new Size(240, 40);
            txtDiscountValue.TabIndex = 16;
            // 
            // lblStartDate
            // 
            lblStartDate.BackColor = Color.Transparent;
            lblStartDate.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            lblStartDate.ForeColor = Color.White;
            lblStartDate.Location = new Point(28, 534);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(170, 26);
            lblStartDate.TabIndex = 17;
            lblStartDate.Text = "Start Date";
            // 
            // dtpStart
            // 
            dtpStart.Font = new Font("Comic Sans MS", 10F);
            dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.Location = new Point(210, 532);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(240, 26);
            dtpStart.TabIndex = 18;
            // 
            // lblEndDate
            // 
            lblEndDate.BackColor = Color.Transparent;
            lblEndDate.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            lblEndDate.ForeColor = Color.White;
            lblEndDate.Location = new Point(28, 590);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(170, 26);
            lblEndDate.TabIndex = 19;
            lblEndDate.Text = "End Date";
            // 
            // dtpEnd
            // 
            dtpEnd.Font = new Font("Comic Sans MS", 10F);
            dtpEnd.Format = DateTimePickerFormat.Short;
            dtpEnd.Location = new Point(210, 588);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(240, 26);
            dtpEnd.TabIndex = 20;
            // 
            // lblStatus
            // 
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(470, 590);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(70, 26);
            lblStatus.TabIndex = 21;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.BackColor = Color.Transparent;
            cboStatus.BorderRadius = 18;
            cboStatus.CustomizableEdges = customizableEdges9;
            cboStatus.DrawMode = DrawMode.OwnerDrawFixed;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FocusedColor = Color.Empty;
            cboStatus.Font = new Font("Comic Sans MS", 10.5F);
            cboStatus.ForeColor = Color.Black;
            cboStatus.ItemHeight = 30;
            cboStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cboStatus.Location = new Point(540, 584);
            cboStatus.Name = "cboStatus";
            cboStatus.ShadowDecoration.CustomizableEdges = customizableEdges10;
            cboStatus.Size = new Size(148, 36);
            cboStatus.TabIndex = 22;
            // 
            // btnSave
            // 
            btnSave.BorderRadius = 18;
            btnSave.Cursor = Cursors.Hand;
            btnSave.CustomizableEdges = customizableEdges11;
            btnSave.FillColor = Color.FromArgb(140, 90, 255);
            btnSave.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(545, 692);
            btnSave.Name = "btnSave";
            btnSave.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnSave.Size = new Size(140, 44);
            btnSave.TabIndex = 24;
            btnSave.Text = "Add";
            // 
            // btnCancel
            // 
            btnCancel.BorderRadius = 18;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.CustomizableEdges = customizableEdges13;
            btnCancel.FillColor = Color.FromArgb(35, 20, 65);
            btnCancel.Font = new Font("Comic Sans MS", 10.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(390, 692);
            btnCancel.Name = "btnCancel";
            btnCancel.ShadowDecoration.CustomizableEdges = customizableEdges14;
            btnCancel.Size = new Size(140, 44);
            btnCancel.TabIndex = 23;
            btnCancel.Text = "Cancel";
            // 
            // AddEditServiceEventDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 10, 35);
            ClientSize = new Size(720, 770);
            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblCategory);
            Controls.Add(rdoService);
            Controls.Add(rdoEvent);
            Controls.Add(lblBasePrice);
            Controls.Add(txtBasePrice);
            Controls.Add(lblEventDate);
            Controls.Add(dtpEventDate);
            Controls.Add(lblPromoHeader);
            Controls.Add(pnlLine);
            Controls.Add(chkPromo);
            Controls.Add(lblDiscountType);
            Controls.Add(cboDiscountType);
            Controls.Add(lblDiscountValue);
            Controls.Add(txtDiscountValue);
            Controls.Add(lblStartDate);
            Controls.Add(dtpStart);
            Controls.Add(lblEndDate);
            Controls.Add(dtpEnd);
            Controls.Add(lblStatus);
            Controls.Add(cboStatus);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddEditServiceEventDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add/Edit Service Event";
            ResumeLayout(false);
        }

        #endregion
    }
}