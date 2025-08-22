using System;
using System.Windows.Forms;

namespace VisitorManagementSystem.UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabControlLogin;
        private TabPage tabAdmin;
        private TabPage tabSecretary;
        private TextBox txtAdminUsername;
        private TextBox txtAdminPassword;
        private TextBox txtSecretaryUsername;
        private TextBox txtSecretaryPassword;
        private Button btnLoginAdmin;
        private Button btnLoginSecretary;
        private Button btnVisitorKiosk;
        private Label lblAdminUsername;
        private Label lblAdminPassword;
        private Label lblSecretaryUsername;
        private Label lblSecretaryPassword;
        private Label lblTitle;
        private Label lblSubtitle;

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
            tabControlLogin = new TabControl();
            tabAdmin = new TabPage();
            lblAdminUsername = new Label();
            txtAdminUsername = new TextBox();
            lblAdminPassword = new Label();
            txtAdminPassword = new TextBox();
            btnLoginAdmin = new Button();
            tabSecretary = new TabPage();
            lblSecretaryUsername = new Label();
            txtSecretaryUsername = new TextBox();
            lblSecretaryPassword = new Label();
            txtSecretaryPassword = new TextBox();
            btnLoginSecretary = new Button();
            btnVisitorKiosk = new Button();
            lblTitle = new Label();
            lblSubtitle = new Label();
            tabControlLogin.SuspendLayout();
            tabAdmin.SuspendLayout();
            tabSecretary.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlLogin
            // 
            tabControlLogin.Controls.Add(tabAdmin);
            tabControlLogin.Controls.Add(tabSecretary);
            tabControlLogin.Location = new Point(20, 90);
            tabControlLogin.Name = "tabControlLogin";
            tabControlLogin.SelectedIndex = 0;
            tabControlLogin.Size = new Size(1022, 474);
            tabControlLogin.TabIndex = 2;
            // 
            // tabAdmin
            // 
            tabAdmin.Controls.Add(lblAdminUsername);
            tabAdmin.Controls.Add(txtAdminUsername);
            tabAdmin.Controls.Add(lblAdminPassword);
            tabAdmin.Controls.Add(txtAdminPassword);
            tabAdmin.Controls.Add(btnLoginAdmin);
            tabAdmin.Location = new Point(8, 46);
            tabAdmin.Name = "tabAdmin";
            tabAdmin.Size = new Size(1006, 420);
            tabAdmin.TabIndex = 0;
            tabAdmin.Text = "Admin";
            // 
            // lblAdminUsername
            // 
            lblAdminUsername.AutoSize = true;
            lblAdminUsername.Location = new Point(391, 100);
            lblAdminUsername.Name = "lblAdminUsername";
            lblAdminUsername.Size = new Size(121, 32);
            lblAdminUsername.TabIndex = 0;
            lblAdminUsername.Text = "Username";
            // 
            // txtAdminUsername
            // 
            txtAdminUsername.Location = new Point(391, 135);
            txtAdminUsername.Name = "txtAdminUsername";
            txtAdminUsername.Size = new Size(300, 39);
            txtAdminUsername.TabIndex = 1;
            // 
            // lblAdminPassword
            // 
            lblAdminPassword.AutoSize = true;
            lblAdminPassword.Location = new Point(391, 204);
            lblAdminPassword.Name = "lblAdminPassword";
            lblAdminPassword.Size = new Size(111, 32);
            lblAdminPassword.TabIndex = 2;
            lblAdminPassword.Text = "Password";
            // 
            // txtAdminPassword
            // 
            txtAdminPassword.Location = new Point(391, 239);
            txtAdminPassword.Name = "txtAdminPassword";
            txtAdminPassword.PasswordChar = '*';
            txtAdminPassword.Size = new Size(300, 39);
            txtAdminPassword.TabIndex = 3;
            // 
            // btnLoginAdmin
            // 
            btnLoginAdmin.Location = new Point(391, 325);
            btnLoginAdmin.Name = "btnLoginAdmin";
            btnLoginAdmin.Size = new Size(300, 68);
            btnLoginAdmin.TabIndex = 4;
            btnLoginAdmin.Text = "Sign in as Admin";
            btnLoginAdmin.Click += btnLoginAdmin_Click;
            // 
            // tabSecretary
            // 
            tabSecretary.Controls.Add(lblSecretaryUsername);
            tabSecretary.Controls.Add(txtSecretaryUsername);
            tabSecretary.Controls.Add(lblSecretaryPassword);
            tabSecretary.Controls.Add(txtSecretaryPassword);
            tabSecretary.Controls.Add(btnLoginSecretary);
            tabSecretary.Location = new Point(8, 46);
            tabSecretary.Name = "tabSecretary";
            tabSecretary.Size = new Size(1006, 420);
            tabSecretary.TabIndex = 1;
            tabSecretary.Text = "Secretary";
            // 
            // lblSecretaryUsername
            // 
            lblSecretaryUsername.AutoSize = true;
            lblSecretaryUsername.Location = new Point(364, 115);
            lblSecretaryUsername.Name = "lblSecretaryUsername";
            lblSecretaryUsername.Size = new Size(121, 32);
            lblSecretaryUsername.TabIndex = 0;
            lblSecretaryUsername.Text = "Username";
            // 
            // txtSecretaryUsername
            // 
            txtSecretaryUsername.Location = new Point(375, 150);
            txtSecretaryUsername.Name = "txtSecretaryUsername";
            txtSecretaryUsername.Size = new Size(300, 39);
            txtSecretaryUsername.TabIndex = 1;
            // 
            // lblSecretaryPassword
            // 
            lblSecretaryPassword.AutoSize = true;
            lblSecretaryPassword.Location = new Point(375, 226);
            lblSecretaryPassword.Name = "lblSecretaryPassword";
            lblSecretaryPassword.Size = new Size(111, 32);
            lblSecretaryPassword.TabIndex = 2;
            lblSecretaryPassword.Text = "Password";
            // 
            // txtSecretaryPassword
            // 
            txtSecretaryPassword.Location = new Point(375, 261);
            txtSecretaryPassword.Name = "txtSecretaryPassword";
            txtSecretaryPassword.PasswordChar = '*';
            txtSecretaryPassword.Size = new Size(300, 39);
            txtSecretaryPassword.TabIndex = 3;
            // 
            // btnLoginSecretary
            // 
            btnLoginSecretary.Location = new Point(364, 336);
            btnLoginSecretary.Name = "btnLoginSecretary";
            btnLoginSecretary.Size = new Size(300, 64);
            btnLoginSecretary.TabIndex = 4;
            btnLoginSecretary.Text = "Sign in as Secretary";
            btnLoginSecretary.Click += btnLoginSecretary_Click;
            // 
            // btnVisitorKiosk
            // 
            btnVisitorKiosk.Location = new Point(392, 605);
            btnVisitorKiosk.Name = "btnVisitorKiosk";
            btnVisitorKiosk.Size = new Size(360, 84);
            btnVisitorKiosk.TabIndex = 3;
            btnVisitorKiosk.Text = "Access Visitor Kiosk";
            btnVisitorKiosk.Click += btnVisitorKiosk_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(303, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(593, 59);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Visitor Management System";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = SystemColors.GrayText;
            lblSubtitle.Location = new Point(348, 73);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(452, 32);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Secure access control and visitor tracking";
            // 
            // LoginForm
            // 
            ClientSize = new Size(2457, 795);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(tabControlLogin);
            Controls.Add(btnVisitorKiosk);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Visitor Management System";
            tabControlLogin.ResumeLayout(false);
            tabAdmin.ResumeLayout(false);
            tabAdmin.PerformLayout();
            tabSecretary.ResumeLayout(false);
            tabSecretary.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
