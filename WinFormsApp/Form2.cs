using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace VisitorManagementSystem.UI
{
    public partial class Form2 : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["VisitorDB"].ConnectionString;

        public Form2()
        {
            InitializeComponent();
            LoadSampleData();
            cboFilter.SelectedIndexChanged += (_, __) => ApplyFilter();
            btnSearch.Click += btnSearch_Click;
            btnRefresh.Click += btnRefresh_Click;
        }

        public Form2(IContainer components, Panel sidebar, Panel topbar, Panel content, Button btnSearch, Button btnRefresh, TextBox txtSearch, ComboBox cboFilter, DataGridView dgvRecent, Label lblRecentTitle, Panel cardVisitors, Panel cardVisitsToday, Panel cardActiveUsers, Label lblCardVisitorsValue, Label lblCardVisitsTodayValue, Label lblCardActiveUsersValue, Label lblTitle)
        {
            this.components = components;
            this.sidebar = sidebar;
            this.topbar = topbar;
            this.content = content;
            this.btnSearch = btnSearch;
            this.btnRefresh = btnRefresh;
            this.txtSearch = txtSearch;
            this.cboFilter = cboFilter;
            this.dgvRecent = dgvRecent;
            this.lblRecentTitle = lblRecentTitle;
            this.cardVisitors = cardVisitors;
            this.cardVisitsToday = cardVisitsToday;
            this.cardActiveUsers = cardActiveUsers;
            this.lblCardVisitorsValue = lblCardVisitorsValue;
            this.lblCardVisitsTodayValue = lblCardVisitsTodayValue;
            this.lblCardActiveUsersValue = lblCardActiveUsersValue;
            this.lblTitle = lblTitle;
        }

        private void LoadSampleData()
        {
            lblCardVisitorsValue.Text = "1,254";
            lblCardVisitsTodayValue.Text = "38";
            lblCardActiveUsersValue.Text = "5";

            var table = new DataTable();
            table.Columns.Add("VisitId");
            table.Columns.Add("Visitor");
            table.Columns.Add("Purpose");
            table.Columns.Add("Sign-In");
            table.Columns.Add("Sign-Out");
            table.Columns.Add("Status");
            table.Rows.Add("VS-1001", "Jane Doe", "Meeting", DateTime.Today.AddHours(9), DBNull.Value, "Signed In");
            table.Rows.Add("VS-1002", "John Smith", "Delivery", DateTime.Today.AddHours(10.5), DateTime.Today.AddHours(11.0), "Completed");
            table.Rows.Add("VS-1003", "A. Patel", "Interview", DateTime.Today.AddHours(12), DBNull.Value, "Signed In");
            table.Rows.Add("VS-1004", "C. Kim", "Maintenance", DateTime.Today.AddDays(-1).AddHours(15), DateTime.Today.AddDays(-1).AddHours(16), "Completed");
            dgvRecent.DataSource = table;
        }

        private void ApplyFilter()
        {
            string filter = cboFilter.SelectedItem?.ToString() ?? "All";
            DataView view = null!;
            if (dgvRecent.DataSource is DataTable dt)
            {
                view = new DataView(dt);
            }
            else if (dgvRecent.DataSource is DataView dv)
            {
                view = dv;
            }
            else
            {
                return;
            }

            if (filter == "Today")
            {
                view.RowFilter = $"CONVERT([Sign-In], 'System.String') LIKE '{DateTime.Today:MM/dd/yyyy}%'";
            }
            else if (filter == "This Week")
            {
                // You can implement an actual date range filter here
                view.RowFilter = "";
            }
            else if (filter == "Pending Sign-out")
            {
                view.RowFilter = "[Sign-Out] IS NULL OR [Sign-Out] = ''";
            }
            else
            {
                view.RowFilter = "";
            }

            dgvRecent.DataSource = view;
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string q = txtSearch.Text.Trim();
            DataView dv = null!;
            if (string.IsNullOrEmpty(q))
                return;

            if (dgvRecent.DataSource is DataView v)
                dv = v;
            else if (dgvRecent.DataSource is DataTable dt)
                dv = new DataView(dt);
            else
                return;

            dv.RowFilter = $"Visitor LIKE '%{q.Replace("'", "''")}%' OR Purpose LIKE '%{q.Replace("'", "''")}%'";
            dgvRecent.DataSource = dv;
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadSampleData();
        }
    }
}
