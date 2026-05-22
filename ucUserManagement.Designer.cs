namespace Liloan_Nutrition_System
{
    partial class ucUserManagement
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
            btnSaveUser = new Button();
            dgvCaptains = new DataGridView();
            panelForm = new Panel();
            panel3 = new Panel();
            panel6 = new Panel();
            txtPassword = new TextBox();
            label9 = new Label();
            panel5 = new Panel();
            txtUsername = new TextBox();
            label8 = new Label();
            comboBarangay = new ComboBox();
            panel4 = new Panel();
            txtFullName = new TextBox();
            label5 = new Label();
            label6 = new Label();
            cmbBarangay = new ComboBox();
            panel2 = new Panel();
            txtName = new TextBox();
            cmbSortBarangay = new ComboBox();
            label7 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCaptains).BeginInit();
            panelForm.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel2.SuspendLayout();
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
            label1.Size = new Size(546, 50);
            label1.TabIndex = 0;
            label1.Text = "REGISTER BARANGAY CAPTAIN\r\n";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(btnClear);
            panelActions.Controls.Add(btnDelete);
            panelActions.Controls.Add(btnUpdate);
            panelActions.Controls.Add(btnSaveUser);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 81);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1499, 90);
            panelActions.TabIndex = 2;
            panelActions.Paint += panelActions_Paint;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(108, 117, 125);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(576, 18);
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
            btnDelete.Location = new Point(406, 18);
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
            btnUpdate.Location = new Point(241, 18);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(130, 55);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSaveUser
            // 
            btnSaveUser.BackColor = Color.FromArgb(40, 167, 69);
            btnSaveUser.FlatStyle = FlatStyle.Flat;
            btnSaveUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveUser.ForeColor = Color.White;
            btnSaveUser.Location = new Point(31, 18);
            btnSaveUser.Name = "btnSaveUser";
            btnSaveUser.Size = new Size(168, 55);
            btnSaveUser.TabIndex = 0;
            btnSaveUser.Text = "Register Captain";
            btnSaveUser.UseVisualStyleBackColor = false;
            btnSaveUser.Click += btnSaveUser_Click;
            // 
            // dgvCaptains
            // 
            dgvCaptains.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCaptains.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCaptains.Dock = DockStyle.Fill;
            dgvCaptains.Location = new Point(0, 171);
            dgvCaptains.Name = "dgvCaptains";
            dgvCaptains.RowHeadersWidth = 51;
            dgvCaptains.Size = new Size(1499, 574);
            dgvCaptains.TabIndex = 3;
            dgvCaptains.CellClick += dgvCaptains_CellClick;
            // 
            // panelForm
            // 
            panelForm.Controls.Add(panel3);
            panelForm.Controls.Add(cmbBarangay);
            panelForm.Controls.Add(panel2);
            panelForm.Controls.Add(cmbSortBarangay);
            panelForm.Controls.Add(label7);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(label2);
            panelForm.Dock = DockStyle.Top;
            panelForm.Location = new Point(0, 171);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(1499, 173);
            panelForm.TabIndex = 4;
            // 
            // panel3
            // 
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(comboBarangay);
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label6);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1499, 173);
            panel3.TabIndex = 15;
            panel3.Paint += panel3_Paint;
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(txtPassword);
            panel6.Location = new Point(367, 116);
            panel6.Name = "panel6";
            panel6.Size = new Size(294, 39);
            panel6.TabIndex = 16;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Location = new Point(17, 9);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(262, 20);
            txtPassword.TabIndex = 0;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(367, 93);
            label9.Name = "label9";
            label9.Size = new Size(117, 20);
            label9.TabIndex = 15;
            label9.Text = "Assign Password";
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(txtUsername);
            panel5.Location = new Point(367, 46);
            panel5.Name = "panel5";
            panel5.Size = new Size(294, 39);
            panel5.TabIndex = 14;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Location = new Point(17, 9);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(262, 20);
            txtUsername.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(367, 23);
            label8.Name = "label8";
            label8.Size = new Size(122, 20);
            label8.TabIndex = 13;
            label8.Text = "Assign Username";
            // 
            // comboBarangay
            // 
            comboBarangay.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBarangay.FormattingEnabled = true;
            comboBarangay.Items.AddRange(new object[] { "Cabadiangan", "Calero", "Catarman", "Cotcot", "Jubay", "Lataban", "Mulao", "Poblacion", "San Roque", "San Vicente", "Santa Cruz", "Tabla", "Tayud", "Yati" });
            comboBarangay.Location = new Point(31, 116);
            comboBarangay.Name = "comboBarangay";
            comboBarangay.Size = new Size(294, 28);
            comboBarangay.TabIndex = 14;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(txtFullName);
            panel4.Location = new Point(31, 46);
            panel4.Name = "panel4";
            panel4.Size = new Size(294, 39);
            panel4.TabIndex = 12;
            // 
            // txtFullName
            // 
            txtFullName.BorderStyle = BorderStyle.None;
            txtFullName.Location = new Point(17, 9);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(262, 20);
            txtFullName.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 93);
            label5.Name = "label5";
            label5.Size = new Size(71, 20);
            label5.TabIndex = 6;
            label5.Text = "Barangay";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(31, 23);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 5;
            label6.Text = "Full Name";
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
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(1234, 92);
            label7.Name = "label7";
            label7.Size = new Size(122, 20);
            label7.TabIndex = 10;
            label7.Text = "Sort by barangay";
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
            // ucUserManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelForm);
            Controls.Add(dgvCaptains);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucUserManagement";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCaptains).EndInit();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelActions;
        private Button btnSaveUser;
        private DataGridView dgvCaptains;
        private Panel panelForm;
        private Panel panel3;
        private Panel panel6;
        private TextBox txtPassword;
        private Label label9;
        private Panel panel5;
        private TextBox txtUsername;
        private Label label8;
        private ComboBox comboBarangay;
        private Panel panel4;
        private TextBox txtFullName;
        private Label label5;
        private Label label6;
        private ComboBox cmbBarangay;
        private Panel panel2;
        private TextBox txtName;
        private ComboBox cmbSortBarangay;
        private Label label7;
        private Label label3;
        private Label label2;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
    }
}
