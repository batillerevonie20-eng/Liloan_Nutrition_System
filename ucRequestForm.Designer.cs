namespace Liloan_Nutrition_System
{
    partial class ucRequestForm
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
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            panel3 = new Panel();
            panel2 = new Panel();
            txtPurpose = new TextBox();
            label2 = new Label();
            panel5 = new Panel();
            txtQuantity = new TextBox();
            label8 = new Label();
            cmbCategory = new ComboBox();
            panel4 = new Panel();
            txtResourceName = new TextBox();
            label5 = new Label();
            label6 = new Label();
            dgvRequests = new DataGridView();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1499, 81);
            panel1.TabIndex = 4;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(438, 50);
            label1.TabIndex = 0;
            label1.Text = "RESOURCE REQUISITION\r\n";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(btnClear);
            panelActions.Controls.Add(btnDelete);
            panelActions.Controls.Add(btnUpdate);
            panelActions.Controls.Add(btnAdd);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 81);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1499, 90);
            panelActions.TabIndex = 5;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(108, 117, 125);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(530, 18);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 55);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(360, 18);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 55);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(0, 123, 255);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(195, 18);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(130, 55);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(40, 167, 69);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(31, 18);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 55);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.Controls.Add(panel2);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(cmbCategory);
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label6);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 171);
            panel3.Name = "panel3";
            panel3.Size = new Size(1499, 173);
            panel3.TabIndex = 17;
            panel3.Click += btnAdd_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(txtPurpose);
            panel2.Location = new Point(367, 116);
            panel2.Name = "panel2";
            panel2.Size = new Size(294, 39);
            panel2.TabIndex = 16;
            // 
            // txtPurpose
            // 
            txtPurpose.BorderStyle = BorderStyle.None;
            txtPurpose.Location = new Point(17, 9);
            txtPurpose.Multiline = true;
            txtPurpose.Name = "txtPurpose";
            txtPurpose.Size = new Size(262, 19);
            txtPurpose.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(367, 93);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 15;
            label2.Text = "Purpose";
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(txtQuantity);
            panel5.Location = new Point(367, 46);
            panel5.Name = "panel5";
            panel5.Size = new Size(294, 39);
            panel5.TabIndex = 14;
            // 
            // txtQuantity
            // 
            txtQuantity.BorderStyle = BorderStyle.None;
            txtQuantity.Location = new Point(17, 9);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(262, 20);
            txtQuantity.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(367, 23);
            label8.Name = "label8";
            label8.Size = new Size(65, 20);
            label8.TabIndex = 13;
            label8.Text = "Quantity";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Cabadiangan", "Calero", "Catarman", "Cotcot", "Jubay", "Lataban", "Mulao", "Poblacion", "San Roque", "San Vicente", "Santa Cruz", "Tabla", "Tayud", "", "", "Yati" });
            cmbCategory.Location = new Point(31, 116);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(294, 28);
            cmbCategory.TabIndex = 14;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(txtResourceName);
            panel4.Location = new Point(31, 46);
            panel4.Name = "panel4";
            panel4.Size = new Size(294, 39);
            panel4.TabIndex = 12;
            // 
            // txtResourceName
            // 
            txtResourceName.BorderStyle = BorderStyle.None;
            txtResourceName.Location = new Point(17, 9);
            txtResourceName.Name = "txtResourceName";
            txtResourceName.Size = new Size(262, 20);
            txtResourceName.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 93);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 6;
            label5.Text = "Category";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(31, 23);
            label6.Name = "label6";
            label6.Size = new Size(113, 20);
            label6.TabIndex = 5;
            label6.Text = "Resource Name";
            // 
            // dgvRequests
            // 
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.Location = new Point(0, 344);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.RowHeadersWidth = 51;
            dgvRequests.Size = new Size(1499, 401);
            dgvRequests.TabIndex = 18;
            dgvRequests.CellContentClick += dgvRequests_CellContentClick;
            // 
            // ucRequestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvRequests);
            Controls.Add(panel3);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucRequestForm";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelActions.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelActions;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private Panel panel3;
        private Label label2;
        private Panel panel5;
        private TextBox txtQuantity;
        private Label label8;
        private ComboBox cmbCategory;
        private Panel panel4;
        private TextBox txtResourceName;
        private Label label5;
        private Label label6;
        private Panel panel2;
        private TextBox txtPurpose;
        private DataGridView dgvRequests;
    }
}
