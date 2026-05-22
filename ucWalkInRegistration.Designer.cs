namespace Liloan_Nutrition_System
{
    partial class ucWalkInRegistration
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
            panelForm = new Panel();
            cmbResidentType = new ComboBox();
            panel4 = new Panel();
            txtAge = new TextBox();
            panel2 = new Panel();
            txtFullName = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            cmbGender = new ComboBox();
            dtpBirthDate = new DateTimePicker();
            dgvRecentRegistrations = new DataGridView();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            panelForm.SuspendLayout();
            panel4.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentRegistrations).BeginInit();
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
            label1.Size = new Size(450, 50);
            label1.TabIndex = 0;
            label1.Text = "RESIDENT REGISTRATION";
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
            // panelForm
            // 
            panelForm.Controls.Add(cmbResidentType);
            panelForm.Controls.Add(panel4);
            panelForm.Controls.Add(panel2);
            panelForm.Controls.Add(label6);
            panelForm.Controls.Add(label5);
            panelForm.Controls.Add(label4);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(cmbGender);
            panelForm.Controls.Add(dtpBirthDate);
            panelForm.Dock = DockStyle.Top;
            panelForm.Location = new Point(0, 171);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(1499, 173);
            panelForm.TabIndex = 6;
            // 
            // cmbResidentType
            // 
            cmbResidentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResidentType.FormattingEnabled = true;
            cmbResidentType.Items.AddRange(new object[] { "Child", "Pregnant", "Senior Citizen", "Regular" });
            cmbResidentType.Location = new Point(31, 122);
            cmbResidentType.Name = "cmbResidentType";
            cmbResidentType.Size = new Size(294, 28);
            cmbResidentType.TabIndex = 14;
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
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(txtFullName);
            panel2.Location = new Point(31, 46);
            panel2.Name = "panel2";
            panel2.Size = new Size(294, 39);
            panel2.TabIndex = 12;
            // 
            // txtFullName
            // 
            txtFullName.BorderStyle = BorderStyle.None;
            txtFullName.Location = new Point(17, 9);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(262, 20);
            txtFullName.TabIndex = 0;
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
            label3.Size = new Size(101, 20);
            label3.TabIndex = 6;
            label3.Text = "Resident Type";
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
            // dgvRecentRegistrations
            // 
            dgvRecentRegistrations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentRegistrations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentRegistrations.Dock = DockStyle.Fill;
            dgvRecentRegistrations.Location = new Point(0, 344);
            dgvRecentRegistrations.Name = "dgvRecentRegistrations";
            dgvRecentRegistrations.RowHeadersWidth = 51;
            dgvRecentRegistrations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentRegistrations.Size = new Size(1499, 401);
            dgvRecentRegistrations.TabIndex = 7;
            dgvRecentRegistrations.CellClick += dgvRecentRegistrations_CellClick;
            dgvRecentRegistrations.CellContentClick += dgvRecentRegistrations_CellContentClick;
            // 
            // ucWalkInRegistration
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvRecentRegistrations);
            Controls.Add(panelForm);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucWalkInRegistration";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelActions.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentRegistrations).EndInit();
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
        private Panel panelForm;
        private ComboBox cmbResidentType;
        private Panel panel4;
        private TextBox txtAge;
        private Panel panel2;
        private TextBox txtFullName;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cmbGender;
        private DateTimePicker dtpBirthDate;
        private DataGridView dgvRecentRegistrations;
    }
}
