using System.Xml.Linq;
using static Guna.UI2.WinForms.Suite.Descriptions;
using static System.Net.Mime.MediaTypeNames;

namespace ChurchMS1.Views
{
    partial class LoginForm
    {

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panelLeft = new Guna.UI2.WinForms.Guna2Panel();
            pictureBoxLeft = new PictureBox();
            btnClose = new Guna.UI2.WinForms.Guna2Button();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pictureBoxIcon = new PictureBox();
            lblUser = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblPass = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            lnkForgotPassword = new LinkLabel();
            btnTogglePassword = new Guna.UI2.WinForms.Guna2Button();
            btnLogin = new Guna.UI2.WinForms.Guna2Button();
            lblCaptcha = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtCaptcha = new Guna.UI2.WinForms.Guna2TextBox();
            btnRefreshCaptcha = new Guna.UI2.WinForms.Guna2Button();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLeft).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxIcon).BeginInit();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(pictureBoxLeft);
            panelLeft.CustomizableEdges = customizableEdges1;
            panelLeft.Dock = DockStyle.Left;
            panelLeft.FillColor = Color.FromArgb(20, 10, 40);
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.ShadowDecoration.CustomizableEdges = customizableEdges2;
            panelLeft.Size = new Size(160, 340);
            panelLeft.TabIndex = 0;
            // 
            // pictureBoxLeft
            // 
            pictureBoxLeft.BackColor = Color.Transparent;
            pictureBoxLeft.Image = Properties.Resources.Logo;
            pictureBoxLeft.Location = new Point(35, 95);
            pictureBoxLeft.Name = "pictureBoxLeft";
            pictureBoxLeft.Size = new Size(90, 80);
            pictureBoxLeft.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLeft.TabIndex = 0;
            pictureBoxLeft.TabStop = false;
            // 
            // btnClose
            // 
            btnClose.CustomizableEdges = customizableEdges3;
            btnClose.FillColor = Color.Transparent;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnClose.ForeColor = Color.Gray;
            btnClose.Location = new Point(430, 5);
            btnClose.Name = "btnClose";
            btnClose.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnClose.Size = new Size(30, 30);
            btnClose.TabIndex = 1;
            btnClose.Text = "X";
            btnClose.Click += btnClose_Click;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(20, 10, 40);
            lblTitle.Location = new Point(227, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(174, 29);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Holy Spirit Church";
            lblTitle.Click += lblTitle_Click;
            // 
            // pictureBoxIcon
            // 
            pictureBoxIcon.Image = Properties.Resources.Logo;
            pictureBoxIcon.Location = new Point(290, 48);
            pictureBoxIcon.Name = "pictureBoxIcon";
            pictureBoxIcon.Size = new Size(40, 40);
            pictureBoxIcon.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxIcon.TabIndex = 3;
            pictureBoxIcon.TabStop = false;
            // 
            // lblUser
            // 
            lblUser.BackColor = Color.Transparent;
            lblUser.Font = new System.Drawing.Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUser.ForeColor = Color.FromArgb(20, 10, 40);
            lblUser.Location = new Point(207, 91);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(60, 19);
            lblUser.TabIndex = 4;
            lblUser.Text = "UserName";
            // 
            // lblPass
            // 
            lblPass.BackColor = Color.Transparent;
            lblPass.Font = new System.Drawing.Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPass.ForeColor = Color.FromArgb(20, 10, 40);
            lblPass.Location = new Point(207, 150);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(53, 19);
            lblPass.TabIndex = 5;
            lblPass.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.BorderRadius = 6;
            txtUsername.CustomizableEdges = customizableEdges5;
            txtUsername.DefaultText = "";
            txtUsername.Font = new System.Drawing.Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.Black;
            txtUsername.Location = new Point(207, 114);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "";
            txtUsername.SelectedText = "";
            txtUsername.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtUsername.Size = new Size(200, 34);
            txtUsername.TabIndex = 6;
            txtUsername.TextChanged += txtUsername_TextChanged_1;
            // 
            // txtPassword
            // 
            txtPassword.BorderRadius = 6;
            txtPassword.CustomizableEdges = customizableEdges7;
            txtPassword.DefaultText = "";
            txtPassword.Font = new System.Drawing.Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(207, 172);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "";
            txtPassword.SelectedText = "";
            txtPassword.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtPassword.Size = new Size(200, 34);
            txtPassword.TabIndex = 7;
            // 
            // lnkForgotPassword
            // 
            lnkForgotPassword.ActiveLinkColor = Color.Red;
            lnkForgotPassword.AutoSize = true;
            lnkForgotPassword.BackColor = Color.Transparent;
            lnkForgotPassword.Cursor = Cursors.Hand;
            lnkForgotPassword.Font = new System.Drawing.Font("Segoe UI", 7.75F);
            lnkForgotPassword.LinkBehavior = LinkBehavior.NeverUnderline;
            lnkForgotPassword.Location = new Point(301, 209);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.Size = new Size(100, 13);
            lnkForgotPassword.TabIndex = 99;
            lnkForgotPassword.TabStop = true;
            lnkForgotPassword.Text = "Forgot password?";
            // 
            // btnTogglePassword
            // 
            btnTogglePassword.BorderRadius = 6;
            btnTogglePassword.Cursor = Cursors.Hand;
            btnTogglePassword.CustomizableEdges = customizableEdges9;
            btnTogglePassword.FillColor = Color.Transparent;
            btnTogglePassword.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTogglePassword.ForeColor = Color.Gray;
            btnTogglePassword.Location = new Point(369, 177);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnTogglePassword.Size = new Size(37, 24);
            btnTogglePassword.TabIndex = 9;
            btnTogglePassword.Text = "👁";
            btnTogglePassword.Click += btnTogglePassword_Click;
            // 
            // btnLogin
            // 
            btnLogin.BorderRadius = 12;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.CustomizableEdges = customizableEdges11;
            btnLogin.FillColor = Color.FromArgb(20, 10, 40);
            btnLogin.Font = new System.Drawing.Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(247, 292);
            btnLogin.Name = "btnLogin";
            btnLogin.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnLogin.Size = new Size(120, 35);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "Login";
            btnLogin.Click += btnLogin_Click;
            // 
            // lblCaptcha
            // 
            lblCaptcha.BackColor = Color.Transparent;
            lblCaptcha.Font = new System.Drawing.Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCaptcha.ForeColor = Color.FromArgb(20, 10, 40);
            lblCaptcha.Location = new Point(207, 222);
            lblCaptcha.Name = "lblCaptcha";
            lblCaptcha.Size = new Size(64, 19);
            lblCaptcha.TabIndex = 10;
            lblCaptcha.Text = "Captcha: --";
            // 
            // txtCaptcha
            // 
            txtCaptcha.BorderRadius = 6;
            txtCaptcha.CustomizableEdges = customizableEdges13;
            txtCaptcha.DefaultText = "";
            txtCaptcha.Font = new System.Drawing.Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCaptcha.ForeColor = Color.Black;
            txtCaptcha.Location = new Point(207, 244);
            txtCaptcha.Name = "txtCaptcha";
            txtCaptcha.PlaceholderText = "Answer";
            txtCaptcha.SelectedText = "";
            txtCaptcha.ShadowDecoration.CustomizableEdges = customizableEdges14;
            txtCaptcha.Size = new Size(200, 34);
            txtCaptcha.TabIndex = 8;
            // 
            // btnRefreshCaptcha
            // 
            btnRefreshCaptcha.BorderRadius = 6;
            btnRefreshCaptcha.Cursor = Cursors.Hand;
            btnRefreshCaptcha.CustomizableEdges = customizableEdges15;
            btnRefreshCaptcha.FillColor = Color.Transparent;
            btnRefreshCaptcha.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefreshCaptcha.ForeColor = Color.Gray;
            btnRefreshCaptcha.Location = new Point(369, 249);
            btnRefreshCaptcha.Name = "btnRefreshCaptcha";
            btnRefreshCaptcha.ShadowDecoration.CustomizableEdges = customizableEdges16;
            btnRefreshCaptcha.Size = new Size(37, 24);
            btnRefreshCaptcha.TabIndex = 11;
            btnRefreshCaptcha.Text = "↻";
            btnRefreshCaptcha.Click += btnRefreshCaptcha_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(470, 340);
            Controls.Add(panelLeft);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Controls.Add(pictureBoxIcon);
            Controls.Add(lblUser);
            Controls.Add(lblPass);
            Controls.Add(txtUsername);
            Controls.Add(btnTogglePassword);
            Controls.Add(lblCaptcha);
            Controls.Add(txtCaptcha);
            Controls.Add(btnRefreshCaptcha);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(lnkForgotPassword);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += LoginForm_Load;
            panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxLeft).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panelLeft;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
        private System.Windows.Forms.PictureBox pictureBoxIcon;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblUser;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPass;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private System.Windows.Forms.LinkLabel lnkForgotPassword;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
        private Guna.UI2.WinForms.Guna2Button btnTogglePassword;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCaptcha;
        private Guna.UI2.WinForms.Guna2TextBox txtCaptcha;
        private Guna.UI2.WinForms.Guna2Button btnRefreshCaptcha;
        private PictureBox pictureBoxLeft;
    }
}
