namespace Liloan_Nutrition_System
{
    partial class ucCompleteProfile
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
            btnUpdate = new Button();
            btnSave = new Button();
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
            panel3 = new Panel();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            panelForm.SuspendLayout();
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
            panel1.TabIndex = 5;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(462, 50);
            label1.TabIndex = 0;
            label1.Text = "COMPLETE YOUR PROFILE";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(btnUpdate);
            panelActions.Controls.Add(btnSave);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 81);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1499, 90);
            panelActions.TabIndex = 6;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(0, 123, 255);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(237, 18);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(175, 55);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Maroon;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(31, 18);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(175, 55);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save Profile";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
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
            panelForm.Size = new Size(1499, 243);
            panelForm.TabIndex = 7;
            panelForm.Paint += panelForm_Paint;
            // 
            // cmbResidentType
            // 
            cmbResidentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResidentType.FormattingEnabled = true;
            cmbResidentType.Items.AddRange(new object[] { "Child", "Pregnant", "Senior Citizen", "Regular" });
            cmbResidentType.Location = new Point(69, 155);
            cmbResidentType.Name = "cmbResidentType";
            cmbResidentType.Size = new Size(294, 28);
            cmbResidentType.TabIndex = 14;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(txtAge);
            panel4.Location = new Point(586, 149);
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
            panel2.Location = new Point(69, 48);
            panel2.Name = "panel2";
            panel2.Size = new Size(294, 39);
            panel2.TabIndex = 12;
            // 
            // txtFullName
            // 
            txtFullName.BorderStyle = BorderStyle.None;
            txtFullName.Location = new Point(17, 9);
            txtFullName.Name = "txtFullName";
            txtFullName.ReadOnly = true;
            txtFullName.Size = new Size(262, 20);
            txtFullName.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(586, 126);
            label6.Name = "label6";
            label6.Size = new Size(36, 20);
            label6.TabIndex = 8;
            label6.Text = "Age";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(412, 126);
            label5.Name = "label5";
            label5.Size = new Size(57, 20);
            label5.TabIndex = 7;
            label5.Text = "Gender";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(412, 25);
            label4.Name = "label4";
            label4.Size = new Size(70, 20);
            label4.TabIndex = 6;
            label4.Text = "Birthdate";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(69, 132);
            label3.Name = "label3";
            label3.Size = new Size(101, 20);
            label3.TabIndex = 6;
            label3.Text = "Resident Type";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(69, 25);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 5;
            label2.Text = "Full Name";
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(412, 155);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(131, 28);
            cmbGender.TabIndex = 4;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(412, 48);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(294, 27);
            dtpBirthDate.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 414);
            panel3.Name = "panel3";
            panel3.Size = new Size(1499, 331);
            panel3.TabIndex = 8;
            // 
            // ucCompleteProfile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel3);
            Controls.Add(panelForm);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucCompleteProfile";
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
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelActions;
        private Button btnSave;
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
        private Button btnUpdate;
        private Panel panel3;
    }
}
