namespace Liloan_Nutrition_System
{
    partial class ucAllInventory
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
            panelActions = new Panel();
            label2 = new Label();
            cmbBarangayFilter = new ComboBox();
            comboBarangayFilter = new Label();
            panelSearch = new Panel();
            label12 = new Label();
            txtSearchItem = new TextBox();
            lblTotalItems = new Label();
            lblCriticalCount = new Label();
            dgvMasterInventory = new DataGridView();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMasterInventory).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1499, 81);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(567, 50);
            label1.TabIndex = 0;
            label1.Text = "MASTER INVENTORY OVERVIEW\r\n";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(label2);
            panelActions.Controls.Add(cmbBarangayFilter);
            panelActions.Controls.Add(comboBarangayFilter);
            panelActions.Controls.Add(panelSearch);
            panelActions.Controls.Add(lblTotalItems);
            panelActions.Controls.Add(lblCriticalCount);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 81);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1499, 101);
            panelActions.TabIndex = 4;
            panelActions.Paint += panelActions_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 16);
            label2.Name = "label2";
            label2.Size = new Size(87, 20);
            label2.TabIndex = 17;
            label2.Text = "Search Item";
            // 
            // cmbBarangayFilter
            // 
            cmbBarangayFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBarangayFilter.FormattingEnabled = true;
            cmbBarangayFilter.Items.AddRange(new object[] { "Cabadiangan", "Calero", "Catarman", "Cotcot", "Jubay", "Lataban", "Mulao", "Poblacion", "San Roque", "San Vicente", "Santa Cruz", "Tabla", "Tayud", "", "", "Yati" });
            cmbBarangayFilter.Location = new Point(566, 48);
            cmbBarangayFilter.Name = "cmbBarangayFilter";
            cmbBarangayFilter.Size = new Size(294, 28);
            cmbBarangayFilter.TabIndex = 16;
            // 
            // comboBarangayFilter
            // 
            comboBarangayFilter.AutoSize = true;
            comboBarangayFilter.Location = new Point(566, 25);
            comboBarangayFilter.Name = "comboBarangayFilter";
            comboBarangayFilter.Size = new Size(71, 20);
            comboBarangayFilter.TabIndex = 15;
            comboBarangayFilter.Text = "Barangay";
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.White;
            panelSearch.Controls.Add(label12);
            panelSearch.Controls.Add(txtSearchItem);
            panelSearch.Location = new Point(20, 39);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(489, 37);
            panelSearch.TabIndex = 5;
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
            // txtSearchItem
            // 
            txtSearchItem.BorderStyle = BorderStyle.None;
            txtSearchItem.Location = new Point(39, 8);
            txtSearchItem.Name = "txtSearchItem";
            txtSearchItem.Size = new Size(427, 20);
            txtSearchItem.TabIndex = 1;
            txtSearchItem.TextChanged += txtSearchItem_TextChanged;
            // 
            // lblTotalItems
            // 
            lblTotalItems.AutoSize = true;
            lblTotalItems.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalItems.ForeColor = Color.Green;
            lblTotalItems.Location = new Point(1259, 25);
            lblTotalItems.Name = "lblTotalItems";
            lblTotalItems.Size = new Size(223, 38);
            lblTotalItems.TabIndex = 1;
            lblTotalItems.Text = "TOTAL ITEMS: 0";
            // 
            // lblCriticalCount
            // 
            lblCriticalCount.AutoSize = true;
            lblCriticalCount.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCriticalCount.ForeColor = Color.Red;
            lblCriticalCount.Location = new Point(962, 25);
            lblCriticalCount.Name = "lblCriticalCount";
            lblCriticalCount.Size = new Size(260, 38);
            lblCriticalCount.TabIndex = 0;
            lblCriticalCount.Text = "CRITICAL ITEMS: 0";
            // 
            // dgvMasterInventory
            // 
            dgvMasterInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMasterInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMasterInventory.Dock = DockStyle.Fill;
            dgvMasterInventory.Location = new Point(0, 182);
            dgvMasterInventory.Name = "dgvMasterInventory";
            dgvMasterInventory.RowHeadersWidth = 51;
            dgvMasterInventory.Size = new Size(1499, 563);
            dgvMasterInventory.TabIndex = 5;
            dgvMasterInventory.CellContentClick += dgvMasterInventory_CellContentClick;
            // 
            // ucAllInventory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvMasterInventory);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucAllInventory";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelActions.ResumeLayout(false);
            panelActions.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMasterInventory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelActions;
        private DataGridView dgvMasterInventory;
        private Panel panel2;
        private Label lblTotalItems;
        private Label lblCriticalCount;
        private Panel panelSearch;
        private Label label12;
        private TextBox txtSearchItem;
        private Label label2;
        private ComboBox cmbBarangayFilter;
        private Label comboBarangayFilter;
    }
}
