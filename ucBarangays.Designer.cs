namespace Liloan_Nutrition_System
{
    partial class ucBarangays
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            panelStats = new Panel();
            btnSearch = new Button();
            panelNormal = new Panel();
            lblNormal = new Label();
            label7 = new Label();
            panelUnderweight = new Panel();
            lblUnderweight = new Label();
            label5 = new Label();
            panelTotalChildren = new Panel();
            lblTotalChildren = new Label();
            label2 = new Label();
            panelSearch = new Panel();
            label12 = new Label();
            txtSearch = new TextBox();
            dgvBarangayHeatMap = new DataGridView();
            panel1.SuspendLayout();
            panelStats.SuspendLayout();
            panelNormal.SuspendLayout();
            panelUnderweight.SuspendLayout();
            panelTotalChildren.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBarangayHeatMap).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1499, 81);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(818, 50);
            label1.TabIndex = 0;
            label1.Text = "BARANGAY HEALTH AND MISSION OVERSIGHT\r\n";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelStats
            // 
            panelStats.BackColor = Color.White;
            panelStats.Controls.Add(btnSearch);
            panelStats.Controls.Add(panelNormal);
            panelStats.Controls.Add(panelUnderweight);
            panelStats.Controls.Add(panelTotalChildren);
            panelStats.Controls.Add(panelSearch);
            panelStats.Dock = DockStyle.Top;
            panelStats.Location = new Point(0, 81);
            panelStats.Name = "panelStats";
            panelStats.Padding = new Padding(20, 10, 20, 10);
            panelStats.Size = new Size(1499, 187);
            panelStats.TabIndex = 3;
            panelStats.Paint += panelStats_Paint;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Silver;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Location = new Point(715, 17);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // panelNormal
            // 
            panelNormal.BackColor = Color.Maroon;
            panelNormal.Controls.Add(lblNormal);
            panelNormal.Controls.Add(label7);
            panelNormal.Location = new Point(730, 56);
            panelNormal.Name = "panelNormal";
            panelNormal.Size = new Size(320, 112);
            panelNormal.TabIndex = 3;
            // 
            // lblNormal
            // 
            lblNormal.AutoSize = true;
            lblNormal.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNormal.ForeColor = Color.White;
            lblNormal.Location = new Point(19, 37);
            lblNormal.Name = "lblNormal";
            lblNormal.Size = new Size(43, 50);
            lblNormal.TabIndex = 1;
            lblNormal.Text = "0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(19, 12);
            label7.Name = "label7";
            label7.Size = new Size(225, 25);
            label7.TabIndex = 0;
            label7.Text = "Total Underweight Children";
            // 
            // panelUnderweight
            // 
            panelUnderweight.BackColor = Color.DeepPink;
            panelUnderweight.Controls.Add(lblUnderweight);
            panelUnderweight.Controls.Add(label5);
            panelUnderweight.Location = new Point(380, 56);
            panelUnderweight.Name = "panelUnderweight";
            panelUnderweight.Size = new Size(320, 112);
            panelUnderweight.TabIndex = 2;
            // 
            // lblUnderweight
            // 
            lblUnderweight.AutoSize = true;
            lblUnderweight.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnderweight.ForeColor = Color.White;
            lblUnderweight.Location = new Point(19, 37);
            lblUnderweight.Name = "lblUnderweight";
            lblUnderweight.Size = new Size(43, 50);
            lblUnderweight.TabIndex = 1;
            lblUnderweight.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DeepPink;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(19, 12);
            label5.Name = "label5";
            label5.Size = new Size(230, 25);
            label5.TabIndex = 0;
            label5.Text = "Total High-Risk Pregnancies";
            // 
            // panelTotalChildren
            // 
            panelTotalChildren.BackColor = Color.FromArgb(24, 119, 242);
            panelTotalChildren.Controls.Add(lblTotalChildren);
            panelTotalChildren.Controls.Add(label2);
            panelTotalChildren.Location = new Point(35, 56);
            panelTotalChildren.Name = "panelTotalChildren";
            panelTotalChildren.Size = new Size(320, 112);
            panelTotalChildren.TabIndex = 1;
            // 
            // lblTotalChildren
            // 
            lblTotalChildren.AutoSize = true;
            lblTotalChildren.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalChildren.ForeColor = Color.White;
            lblTotalChildren.Location = new Point(19, 37);
            lblTotalChildren.Name = "lblTotalChildren";
            lblTotalChildren.Size = new Size(43, 50);
            lblTotalChildren.TabIndex = 1;
            lblTotalChildren.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(19, 12);
            label2.Name = "label2";
            label2.Size = new Size(169, 25);
            label2.TabIndex = 0;
            label2.Text = "Total Seniors at Risk";
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.White;
            panelSearch.Controls.Add(label12);
            panelSearch.Controls.Add(txtSearch);
            panelSearch.Location = new Point(35, 13);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(665, 37);
            panelSearch.TabIndex = 0;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(5, 8);
            label12.Name = "label12";
            label12.Size = new Size(30, 20);
            label12.TabIndex = 1;
            label12.Text = "🔍︎";
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Location = new Point(39, 8);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(604, 20);
            txtSearch.TabIndex = 1;
            // 
            // dgvBarangayHeatMap
            // 
            dgvBarangayHeatMap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBarangayHeatMap.BorderStyle = BorderStyle.None;
            dgvBarangayHeatMap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBarangayHeatMap.Dock = DockStyle.Fill;
            dgvBarangayHeatMap.Location = new Point(0, 268);
            dgvBarangayHeatMap.Name = "dgvBarangayHeatMap";
            dgvBarangayHeatMap.RowHeadersWidth = 51;
            dgvBarangayHeatMap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBarangayHeatMap.Size = new Size(1499, 477);
            dgvBarangayHeatMap.TabIndex = 4;
            // 
            // ucBarangays
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvBarangayHeatMap);
            Controls.Add(panelStats);
            Controls.Add(panel1);
            Name = "ucBarangays";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelStats.ResumeLayout(false);
            panelNormal.ResumeLayout(false);
            panelNormal.PerformLayout();
            panelUnderweight.ResumeLayout(false);
            panelUnderweight.PerformLayout();
            panelTotalChildren.ResumeLayout(false);
            panelTotalChildren.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBarangayHeatMap).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelStats;
        private Button btnSearch;
        private Panel panelNormal;
        private Label lblNormal;
        private Label label7;
        private Panel panelUnderweight;
        private Label lblUnderweight;
        private Label label5;
        private Panel panelTotalChildren;
        private Label lblTotalChildren;
        private Label label2;
        private Panel panelSearch;
        private Label label12;
        private TextBox txtSearch;
        private DataGridView dgvBarangayHeatMap;
    }
}
