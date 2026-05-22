namespace Liloan_Nutrition_System
{
    partial class ucChildRecords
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
            dgvChild = new DataGridView();
            panelForm = new Panel();
            cmbBarangay = new ComboBox();
            panel4 = new Panel();
            txtAge = new TextBox();
            panel2 = new Panel();
            txtName = new TextBox();
            cmbSortBarangay = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label7 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            cmbGender = new ComboBox();
            dtpBirthDate = new DateTimePicker();
            panelActions = new Panel();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            panel1 = new Panel();
            label1 = new Label();
            panelContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChild).BeginInit();
            panelForm.SuspendLayout();
            panel4.SuspendLayout();
            panel2.SuspendLayout();
            panelActions.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panelContainer
            // 
            panelContainer.BackColor = Color.FromArgb(242, 242, 242);
            panelContainer.Controls.Add(dgvChild);
            panelContainer.Controls.Add(panelForm);
            panelContainer.Controls.Add(panelActions);
            panelContainer.Controls.Add(panel1);
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 0);
            panelContainer.Name = "panelContainer";
            panelContainer.Padding = new Padding(10);
            panelContainer.Size = new Size(1499, 745);
            panelContainer.TabIndex = 0;
            panelContainer.Paint += panelContainer_Paint;
            // 
            // dgvChild
            // 
            dgvChild.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChild.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChild.Dock = DockStyle.Fill;
            dgvChild.Location = new Point(10, 354);
            dgvChild.Name = "dgvChild";
            dgvChild.RowHeadersWidth = 51;
            dgvChild.Size = new Size(1479, 381);
            dgvChild.TabIndex = 3;
            dgvChild.CellClick += dgvChildRecords_CellClick;
            // 
            // panelForm
            // 
            panelForm.Controls.Add(cmbBarangay);
            panelForm.Controls.Add(panel4);
            panelForm.Controls.Add(panel2);
            panelForm.Controls.Add(cmbSortBarangay);
            panelForm.Controls.Add(label6);
            panelForm.Controls.Add(label5);
            panelForm.Controls.Add(label7);
            panelForm.Controls.Add(label4);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(cmbGender);
            panelForm.Controls.Add(dtpBirthDate);
            panelForm.Dock = DockStyle.Top;
            panelForm.Location = new Point(10, 181);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(1479, 173);
            panelForm.TabIndex = 2;
            // 
            // cmbBarangay
            // 
            cmbBarangay.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBarangay.FormattingEnabled = true;
            cmbBarangay.Items.AddRange(new object[] { "Cabadiangan", "", "", "Calero", "", "", "Catarman", "", "", "Cotcot", "", "", "Jubay", "", "", "Lataban", "", "", "Mulao", "", "", "Poblacion", "", "", "San Roque", "", "", "San Vicente", "", "", "Santa Cruz", "", "", "Tabla", "", "", "Tayud", "", "", "Yati" });
            cmbBarangay.Location = new Point(31, 116);
            cmbBarangay.Name = "cmbBarangay";
            cmbBarangay.Size = new Size(294, 28);
            cmbBarangay.TabIndex = 14;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(txtAge);
            panel4.Location = new Point(547, 116);
            panel4.Name = "panel4";
            panel4.Size = new Size(120, 39);
            panel4.TabIndex = 13;
            // 
            // txtAge
            // 
            txtAge.BorderStyle = BorderStyle.None;
            txtAge.Location = new Point(17, 9);
            txtAge.Name = "txtAge";
            txtAge.ReadOnly = true;
            txtAge.Size = new Size(87, 20);
            txtAge.TabIndex = 0;
            txtAge.KeyPress += txtAge_KeyPress;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(txtName);
            panel2.Location = new Point(31, 46);
            panel2.Name = "panel2";
            panel2.Size = new Size(294, 39);
            panel2.TabIndex = 12;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.None;
            txtName.Location = new Point(17, 9);
            txtName.Name = "txtName";
            txtName.Size = new Size(262, 20);
            txtName.TabIndex = 0;
            // 
            // cmbSortBarangay
            // 
            cmbSortBarangay.FormattingEnabled = true;
            cmbSortBarangay.Items.AddRange(new object[] { "Cabadiangan", "", "", "Calero", "", "", "Catarman", "", "", "Cotcot", "", "", "Jubay", "", "", "Lataban", "", "", "Mulao", "", "", "Poblacion", "", "", "San Roque", "", "", "San Vicente", "", "", "Santa Cruz", "", "", "Tabla", "", "", "Tayud", "", "", "Yati" });
            cmbSortBarangay.Location = new Point(1234, 117);
            cmbSortBarangay.Name = "cmbSortBarangay";
            cmbSortBarangay.Size = new Size(242, 28);
            cmbSortBarangay.TabIndex = 11;
            cmbSortBarangay.SelectedIndexChanged += cmbSortBarangay_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(547, 93);
            label6.Name = "label6";
            label6.Size = new Size(36, 20);
            label6.TabIndex = 8;
            label6.Text = "Age";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(393, 93);
            label5.Name = "label5";
            label5.Size = new Size(57, 20);
            label5.TabIndex = 7;
            label5.Text = "Gender";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(1234, 92);
            label7.Name = "label7";
            label7.Size = new Size(122, 20);
            label7.TabIndex = 10;
            label7.Text = "Sort by barangay";
            label7.Click += label7_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(393, 26);
            label4.Name = "label4";
            label4.Size = new Size(70, 20);
            label4.TabIndex = 6;
            label4.Text = "Birthdate";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 93);
            label3.Name = "label3";
            label3.Size = new Size(71, 20);
            label3.TabIndex = 6;
            label3.Text = "Barangay";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 23);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 5;
            label2.Text = "Full Name";
            // 
            // cmbGender
            // 
            cmbGender.FlatStyle = FlatStyle.Flat;
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(393, 122);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(131, 28);
            cmbGender.TabIndex = 4;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(393, 49);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(274, 27);
            dtpBirthDate.TabIndex = 1;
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
            btnClear.TabIndex = 2;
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
            btnDelete.TabIndex = 2;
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
            btnUpdate.TabIndex = 1;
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
            btnAdd.Click += btnAdd_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(10, 10);
            panel1.Name = "panel1";
            panel1.Size = new Size(1479, 81);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(373, 50);
            label1.TabIndex = 0;
            label1.Text = "CHILD MONITORING";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // ucChildRecords
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelContainer);
            DoubleBuffered = true;
            Name = "ucChildRecords";
            Size = new Size(1499, 745);
            panelContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChild).EndInit();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panelActions.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContainer;
        private Panel panelActions;
        private Button btnAdd;
        private Panel panel1;
        private Label label1;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Panel panelForm;
        private Label label2;
        private ComboBox cmbGender;
        private DateTimePicker dtpBirthDate;
        private TextBox txtName;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label7;
        private ComboBox cmbSortBarangay;
        private DataGridView dgvChild;
        private Panel panel2;
        private Panel panel4;
        private TextBox txtAge;
        private ComboBox cmbBarangay;
    }
}
