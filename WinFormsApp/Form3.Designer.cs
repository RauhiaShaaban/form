namespace WinFormsApp
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cardVisitors = new Panel();
            lblVisitorsTitle = new Label();
            lblCardVisitorsValue = new Label();
            cardVisitsToday = new Panel();
            lblVisitsTodayTitle = new Label();
            lblCardVisitsTodayValue = new Label();
            dgvRecent = new DataGridView();
            panel1 = new Panel();
            panel4 = new Panel();
            label3 = new Label();
            panel3 = new Panel();
            label2 = new Label();
            label1 = new Label();
            label4 = new Label();
            panel2 = new Panel();
            cardVisitors.SuspendLayout();
            cardVisitsToday.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // cardVisitors
            // 
            cardVisitors.BackColor = Color.WhiteSmoke;
            cardVisitors.BorderStyle = BorderStyle.FixedSingle;
            cardVisitors.Controls.Add(lblVisitorsTitle);
            cardVisitors.Controls.Add(lblCardVisitorsValue);
            cardVisitors.Location = new Point(12, 12);
            cardVisitors.Name = "cardVisitors";
            cardVisitors.Size = new Size(314, 139);
            cardVisitors.TabIndex = 1;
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
            cardVisitsToday.Location = new Point(409, 15);
            cardVisitsToday.Name = "cardVisitsToday";
            cardVisitsToday.Size = new Size(320, 120);
            cardVisitsToday.TabIndex = 2;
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
            dgvRecent.Location = new Point(29, 243);
            dgvRecent.Name = "dgvRecent";
            dgvRecent.ReadOnly = true;
            dgvRecent.RowHeadersWidth = 82;
            dgvRecent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecent.Size = new Size(1393, 575);
            dgvRecent.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(1031, 49);
            panel1.Name = "panel1";
            panel1.Size = new Size(391, 188);
            panel1.TabIndex = 7;
            // 
            // panel4
            // 
            panel4.BackColor = Color.WhiteSmoke;
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Location = new Point(137, 57);
            panel4.Name = "panel4";
            panel4.Size = new Size(249, 44);
            panel4.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(11, 64);
            label3.Name = "label3";
            label3.Size = new Size(92, 37);
            label3.TabIndex = 10;
            label3.Text = "Phone";
            // 
            // panel3
            // 
            panel3.BackColor = Color.WhiteSmoke;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Location = new Point(137, 13);
            panel3.Name = "panel3";
            panel3.Size = new Size(249, 38);
            panel3.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(15, 10);
            label2.Name = "label2";
            label2.Size = new Size(88, 37);
            label2.TabIndex = 1;
            label2.Text = "Name";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(1119, 9);
            label1.Name = "label1";
            label1.Size = new Size(240, 37);
            label1.TabIndex = 0;
            label1.Text = "Add visitor manual";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(3, 136);
            label4.Name = "label4";
            label4.Size = new Size(157, 37);
            label4.TabIndex = 11;
            label4.Text = "PassportNO";
            label4.Click += label4_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Location = new Point(150, 127);
            panel2.Name = "panel2";
            panel2.Size = new Size(236, 46);
            panel2.TabIndex = 12;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1523, 885);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(dgvRecent);
            Controls.Add(cardVisitsToday);
            Controls.Add(cardVisitors);
            Name = "Form3";
            Text = "Secretary dashboard-Visitor Managment System";
            cardVisitors.ResumeLayout(false);
            cardVisitors.PerformLayout();
            cardVisitsToday.ResumeLayout(false);
            cardVisitsToday.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel cardVisitors;
        private Label lblVisitorsTitle;
        private Label lblCardVisitorsValue;
        private Panel cardVisitsToday;
        private Label lblVisitsTodayTitle;
        private Label lblCardVisitsTodayValue;
        private DataGridView dgvRecent;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private Panel panel4;
        private Label label3;
        private Panel panel3;
        private Label label4;
        private Panel panel2;
    }
}