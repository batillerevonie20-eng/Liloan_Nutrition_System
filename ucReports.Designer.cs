namespace Liloan_Nutrition_System
{
    partial class ucReports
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
            panelContainer = new Panel();
            panel1 = new Panel();
            btnExportExcel = new Button();
            dgvReports = new DataGridView();
            panelFilters = new Panel();
            label5 = new Label();
            cmbBarangay = new ComboBox();
            btnFilter = new Button();
            label1 = new Label();
            panelTitle = new Panel();
            panelContainer.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).BeginInit();
            panelFilters.SuspendLayout();
            SuspendLayout();
            // 
            // panelContainer
            // 
            panelContainer.Controls.Add(panel1);
            panelContainer.Controls.Add(dgvReports);
            panelContainer.Controls.Add(panelFilters);
            panelContainer.Controls.Add(label1);
            panelContainer.Controls.Add(panelTitle);
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 0);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(1499, 745);
            panelContainer.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnExportExcel);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 665);
            panel1.Name = "panel1";
            panel1.Size = new Size(1499, 80);
            panel1.TabIndex = 8;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackColor = Color.FromArgb(39, 174, 96);
            btnExportExcel.FlatStyle = FlatStyle.Flat;
            btnExportExcel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.ForeColor = Color.White;
            btnExportExcel.Location = new Point(33, 12);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(182, 55);
            btnExportExcel.TabIndex = 9;
            btnExportExcel.Text = "Export to Excel";
            btnExportExcel.UseVisualStyleBackColor = false;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // dgvReports
            // 
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReports.Dock = DockStyle.Fill;
            dgvReports.Location = new Point(0, 184);
            dgvReports.MultiSelect = false;
            dgvReports.Name = "dgvReports";
            dgvReports.RowHeadersVisible = false;
            dgvReports.RowHeadersWidth = 51;
            dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReports.Size = new Size(1499, 561);
            dgvReports.TabIndex = 6;
            dgvReports.CellContentClick += dgvReports_CellContentClick;
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.White;
            panelFilters.Controls.Add(label5);
            panelFilters.Controls.Add(cmbBarangay);
            panelFilters.Controls.Add(btnFilter);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 81);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1499, 103);
            panelFilters.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 22);
            label5.Name = "label5";
            label5.Size = new Size(71, 20);
            label5.TabIndex = 7;
            label5.Text = "Barangay";
            // 
            // cmbBarangay
            // 
            cmbBarangay.FormattingEnabled = true;
            cmbBarangay.Items.AddRange(new object[] { "Health", "Feeding" });
            cmbBarangay.Location = new Point(20, 45);
            cmbBarangay.Name = "cmbBarangay";
            cmbBarangay.Size = new Size(260, 28);
            cmbBarangay.TabIndex = 6;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.FromArgb(0, 123, 255);
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(332, 18);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(182, 55);
            btnFilter.TabIndex = 0;
            btnFilter.Text = "Filter Data";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(176, 50);
            label1.TabIndex = 3;
            label1.Text = "REPORTS";
            // 
            // panelTitle
            // 
            panelTitle.BackColor = SystemColors.Control;
            panelTitle.Dock = DockStyle.Top;
            panelTitle.Location = new Point(0, 0);
            panelTitle.Name = "panelTitle";
            panelTitle.Size = new Size(1499, 81);
            panelTitle.TabIndex = 0;
            panelTitle.Paint += panelTitle_Paint;
            // 
            // ucReports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelContainer);
            Name = "ucReports";
            Size = new Size(1499, 745);
            panelContainer.ResumeLayout(false);
            panelContainer.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReports).EndInit();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContainer;
        private Panel panelTitle;
        private Label label1;
        private Button btnFilter;
        private Panel panelFilters;
        private DataGridView dgvReports;
        private Label label5;
        private ComboBox cmbBarangay;
        private Panel panel1;
        private Button btnExportExcel;
    }
}
