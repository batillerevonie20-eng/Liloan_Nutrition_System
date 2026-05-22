namespace Liloan_Nutrition_System
{
    partial class ucCaptainDash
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
            panelHeader = new Panel();
            label1 = new Label();
            panelStats = new Panel();
            panelOverweight = new Panel();
            lblTotalResidents = new Label();
            label9 = new Label();
            panelNormal = new Panel();
            lblTotalPregnant = new Label();
            label7 = new Label();
            panelUnderweight = new Panel();
            lblTotalSeniors = new Label();
            labe = new Label();
            panelTotalChildren = new Panel();
            lblTotalChildren = new Label();
            label2 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            dgvApprovedRequests = new DataGridView();
            panel2 = new Panel();
            label10 = new Label();
            panel3 = new Panel();
            dgvCriticalInventory = new DataGridView();
            panel4 = new Panel();
            label3 = new Label();
            panelHeader.SuspendLayout();
            panelStats.SuspendLayout();
            panelOverweight.SuspendLayout();
            panelNormal.SuspendLayout();
            panelUnderweight.SuspendLayout();
            panelTotalChildren.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApprovedRequests).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCriticalInventory).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = SystemColors.ControlLight;
            panelHeader.Controls.Add(label1);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1499, 72);
            panelHeader.TabIndex = 2;
            panelHeader.Paint += panelHeader_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(25, 25, 25);
            label1.Location = new Point(35, 9);
            label1.Name = "label1";
            label1.Size = new Size(263, 54);
            label1.TabIndex = 0;
            label1.Text = "DASHBOARD";
            // 
            // panelStats
            // 
            panelStats.BackColor = Color.White;
            panelStats.Controls.Add(panelOverweight);
            panelStats.Controls.Add(panelNormal);
            panelStats.Controls.Add(panelUnderweight);
            panelStats.Controls.Add(panelTotalChildren);
            panelStats.Dock = DockStyle.Top;
            panelStats.Location = new Point(0, 72);
            panelStats.Name = "panelStats";
            panelStats.Padding = new Padding(20, 10, 20, 10);
            panelStats.Size = new Size(1499, 187);
            panelStats.TabIndex = 3;
            // 
            // panelOverweight
            // 
            panelOverweight.BackColor = Color.FromArgb(245, 190, 0);
            panelOverweight.Controls.Add(lblTotalResidents);
            panelOverweight.Controls.Add(label9);
            panelOverweight.Location = new Point(1079, 33);
            panelOverweight.Name = "panelOverweight";
            panelOverweight.Size = new Size(320, 112);
            panelOverweight.TabIndex = 3;
            // 
            // lblTotalResidents
            // 
            lblTotalResidents.AutoSize = true;
            lblTotalResidents.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalResidents.ForeColor = Color.White;
            lblTotalResidents.Location = new Point(19, 37);
            lblTotalResidents.Name = "lblTotalResidents";
            lblTotalResidents.Size = new Size(43, 50);
            lblTotalResidents.TabIndex = 1;
            lblTotalResidents.Text = "0";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(19, 12);
            label9.Name = "label9";
            label9.Size = new Size(129, 25);
            label9.TabIndex = 0;
            label9.Text = "Total Residents";
            // 
            // panelNormal
            // 
            panelNormal.BackColor = Color.FromArgb(40, 167, 69);
            panelNormal.Controls.Add(lblTotalPregnant);
            panelNormal.Controls.Add(label7);
            panelNormal.Location = new Point(730, 33);
            panelNormal.Name = "panelNormal";
            panelNormal.Size = new Size(320, 112);
            panelNormal.TabIndex = 3;
            // 
            // lblTotalPregnant
            // 
            lblTotalPregnant.AutoSize = true;
            lblTotalPregnant.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPregnant.ForeColor = Color.White;
            lblTotalPregnant.Location = new Point(19, 37);
            lblTotalPregnant.Name = "lblTotalPregnant";
            lblTotalPregnant.Size = new Size(43, 50);
            lblTotalPregnant.TabIndex = 1;
            lblTotalPregnant.Text = "0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(19, 12);
            label7.Name = "label7";
            label7.Size = new Size(125, 25);
            label7.TabIndex = 0;
            label7.Text = "Total Pregnant";
            // 
            // panelUnderweight
            // 
            panelUnderweight.BackColor = Color.FromArgb(230, 46, 77);
            panelUnderweight.Controls.Add(lblTotalSeniors);
            panelUnderweight.Controls.Add(labe);
            panelUnderweight.Location = new Point(380, 33);
            panelUnderweight.Name = "panelUnderweight";
            panelUnderweight.Size = new Size(320, 112);
            panelUnderweight.TabIndex = 2;
            // 
            // lblTotalSeniors
            // 
            lblTotalSeniors.AutoSize = true;
            lblTotalSeniors.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalSeniors.ForeColor = Color.White;
            lblTotalSeniors.Location = new Point(19, 37);
            lblTotalSeniors.Name = "lblTotalSeniors";
            lblTotalSeniors.Size = new Size(43, 50);
            lblTotalSeniors.TabIndex = 1;
            lblTotalSeniors.Text = "0";
            // 
            // labe
            // 
            labe.AutoSize = true;
            labe.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labe.ForeColor = Color.White;
            labe.Location = new Point(19, 12);
            labe.Name = "labe";
            labe.Size = new Size(161, 25);
            labe.TabIndex = 0;
            labe.Text = "Total Senior Citizen";
            // 
            // panelTotalChildren
            // 
            panelTotalChildren.BackColor = Color.FromArgb(24, 119, 242);
            panelTotalChildren.Controls.Add(lblTotalChildren);
            panelTotalChildren.Controls.Add(label2);
            panelTotalChildren.Location = new Point(35, 33);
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
            label2.Size = new Size(119, 25);
            label2.TabIndex = 0;
            label2.Text = "Total Children";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel3, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 259);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1499, 756);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvApprovedRequests);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(743, 750);
            panel1.TabIndex = 0;
            // 
            // dgvApprovedRequests
            // 
            dgvApprovedRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApprovedRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApprovedRequests.Dock = DockStyle.Fill;
            dgvApprovedRequests.Location = new Point(0, 50);
            dgvApprovedRequests.Name = "dgvApprovedRequests";
            dgvApprovedRequests.RowHeadersWidth = 51;
            dgvApprovedRequests.Size = new Size(743, 700);
            dgvApprovedRequests.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(label10);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(743, 50);
            panel2.TabIndex = 0;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(25, 25, 25);
            label10.Location = new Point(19, 9);
            label10.Name = "label10";
            label10.Size = new Size(216, 31);
            label10.TabIndex = 3;
            label10.Text = "Approved Requests";
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvCriticalInventory);
            panel3.Controls.Add(panel4);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(752, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(744, 750);
            panel3.TabIndex = 1;
            // 
            // dgvCriticalInventory
            // 
            dgvCriticalInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCriticalInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCriticalInventory.Dock = DockStyle.Fill;
            dgvCriticalInventory.Location = new Point(0, 50);
            dgvCriticalInventory.Name = "dgvCriticalInventory";
            dgvCriticalInventory.RowHeadersWidth = 51;
            dgvCriticalInventory.Size = new Size(744, 700);
            dgvCriticalInventory.TabIndex = 2;
            // 
            // panel4
            // 
            panel4.Controls.Add(label3);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(744, 50);
            panel4.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(25, 25, 25);
            label3.Location = new Point(19, 9);
            label3.Name = "label3";
            label3.Size = new Size(86, 31);
            label3.TabIndex = 3;
            label3.Text = "Critical";
            // 
            // ucCaptainDash
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panelStats);
            Controls.Add(panelHeader);
            Name = "ucCaptainDash";
            Size = new Size(1499, 1015);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelStats.ResumeLayout(false);
            panelOverweight.ResumeLayout(false);
            panelOverweight.PerformLayout();
            panelNormal.ResumeLayout(false);
            panelNormal.PerformLayout();
            panelUnderweight.ResumeLayout(false);
            panelUnderweight.PerformLayout();
            panelTotalChildren.ResumeLayout(false);
            panelTotalChildren.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvApprovedRequests).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCriticalInventory).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label label1;
        private Panel panelStats;
        private Panel panelOverweight;
        private Label lblTotalResidents;
        private Label label9;
        private Panel panelNormal;
        private Label lblTotalPregnant;
        private Label label7;
        private Panel panelUnderweight;
        private Label lblTotalSeniors;
        private Label labe;
        private Panel panelTotalChildren;
        private Label lblTotalChildren;
        private Label label2;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Panel panel2;
        private DataGridView dgvApprovedRequests;
        private Label label10;
        private Panel panel3;
        private DataGridView dgvCriticalInventory;
        private Panel panel4;
        private Label label3;
    }
}
