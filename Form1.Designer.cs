namespace Liloan_Nutrition_System
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            btnClose = new Button();
            pictureBox1 = new PictureBox();
            panelContainer = new Panel();
            btnResidentLogin = new Button();
            label7 = new Label();
            label6 = new Label();
            pnlPasswordContainer = new Panel();
            txtPassword = new TextBox();
            pnlUserContainer = new Panel();
            txtUsername = new TextBox();
            pictureBox2 = new PictureBox();
            btnLogin = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelContainer.SuspendLayout();
            pnlPasswordContainer.SuspendLayout();
            pnlUserContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(248, 486);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(130, 45);
            btnClose.TabIndex = 0;
            btnClose.Text = "Exit";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += button2_Click;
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
            // panelContainer
            // 
            panelContainer.Anchor = AnchorStyles.None;
            panelContainer.BackColor = Color.White;
            panelContainer.Controls.Add(btnResidentLogin);
            panelContainer.Controls.Add(btnClose);
            panelContainer.Controls.Add(label7);
            panelContainer.Controls.Add(pictureBox1);
            panelContainer.Controls.Add(label6);
            panelContainer.Controls.Add(pnlPasswordContainer);
            panelContainer.Controls.Add(pnlUserContainer);
            panelContainer.Controls.Add(pictureBox2);
            panelContainer.Controls.Add(btnLogin);
            panelContainer.Controls.Add(label4);
            panelContainer.Controls.Add(label3);
            panelContainer.Controls.Add(label2);
            panelContainer.Location = new Point(134, 43);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(1200, 650);
            panelContainer.TabIndex = 1;
            panelContainer.Paint += panelContainer_Paint;
            // 
            // btnResidentLogin
            // 
            btnResidentLogin.BackColor = Color.Maroon;
            btnResidentLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResidentLogin.ForeColor = Color.White;
            btnResidentLogin.Location = new Point(58, 560);
            btnResidentLogin.Name = "btnResidentLogin";
            btnResidentLogin.Size = new Size(320, 52);
            btnResidentLogin.TabIndex = 11;
            btnResidentLogin.Text = "New Resident? Register Here";
            btnResidentLogin.UseVisualStyleBackColor = false;
            btnResidentLogin.Click += btnResidentLogin_Click;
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
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(125, 48);
            label6.Name = "label6";
            label6.Size = new Size(327, 20);
            label6.TabIndex = 9;
            label6.Text = "Barangay Nutrition Services & Application System\r\n";
            // 
            // pnlPasswordContainer
            // 
            pnlPasswordContainer.Controls.Add(txtPassword);
            pnlPasswordContainer.Location = new Point(58, 390);
            pnlPasswordContainer.Name = "pnlPasswordContainer";
            pnlPasswordContainer.Size = new Size(320, 45);
            pnlPasswordContainer.TabIndex = 8;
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
            // pnlUserContainer
            // 
            pnlUserContainer.Controls.Add(txtUsername);
            pnlUserContainer.Location = new Point(58, 313);
            pnlUserContainer.Name = "pnlUserContainer";
            pnlUserContainer.Size = new Size(320, 45);
            pnlUserContainer.TabIndex = 7;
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
            // btnLogin
            // 
            btnLogin.BackColor = Color.LemonChiffon;
            btnLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(58, 486);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(130, 45);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(58, 367);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 3;
            label4.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(58, 290);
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
            label2.Size = new Size(321, 108);
            label2.TabIndex = 0;
            label2.Text = "Welcome Back, \r\nUser!";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1495, 746);
            Controls.Add(panelContainer);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Load += frmLogin_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelContainer.ResumeLayout(false);
            panelContainer.PerformLayout();
            pnlPasswordContainer.ResumeLayout(false);
            pnlPasswordContainer.PerformLayout();
            pnlUserContainer.ResumeLayout(false);
            pnlUserContainer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelContainer;
        private Label label3;
        private Label label2;
        private Button btnLogin;
        private TextBox txtPassword;
        private Label label4;
        private TextBox txtUsername;
        private Button btnClose;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Panel pnlUserContainer;
        private Panel pnlPasswordContainer;
        private Label label6;
        private Label label7;
        private Button btnResidentLogin;
    }
}
