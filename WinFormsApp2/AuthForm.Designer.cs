using System.Windows.Forms; // Added to fix SuspendLayout error

namespace PMSapp
{
    partial class AuthForm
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

        private void InitializeComponent()
        {
            panelLogin = new Panel();
            label1 = new Label();
            linkToRegister = new LinkLabel();
            lblNoAccount = new Label();
            btnLogin = new Button();
            txtLoginPassword = new TextBox();
            lblLoginPassword = new Label();
            txtLoginUsername = new TextBox();
            lblLoginUsername = new Label();
            lblLoginTitle = new Label();
            panelRegister = new Panel();
            lblRegisterError = new Label();
            linkToLogin = new LinkLabel();
            lblHaveAccount = new Label();
            btnRegister = new Button();
            txtRegisterConfirm = new TextBox();
            lblRegisterConfirm = new Label();
            txtRegisterPassword = new TextBox();
            lblRegisterPassword = new Label();
            txtRegisterUsername = new TextBox();
            lblRegisterUsername = new Label();
            lblRegisterTitle = new Label();
            panelLogin.SuspendLayout();
            panelRegister.SuspendLayout();
            SuspendLayout();
            // 
            // panelLogin
            // 
            panelLogin.Controls.Add(label1);
            panelLogin.Controls.Add(linkToRegister);
            panelLogin.Controls.Add(lblNoAccount);
            panelLogin.Controls.Add(btnLogin);
            panelLogin.Controls.Add(txtLoginPassword);
            panelLogin.Controls.Add(lblLoginPassword);
            panelLogin.Controls.Add(txtLoginUsername);
            panelLogin.Controls.Add(lblLoginUsername);
            panelLogin.Controls.Add(lblLoginTitle);
            panelLogin.Dock = DockStyle.Fill;
            panelLogin.Location = new Point(0, 0);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(832, 503);
            panelLogin.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(236, 121);
            label1.Name = "label1";
            label1.Size = new Size(360, 20);
            label1.TabIndex = 8;
            label1.Text = "Preventive Maintenance Service Management System";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // linkToRegister
            // 
            linkToRegister.Location = new Point(422, 454);
            linkToRegister.Name = "linkToRegister";
            linkToRegister.Size = new Size(160, 23);
            linkToRegister.TabIndex = 0;
            linkToRegister.TabStop = true;
            linkToRegister.Text = "Click here to register";
            linkToRegister.LinkClicked += linkToRegister_LinkClicked;
            linkToRegister.Click += linkToRegister_Click;
            // 
            // lblNoAccount
            // 
            lblNoAccount.ForeColor = SystemColors.ControlDarkDark;
            lblNoAccount.Location = new Point(251, 454);
            lblNoAccount.Name = "lblNoAccount";
            lblNoAccount.Size = new Size(165, 23);
            lblNoAccount.TabIndex = 1;
            lblNoAccount.Text = "Don’t have an account?";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(379, 389);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 30);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.Click += btnLogin_Click;
            // 
            // txtLoginPassword
            // 
            txtLoginPassword.Location = new Point(298, 338);
            txtLoginPassword.Name = "txtLoginPassword";
            txtLoginPassword.PasswordChar = '●';
            txtLoginPassword.Size = new Size(302, 27);
            txtLoginPassword.TabIndex = 3;
            // 
            // lblLoginPassword
            // 
            lblLoginPassword.Location = new Point(206, 341);
            lblLoginPassword.Name = "lblLoginPassword";
            lblLoginPassword.Size = new Size(86, 23);
            lblLoginPassword.TabIndex = 4;
            lblLoginPassword.Text = "Password:";
            // 
            // txtLoginUsername
            // 
            txtLoginUsername.Location = new Point(298, 293);
            txtLoginUsername.Name = "txtLoginUsername";
            txtLoginUsername.Size = new Size(302, 27);
            txtLoginUsername.TabIndex = 5;
            // 
            // lblLoginUsername
            // 
            lblLoginUsername.Location = new Point(206, 297);
            lblLoginUsername.Name = "lblLoginUsername";
            lblLoginUsername.Size = new Size(86, 23);
            lblLoginUsername.TabIndex = 6;
            lblLoginUsername.Text = "Username:";
            // 
            // lblLoginTitle
            // 
            lblLoginTitle.AutoSize = true;
            lblLoginTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblLoginTitle.Location = new Point(320, 54);
            lblLoginTitle.Name = "lblLoginTitle";
            lblLoginTitle.Size = new Size(184, 41);
            lblLoginTitle.TabIndex = 7;
            lblLoginTitle.Text = "AUTO CARE";
            lblLoginTitle.TextAlign = ContentAlignment.TopCenter;
            lblLoginTitle.Click += lblLoginTitle_Click;
            // 
            // panelRegister
            // 
            panelRegister.Controls.Add(lblRegisterError);
            panelRegister.Controls.Add(linkToLogin);
            panelRegister.Controls.Add(lblHaveAccount);
            panelRegister.Controls.Add(btnRegister);
            panelRegister.Controls.Add(txtRegisterConfirm);
            panelRegister.Controls.Add(lblRegisterConfirm);
            panelRegister.Controls.Add(txtRegisterPassword);
            panelRegister.Controls.Add(lblRegisterPassword);
            panelRegister.Controls.Add(txtRegisterUsername);
            panelRegister.Controls.Add(lblRegisterUsername);
            panelRegister.Controls.Add(lblRegisterTitle);
            panelRegister.Dock = DockStyle.Fill;
            panelRegister.Location = new Point(0, 0);
            panelRegister.Name = "panelRegister";
            panelRegister.Size = new Size(832, 503);
            panelRegister.TabIndex = 1;
            panelRegister.Visible = false;
            // 
            // lblRegisterError
            // 
            lblRegisterError.ForeColor = Color.Red;
            lblRegisterError.Location = new Point(300, 270);
            lblRegisterError.Name = "lblRegisterError";
            lblRegisterError.Size = new Size(200, 23);
            lblRegisterError.TabIndex = 10;
            // 
            // linkToLogin
            // 
            linkToLogin.Location = new Point(410, 320);
            linkToLogin.Name = "linkToLogin";
            linkToLogin.Size = new Size(300, 23);
            linkToLogin.TabIndex = 0;
            linkToLogin.TabStop = true;
            linkToLogin.Text = "Click here to login";
            linkToLogin.Click += linkToLogin_Click;
            // 
            // lblHaveAccount
            // 
            lblHaveAccount.Location = new Point(270, 320);
            lblHaveAccount.Name = "lblHaveAccount";
            lblHaveAccount.Size = new Size(300, 23);
            lblHaveAccount.TabIndex = 1;
            lblHaveAccount.Text = "Already have an account?";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(340, 280);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(75, 23);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Register";
            btnRegister.Click += btnRegister_Click;
            // 
            // txtRegisterConfirm
            // 
            txtRegisterConfirm.Location = new Point(300, 240);
            txtRegisterConfirm.Name = "txtRegisterConfirm";
            txtRegisterConfirm.PasswordChar = '●';
            txtRegisterConfirm.Size = new Size(200, 27);
            txtRegisterConfirm.TabIndex = 3;
            // 
            // lblRegisterConfirm
            // 
            lblRegisterConfirm.Location = new Point(220, 240);
            lblRegisterConfirm.Name = "lblRegisterConfirm";
            lblRegisterConfirm.Size = new Size(100, 23);
            lblRegisterConfirm.TabIndex = 4;
            lblRegisterConfirm.Text = "Confirm:";
            // 
            // txtRegisterPassword
            // 
            txtRegisterPassword.Location = new Point(300, 200);
            txtRegisterPassword.Name = "txtRegisterPassword";
            txtRegisterPassword.PasswordChar = '●';
            txtRegisterPassword.Size = new Size(200, 27);
            txtRegisterPassword.TabIndex = 5;
            // 
            // lblRegisterPassword
            // 
            lblRegisterPassword.Location = new Point(220, 200);
            lblRegisterPassword.Name = "lblRegisterPassword";
            lblRegisterPassword.Size = new Size(100, 23);
            lblRegisterPassword.TabIndex = 6;
            lblRegisterPassword.Text = "Password:";
            // 
            // txtRegisterUsername
            // 
            txtRegisterUsername.Location = new Point(300, 160);
            txtRegisterUsername.Name = "txtRegisterUsername";
            txtRegisterUsername.Size = new Size(200, 27);
            txtRegisterUsername.TabIndex = 7;
            // 
            // lblRegisterUsername
            // 
            lblRegisterUsername.Location = new Point(220, 160);
            lblRegisterUsername.Name = "lblRegisterUsername";
            lblRegisterUsername.Size = new Size(100, 23);
            lblRegisterUsername.TabIndex = 8;
            lblRegisterUsername.Text = "Username:";
            // 
            // lblRegisterTitle
            // 
            lblRegisterTitle.AutoSize = true;
            lblRegisterTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRegisterTitle.Location = new Point(320, 80);
            lblRegisterTitle.Name = "lblRegisterTitle";
            lblRegisterTitle.Size = new Size(156, 41);
            lblRegisterTitle.TabIndex = 9;
            lblRegisterTitle.Text = "REGISTER";
            // 
            // AuthForm
            // 
            ClientSize = new Size(832, 503);
            Controls.Add(panelLogin);
            Controls.Add(panelRegister);
            Name = "AuthForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PMSapp - Login/Register";
            Load += AuthForm_Load;
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            panelRegister.ResumeLayout(false);
            panelRegister.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelLogin;
        private System.Windows.Forms.Label lblLoginTitle;
        private System.Windows.Forms.Label lblNoAccount;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.TextBox txtLoginPassword;
        private System.Windows.Forms.Label lblLoginPassword;
        private System.Windows.Forms.TextBox txtLoginUsername;
        private System.Windows.Forms.Label lblLoginUsername;
        private System.Windows.Forms.LinkLabel linkToRegister;
        private System.Windows.Forms.Panel panelRegister;
        private System.Windows.Forms.Label lblRegisterTitle;
        private System.Windows.Forms.Label lblRegisterConfirm;
        private System.Windows.Forms.TextBox txtRegisterPassword;
        private System.Windows.Forms.Label lblRegisterPassword;
        private System.Windows.Forms.TextBox txtRegisterUsername;
        private System.Windows.Forms.Label lblRegisterUsername;
        private System.Windows.Forms.LinkLabel linkToLogin;
        private System.Windows.Forms.Label lblHaveAccount;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.TextBox txtRegisterConfirm;
        private System.Windows.Forms.Label lblRegisterError;
        private Label label1;
    }
}