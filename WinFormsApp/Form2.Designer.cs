namespace VisitorManagementSystem.UI
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Panel topbar;
        private System.Windows.Forms.Panel content;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboFilter;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.Panel cardVisitors;
        private System.Windows.Forms.Panel cardVisitsToday;
        private System.Windows.Forms.Panel cardActiveUsers;
        private System.Windows.Forms.Label lblCardVisitorsValue;
        private System.Windows.Forms.Label lblCardVisitsTodayValue;
        private System.Windows.Forms.Label lblCardActiveUsersValue;
        private System.Windows.Forms.Label lblTitle;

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
            sidebar = new Panel();
            topbar = new Panel();
            lblTitle = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            content = new Panel();
            cardVisitors = new Panel();
            lblVisitorsTitle = new Label();
            lblCardVisitorsValue = new Label();
            cardVisitsToday = new Panel();
            lblVisitsTodayTitle = new Label();
            lblCardVisitsTodayValue = new Label();
            dgvRecent = new DataGridView();
            cardActiveUsers = new Panel();
            lblActiveUsersTitle = new Label();
            lblCardActiveUsersValue = new Label();
            lblRecentTitle = new Label();
            cboFilter = new ComboBox();
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            topbar.SuspendLayout();
            content.SuspendLayout();
            cardVisitors.SuspendLayout();
            cardVisitsToday.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).BeginInit();
            cardActiveUsers.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.BackColor = Color.FromArgb(245, 246, 250);
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(240, 800);
            sidebar.TabIndex = 2;
            // 
            // topbar
            // 
            topbar.BackColor = Color.WhiteSmoke;
            topbar.Controls.Add(lblTitle);
            topbar.Controls.Add(txtSearch);
            topbar.Controls.Add(btnSearch);
            topbar.Controls.Add(btnRefresh);
            topbar.Dock = DockStyle.Top;
            topbar.Location = new Point(240, 0);
            topbar.Name = "topbar";
            topbar.Size = new Size(1040, 70);
            topbar.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(16, 0, 0, 0);
            lblTitle.Size = new Size(350, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Dashboard";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Location = new Point(1490, 20);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(260, 39);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Location = new Point(1760, 16);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(90, 23);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(1655, 16);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 23);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            // 
            // content
            // 
            content.BackColor = Color.White;
            content.Controls.Add(panel2);
            content.Controls.Add(panel1);
            content.Controls.Add(cardVisitors);
            content.Controls.Add(cardVisitsToday);
            content.Controls.Add(dgvRecent);
            content.Controls.Add(cardActiveUsers);
            content.Controls.Add(lblRecentTitle);
            content.Controls.Add(cboFilter);
            content.Dock = DockStyle.Fill;
            content.Location = new Point(240, 70);
            content.Name = "content";
            content.Size = new Size(1040, 730);
            content.TabIndex = 0;
            // 
            // cardVisitors
            // 
            cardVisitors.BackColor = Color.WhiteSmoke;
            cardVisitors.BorderStyle = BorderStyle.FixedSingle;
            cardVisitors.Controls.Add(lblVisitorsTitle);
            cardVisitors.Controls.Add(lblCardVisitorsValue);
            cardVisitors.Location = new Point(20, 20);
            cardVisitors.Name = "cardVisitors";
            cardVisitors.Size = new Size(320, 120);
            cardVisitors.TabIndex = 0;
            // 
            // lblVisitorsTitle
            // 
            lblVisitorsTitle.AutoSize = true;
            lblVisitorsTitle.Font = new Font("Segoe UI", 10F);
            lblVisitorsTitle.Location = new Point(16, 12);
            lblVisitorsTitle.Name = "lblVisitorsTitle";
            lblVisitorsTitle.Size = new Size(168, 37);
            lblVisitorsTitle.TabIndex = 0;
            lblVisitorsTitle.Text = "Total Visitors";
            // 
            // lblCardVisitorsValue
            // 
            lblCardVisitorsValue.AutoSize = true;
            lblCardVisitorsValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCardVisitorsValue.Location = new Point(14, 50);
            lblCardVisitorsValue.Name = "lblCardVisitorsValue";
            lblCardVisitorsValue.Size = new Size(61, 72);
            lblCardVisitorsValue.TabIndex = 1;
            lblCardVisitorsValue.Text = "0";
            // 
            // cardVisitsToday
            // 
            cardVisitsToday.BackColor = Color.WhiteSmoke;
            cardVisitsToday.BorderStyle = BorderStyle.FixedSingle;
            cardVisitsToday.Controls.Add(lblVisitsTodayTitle);
            cardVisitsToday.Controls.Add(lblCardVisitsTodayValue);
            cardVisitsToday.Location = new Point(360, 20);
            cardVisitsToday.Name = "cardVisitsToday";
            cardVisitsToday.Size = new Size(320, 120);
            cardVisitsToday.TabIndex = 1;
            // 
            // lblVisitsTodayTitle
            // 
            lblVisitsTodayTitle.AutoSize = true;
            lblVisitsTodayTitle.Font = new Font("Segoe UI", 10F);
            lblVisitsTodayTitle.Location = new Point(16, 12);
            lblVisitsTodayTitle.Name = "lblVisitsTodayTitle";
            lblVisitsTodayTitle.Size = new Size(156, 37);
            lblVisitsTodayTitle.TabIndex = 0;
            lblVisitsTodayTitle.Text = "Visits Today";
            // 
            // lblCardVisitsTodayValue
            // 
            lblCardVisitsTodayValue.AutoSize = true;
            lblCardVisitsTodayValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCardVisitsTodayValue.Location = new Point(14, 50);
            lblCardVisitsTodayValue.Name = "lblCardVisitsTodayValue";
            lblCardVisitsTodayValue.Size = new Size(61, 72);
            lblCardVisitsTodayValue.TabIndex = 1;
            lblCardVisitsTodayValue.Text = "0";
            // 
            // dgvRecent
            // 
            dgvRecent.AllowUserToAddRows = false;
            dgvRecent.AllowUserToDeleteRows = false;
            dgvRecent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecent.ColumnHeadersHeight = 46;
            dgvRecent.Location = new Point(393, 177);
            dgvRecent.Name = "dgvRecent";
            dgvRecent.ReadOnly = true;
            dgvRecent.RowHeadersWidth = 82;
            dgvRecent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecent.Size = new Size(612, 553);
            dgvRecent.TabIndex = 5;
            // 
            // cardActiveUsers
            // 
            cardActiveUsers.BackColor = Color.WhiteSmoke;
            cardActiveUsers.BorderStyle = BorderStyle.FixedSingle;
            cardActiveUsers.Controls.Add(lblActiveUsersTitle);
            cardActiveUsers.Controls.Add(lblCardActiveUsersValue);
            cardActiveUsers.Location = new Point(700, 20);
            cardActiveUsers.Name = "cardActiveUsers";
            cardActiveUsers.Size = new Size(320, 120);
            cardActiveUsers.TabIndex = 2;
            // 
            // lblActiveUsersTitle
            // 
            lblActiveUsersTitle.AutoSize = true;
            lblActiveUsersTitle.Font = new Font("Segoe UI", 10F);
            lblActiveUsersTitle.Location = new Point(16, 12);
            lblActiveUsersTitle.Name = "lblActiveUsersTitle";
            lblActiveUsersTitle.Size = new Size(160, 37);
            lblActiveUsersTitle.TabIndex = 0;
            lblActiveUsersTitle.Text = "Active Users";
            // 
            // lblCardActiveUsersValue
            // 
            lblCardActiveUsersValue.AutoSize = true;
            lblCardActiveUsersValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCardActiveUsersValue.Location = new Point(14, 50);
            lblCardActiveUsersValue.Name = "lblCardActiveUsersValue";
            lblCardActiveUsersValue.Size = new Size(61, 72);
            lblCardActiveUsersValue.TabIndex = 1;
            lblCardActiveUsersValue.Text = "0";
            // 
            // lblRecentTitle
            // 
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecentTitle.Location = new Point(20, 160);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(197, 41);
            lblRecentTitle.TabIndex = 3;
            lblRecentTitle.Text = "Recent Visits";
            // 
            // cboFilter
            // 
            cboFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilter.Items.AddRange(new object[] { "All", "Today", "This Week", "Pending Sign-out" });
            cboFilter.Location = new Point(25, 218);
            cboFilter.Name = "cboFilter";
            cboFilter.Size = new Size(325, 40);
            cboFilter.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(25, 297);
            panel1.Name = "panel1";
            panel1.Size = new Size(315, 65);
            panel1.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(16, 12);
            label1.Name = "label1";
            label1.Size = new Size(226, 37);
            label1.TabIndex = 0;
            label1.Text = "secreatarys logins";
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Location = new Point(25, 392);
            panel2.Name = "panel2";
            panel2.Size = new Size(315, 176);
            panel2.TabIndex = 7;
            // 
            // Form2
            // 
            ClientSize = new Size(1280, 800);
            Controls.Add(content);
            Controls.Add(topbar);
            Controls.Add(sidebar);
            MinimumSize = new Size(1100, 700);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard - Visitor Management System";
            topbar.ResumeLayout(false);
            topbar.PerformLayout();
            content.ResumeLayout(false);
            content.PerformLayout();
            cardVisitors.ResumeLayout(false);
            cardVisitors.PerformLayout();
            cardVisitsToday.ResumeLayout(false);
            cardVisitsToday.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).EndInit();
            cardActiveUsers.ResumeLayout(false);
            cardActiveUsers.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }
        private Label lblVisitorsTitle;
        private Label lblVisitsTodayTitle;
        private Label lblActiveUsersTitle;
        private Panel panel2;
        private Panel panel1;
        private Label label1;
    }
}
