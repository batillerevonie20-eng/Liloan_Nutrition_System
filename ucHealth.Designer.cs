namespace Liloan_Nutrition_System
{
    partial class ucHealth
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
            dgvHealth = new DataGridView();
            panel8 = new Panel();
            panel9 = new Panel();
            txtSearch = new TextBox();
            label9 = new Label();
            panelForm = new Panel();
            panel10 = new Panel();
            txtBarangay = new TextBox();
            label10 = new Label();
            dtpDate = new DateTimePicker();
            panel7 = new Panel();
            txtStatus = new TextBox();
            panel5 = new Panel();
            txtWeight = new TextBox();
            panel6 = new Panel();
            txtHeight = new TextBox();
            panel3 = new Panel();
            txtName = new TextBox();
            panel1 = new Panel();
            txtBMI = new TextBox();
            panel4 = new Panel();
            txtChildID = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label6 = new Label();
            panelActions = new Panel();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            panel2 = new Panel();
            label1 = new Label();
            panelContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHealth).BeginInit();
            panel8.SuspendLayout();
            panel9.SuspendLayout();
            panelForm.SuspendLayout();
            panel10.SuspendLayout();
            panel7.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panelActions.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panelContainer
            // 
            panelContainer.BackColor = Color.FromArgb(242, 242, 242);
            panelContainer.Controls.Add(dgvHealth);
            panelContainer.Controls.Add(panel8);
            panelContainer.Controls.Add(panelForm);
            panelContainer.Controls.Add(panelActions);
            panelContainer.Controls.Add(panel2);
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 0);
            panelContainer.Name = "panelContainer";
            panelContainer.Padding = new Padding(10);
            panelContainer.Size = new Size(1499, 745);
            panelContainer.TabIndex = 0;
            // 
            // dgvHealth
            // 
            dgvHealth.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHealth.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHealth.Dock = DockStyle.Fill;
            dgvHealth.Location = new Point(10, 408);
            dgvHealth.Name = "dgvHealth";
            dgvHealth.RowHeadersWidth = 51;
            dgvHealth.Size = new Size(1479, 327);
            dgvHealth.TabIndex = 31;
            dgvHealth.CellClick += dgvHealth_CellClick;
            // 
            // panel8
            // 
            panel8.Controls.Add(panel9);
            panel8.Controls.Add(label9);
            panel8.Dock = DockStyle.Top;
            panel8.Location = new Point(10, 354);
            panel8.Name = "panel8";
            panel8.Size = new Size(1479, 54);
            panel8.TabIndex = 30;
            // 
            // panel9
            // 
            panel9.BackColor = Color.White;
            panel9.Controls.Add(txtSearch);
            panel9.Location = new Point(96, 8);
            panel9.Name = "panel9";
            panel9.Size = new Size(294, 39);
            panel9.TabIndex = 30;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Location = new Point(15, 9);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(264, 20);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(27, 14);
            label9.Name = "label9";
            label9.Size = new Size(63, 23);
            label9.TabIndex = 30;
            label9.Text = "Search";
            // 
            // panelForm
            // 
            panelForm.Controls.Add(panel10);
            panelForm.Controls.Add(label10);
            panelForm.Controls.Add(dtpDate);
            panelForm.Controls.Add(panel7);
            panelForm.Controls.Add(panel5);
            panelForm.Controls.Add(panel6);
            panelForm.Controls.Add(panel3);
            panelForm.Controls.Add(panel1);
            panelForm.Controls.Add(panel4);
            panelForm.Controls.Add(label8);
            panelForm.Controls.Add(label7);
            panelForm.Controls.Add(label5);
            panelForm.Controls.Add(label4);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(label6);
            panelForm.Dock = DockStyle.Top;
            panelForm.Location = new Point(10, 181);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(1479, 173);
            panelForm.TabIndex = 2;
            panelForm.Paint += panelForm_Paint;
            // 
            // panel10
            // 
            panel10.BackColor = Color.White;
            panel10.Controls.Add(txtBarangay);
            panel10.Location = new Point(871, 46);
            panel10.Name = "panel10";
            panel10.Size = new Size(294, 39);
            panel10.TabIndex = 31;
            // 
            // txtBarangay
            // 
            txtBarangay.BorderStyle = BorderStyle.None;
            txtBarangay.Location = new Point(17, 9);
            txtBarangay.Name = "txtBarangay";
            txtBarangay.Size = new Size(262, 20);
            txtBarangay.TabIndex = 0;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(871, 23);
            label10.Name = "label10";
            label10.Size = new Size(71, 20);
            label10.TabIndex = 30;
            label10.Text = "Barangay";
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(536, 120);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(294, 27);
            dtpDate.TabIndex = 10;
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.Controls.Add(txtStatus);
            panel7.Location = new Point(536, 46);
            panel7.Name = "panel7";
            panel7.Size = new Size(294, 39);
            panel7.TabIndex = 29;
            // 
            // txtStatus
            // 
            txtStatus.BorderStyle = BorderStyle.None;
            txtStatus.Location = new Point(15, 9);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new Size(264, 20);
            txtStatus.TabIndex = 0;
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(txtWeight);
            panel5.Location = new Point(183, 116);
            panel5.Name = "panel5";
            panel5.Size = new Size(120, 39);
            panel5.TabIndex = 27;
            // 
            // txtWeight
            // 
            txtWeight.BorderStyle = BorderStyle.None;
            txtWeight.Location = new Point(17, 9);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(87, 20);
            txtWeight.TabIndex = 0;
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(txtHeight);
            panel6.Location = new Point(357, 116);
            panel6.Name = "panel6";
            panel6.Size = new Size(120, 39);
            panel6.TabIndex = 27;
            // 
            // txtHeight
            // 
            txtHeight.BorderStyle = BorderStyle.None;
            txtHeight.Location = new Point(17, 9);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(87, 20);
            txtHeight.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(txtName);
            panel3.Location = new Point(183, 46);
            panel3.Name = "panel3";
            panel3.Size = new Size(294, 39);
            panel3.TabIndex = 28;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.None;
            txtName.Location = new Point(17, 9);
            txtName.Name = "txtName";
            txtName.Size = new Size(262, 20);
            txtName.TabIndex = 0;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtBMI);
            panel1.Location = new Point(31, 116);
            panel1.Name = "panel1";
            panel1.Size = new Size(120, 39);
            panel1.TabIndex = 27;
            // 
            // txtBMI
            // 
            txtBMI.BorderStyle = BorderStyle.None;
            txtBMI.Location = new Point(17, 9);
            txtBMI.Name = "txtBMI";
            txtBMI.ReadOnly = true;
            txtBMI.Size = new Size(87, 20);
            txtBMI.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(txtChildID);
            panel4.Location = new Point(31, 46);
            panel4.Name = "panel4";
            panel4.Size = new Size(120, 39);
            panel4.TabIndex = 26;
            // 
            // txtChildID
            // 
            txtChildID.BorderStyle = BorderStyle.None;
            txtChildID.Location = new Point(17, 9);
            txtChildID.Name = "txtChildID";
            txtChildID.Size = new Size(87, 20);
            txtChildID.TabIndex = 0;
            txtChildID.TextChanged += txtChildID_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(183, 23);
            label8.Name = "label8";
            label8.Size = new Size(76, 20);
            label8.TabIndex = 25;
            label8.Text = "Full Name";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(536, 93);
            label7.Name = "label7";
            label7.Size = new Size(41, 20);
            label7.TabIndex = 22;
            label7.Text = "Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(536, 23);
            label5.Name = "label5";
            label5.Size = new Size(124, 20);
            label5.TabIndex = 21;
            label5.Text = "Nutritional Status";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(357, 93);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 19;
            label4.Text = "Height";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(183, 93);
            label3.Name = "label3";
            label3.Size = new Size(56, 20);
            label3.TabIndex = 17;
            label3.Text = "Weight";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 93);
            label2.Name = "label2";
            label2.Size = new Size(35, 20);
            label2.TabIndex = 16;
            label2.Text = "BMI";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(31, 23);
            label6.Name = "label6";
            label6.Size = new Size(62, 20);
            label6.TabIndex = 15;
            label6.Text = "Child ID";
            label6.Click += label6_Click;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(btnClear);
            panelActions.Controls.Add(btnDelete);
            panelActions.Controls.Add(btnUpdate);
            panelActions.Controls.Add(btnAdd);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(10, 91);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1479, 90);
            panelActions.TabIndex = 1;
            panelActions.Paint += panelActions_Paint;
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
            btnDelete.TabIndex = 6;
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
            btnUpdate.TabIndex = 4;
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
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(10, 10);
            panel2.Name = "panel2";
            panel2.Size = new Size(1479, 81);
            panel2.TabIndex = 0;
            panel2.Paint += panel2_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(156, 50);
            label1.TabIndex = 0;
            label1.Text = "HEALTH";
            // 
            // ucHealth
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelContainer);
            Name = "ucHealth";
            Size = new Size(1499, 745);
            panelContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHealth).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panelActions.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContainer;
        private Panel panel2;
        private Label label1;
        private Panel panelActions;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private Panel panelForm;
        private Label label2;
        private Label label6;
        private DateTimePicker dtpDate;
        private Label label3;
        private Label label7;
        private Label label5;
        private Label label4;
        private Label label8;
        private Panel panel4;
        private TextBox txtChildID;
        private Panel panel1;
        private TextBox txtBMI;
        private Panel panel7;
        private TextBox txtStatus;
        private Panel panel5;
        private TextBox txtWeight;
        private Panel panel6;
        private TextBox txtHeight;
        private Panel panel3;
        private TextBox txtName;
        private DataGridView dgvHealth;
        private Panel panel8;
        private Panel panel9;
        private TextBox txtSearch;
        private Label label9;
        private Panel panel10;
        private TextBox txtBarangay;
        private Label label10;
    }
}
