namespace Liloan_Nutrition_System
{
    partial class ucMayorReport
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
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            dgvResidentsReport = new DataGridView();
            panel3 = new Panel();
            label2 = new Label();
            btnExportResidents = new Button();
            panel4 = new Panel();
            dgvProgramsReport = new DataGridView();
            panel6 = new Panel();
            label3 = new Label();
            btnExportPrograms = new Button();
            panel5 = new Panel();
            dgvInventoryReport = new DataGridView();
            panel7 = new Panel();
            label4 = new Label();
            btnExportInventory = new Button();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResidentsReport).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProgramsReport).BeginInit();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventoryReport).BeginInit();
            panel7.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1499, 73);
            panel1.TabIndex = 5;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(176, 50);
            label1.TabIndex = 0;
            label1.Text = "REPORTS";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Controls.Add(panel4, 0, 1);
            tableLayoutPanel1.Controls.Add(panel5, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 73);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Size = new Size(1499, 672);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvResidentsReport);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1493, 218);
            panel2.TabIndex = 0;
            // 
            // dgvResidentsReport
            // 
            dgvResidentsReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResidentsReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResidentsReport.Dock = DockStyle.Fill;
            dgvResidentsReport.Location = new Point(0, 53);
            dgvResidentsReport.Name = "dgvResidentsReport";
            dgvResidentsReport.RowHeadersWidth = 51;
            dgvResidentsReport.Size = new Size(1493, 165);
            dgvResidentsReport.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(btnExportResidents);
            panel3.Dock = DockStyle.Top;
            panel3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1493, 53);
            panel3.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 10);
            label2.Name = "label2";
            label2.Size = new Size(99, 28);
            label2.TabIndex = 2;
            label2.Text = "Residents";
            // 
            // btnExportResidents
            // 
            btnExportResidents.Anchor = AnchorStyles.None;
            btnExportResidents.BackColor = Color.FromArgb(40, 167, 69);
            btnExportResidents.FlatStyle = FlatStyle.Flat;
            btnExportResidents.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportResidents.ForeColor = Color.White;
            btnExportResidents.Location = new Point(1335, 10);
            btnExportResidents.Name = "btnExportResidents";
            btnExportResidents.Size = new Size(130, 34);
            btnExportResidents.TabIndex = 1;
            btnExportResidents.Text = "Export to Excel";
            btnExportResidents.UseVisualStyleBackColor = false;
            btnExportResidents.Click += btnExportResidents_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(dgvProgramsReport);
            panel4.Controls.Add(panel6);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(3, 227);
            panel4.Name = "panel4";
            panel4.Size = new Size(1493, 218);
            panel4.TabIndex = 1;
            // 
            // dgvProgramsReport
            // 
            dgvProgramsReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProgramsReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProgramsReport.Dock = DockStyle.Fill;
            dgvProgramsReport.Location = new Point(0, 53);
            dgvProgramsReport.Name = "dgvProgramsReport";
            dgvProgramsReport.RowHeadersWidth = 51;
            dgvProgramsReport.Size = new Size(1493, 165);
            dgvProgramsReport.TabIndex = 2;
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(label3);
            panel6.Controls.Add(btnExportPrograms);
            panel6.Dock = DockStyle.Top;
            panel6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(1493, 53);
            panel6.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 10);
            label3.Name = "label3";
            label3.Size = new Size(99, 28);
            label3.TabIndex = 2;
            label3.Text = "Programs";
            // 
            // btnExportPrograms
            // 
            btnExportPrograms.Anchor = AnchorStyles.None;
            btnExportPrograms.BackColor = Color.FromArgb(40, 167, 69);
            btnExportPrograms.FlatStyle = FlatStyle.Flat;
            btnExportPrograms.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportPrograms.ForeColor = Color.White;
            btnExportPrograms.Location = new Point(1335, 10);
            btnExportPrograms.Name = "btnExportPrograms";
            btnExportPrograms.Size = new Size(130, 34);
            btnExportPrograms.TabIndex = 1;
            btnExportPrograms.Text = "Export to Excel";
            btnExportPrograms.UseVisualStyleBackColor = false;
            btnExportPrograms.Click += btnExportPrograms_Click;
            // 
            // panel5
            // 
            panel5.Controls.Add(dgvInventoryReport);
            panel5.Controls.Add(panel7);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(3, 451);
            panel5.Name = "panel5";
            panel5.Size = new Size(1493, 218);
            panel5.TabIndex = 2;
            // 
            // dgvInventoryReport
            // 
            dgvInventoryReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventoryReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventoryReport.Dock = DockStyle.Fill;
            dgvInventoryReport.Location = new Point(0, 53);
            dgvInventoryReport.Name = "dgvInventoryReport";
            dgvInventoryReport.RowHeadersWidth = 51;
            dgvInventoryReport.Size = new Size(1493, 165);
            dgvInventoryReport.TabIndex = 2;
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.Controls.Add(label4);
            panel7.Controls.Add(btnExportInventory);
            panel7.Dock = DockStyle.Top;
            panel7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel7.Location = new Point(0, 0);
            panel7.Name = "panel7";
            panel7.Size = new Size(1493, 53);
            panel7.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 10);
            label4.Name = "label4";
            label4.Size = new Size(100, 28);
            label4.TabIndex = 2;
            label4.Text = "Inventory";
            // 
            // btnExportInventory
            // 
            btnExportInventory.Anchor = AnchorStyles.None;
            btnExportInventory.BackColor = Color.FromArgb(40, 167, 69);
            btnExportInventory.FlatStyle = FlatStyle.Flat;
            btnExportInventory.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportInventory.ForeColor = Color.White;
            btnExportInventory.Location = new Point(1335, 10);
            btnExportInventory.Name = "btnExportInventory";
            btnExportInventory.Size = new Size(130, 34);
            btnExportInventory.TabIndex = 1;
            btnExportInventory.Text = "Export to Excel";
            btnExportInventory.UseVisualStyleBackColor = false;
            btnExportInventory.Click += btnExportInventory_Click;
            // 
            // ucMayorReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Name = "ucMayorReport";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResidentsReport).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProgramsReport).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInventoryReport).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel2;
        private Panel panel3;
        private DataGridView dgvResidentsReport;
        private Label label2;
        private Button btnExportResidents;
        private Panel panel4;
        private DataGridView dgvProgramsReport;
        private Panel panel6;
        private Label label3;
        private Button btnExportPrograms;
        private Panel panel5;
        private DataGridView dgvInventoryReport;
        private Panel panel7;
        private Label label4;
        private Button btnExportInventory;
    }
}
