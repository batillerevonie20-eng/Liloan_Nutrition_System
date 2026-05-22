namespace Liloan_Nutrition_System
{
    partial class frmAccountCreation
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAccountCreation));
            panelContainer = new Panel();
            btnBack = new Button();
            cmbBarangay = new ComboBox();
            comboBarangayFilter = new Label();
            panel1 = new Panel();
            txtFullName = new TextBox();
            label1 = new Label();
            label7 = new Label();
            pictureBox1 = new PictureBox();
            label6 = new Label();
            panel3 = new Panel();
            txtPassword = new TextBox();
            panel2 = new Panel();
            txtUsername = new TextBox();
            pictureBox2 = new PictureBox();
            btnRegister = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panelContainer.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panelContainer
            // 
            panelContainer.Anchor = AnchorStyles.None;
            panelContainer.BackColor = Color.White;
            panelContainer.Controls.Add(btnBack);
            panelContainer.Controls.Add(cmbBarangay);
            panelContainer.Controls.Add(comboBarangayFilter);
            panelContainer.Controls.Add(panel1);
            panelContainer.Controls.Add(label1);
            panelContainer.Controls.Add(label7);
            panelContainer.Controls.Add(pictureBox1);
            panelContainer.Controls.Add(label6);
            panelContainer.Controls.Add(panel3);
            panelContainer.Controls.Add(panel2);
            panelContainer.Controls.Add(pictureBox2);
            panelContainer.Controls.Add(btnRegister);
            panelContainer.Controls.Add(label4);
            panelContainer.Controls.Add(label3);
            panelContainer.Controls.Add(label2);
            panelContainer.Location = new Point(147, 48);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(1200, 650);
            panelContainer.TabIndex = 2;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Maroon;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(248, 536);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(130, 45);
            btnBack.TabIndex = 19;
            btnBack.Text = "Back to Login";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // cmbBarangay
            // 
            cmbBarangay.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBarangay.FormattingEnabled = true;
            cmbBarangay.Location = new Point(58, 465);
            cmbBarangay.Name = "cmbBarangay";
            cmbBarangay.Size = new Size(320, 28);
            cmbBarangay.TabIndex = 18;
            // 
            // comboBarangayFilter
            // 
            comboBarangayFilter.AutoSize = true;
            comboBarangayFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBarangayFilter.Location = new Point(58, 442);
            comboBarangayFilter.Name = "comboBarangayFilter";
            comboBarangayFilter.Size = new Size(75, 20);
            comboBarangayFilter.TabIndex = 17;
            comboBarangayFilter.Text = "Barangay";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtFullName);
            panel1.Location = new Point(58, 234);
            panel1.Name = "panel1";
            panel1.Size = new Size(320, 45);
            panel1.TabIndex = 9;
            // 
            // txtFullName
            // 
            txtFullName.BorderStyle = BorderStyle.None;
            txtFullName.Location = new Point(15, 12);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(280, 20);
            txtFullName.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(58, 211);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 8;
            label1.Text = "FullName";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(125, 68);
            label7.Name = "label7";
            label7.Size = new Size(152, 20);
            label7.TabIndex = 10;
            label7.Text = "Municipality of Liloan\r\n";
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.Image = Properties.Resources.Ph_Cebu_Liloan_Seal;
            pictureBox1.Location = new Point(48, 36);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(71, 68);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(125, 48);
            label6.Name = "label6";
            label6.Size = new Size(277, 20);
            label6.TabIndex = 9;
            label6.Text = "Barangay Nutrition Management System";
            // 
            // panel3
            // 
            panel3.Controls.Add(txtPassword);
            panel3.Location = new Point(58, 382);
            panel3.Name = "panel3";
            panel3.Size = new Size(320, 45);
            panel3.TabIndex = 8;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Location = new Point(15, 12);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(280, 20);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtUsername);
            panel2.Location = new Point(58, 305);
            panel2.Name = "panel2";
            panel2.Size = new Size(320, 45);
            panel2.TabIndex = 7;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Location = new Point(15, 12);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(280, 20);
            txtUsername.TabIndex = 2;
            // 
            // pictureBox2
            // 
            pictureBox2.Dock = DockStyle.Right;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(600, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(600, 650);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.LemonChiffon;
            btnRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.Location = new Point(58, 536);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(130, 45);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "REGISTER";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(58, 359);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 3;
            label4.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(58, 282);
            label3.Name = "label3";
            label3.Size = new Size(80, 20);
            label3.TabIndex = 1;
            label3.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(48, 137);
            label2.Name = "label2";
            label2.Size = new Size(406, 54);
            label2.TabIndex = 0;
            label2.Text = "Create Your Account\r\n";
            // 
            // frmAccountCreation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1495, 746);
            Controls.Add(panelContainer);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmAccountCreation";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AccountCreation";
            WindowState = FormWindowState.Maximized;
            Load += frmAccountCreation_Load_1;
            panelContainer.ResumeLayout(false);
            panelContainer.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContainer;
        private Button btnResidentLogin;
        private Label label7;
        private PictureBox pictureBox1;
        private Label label6;
        private Panel panel3;
        private TextBox txtPassword;
        private Panel panel2;
        private TextBox txtUsername;
        private PictureBox pictureBox2;
        private Button btnRegister;
        private Label label4;
        private Label label3;
        private Label label2;
        private Panel panel1;
        private TextBox txtFullName;
        private Label label1;
        private Button btnBack;
        private ComboBox cmbBarangay;
        private Label comboBarangayFilter;
    }
}