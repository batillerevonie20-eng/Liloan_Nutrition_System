namespace Liloan_Nutrition_System
{
    partial class frmDashboard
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
            panelSidebar = new Panel();
            lblWelcome = new Label();
            navPanel = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            btnLogout = new Button();
            label1 = new Label();
            panelMain = new Panel();
            panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.DarkRed;
            panelSidebar.Controls.Add(lblWelcome);
            panelSidebar.Controls.Add(navPanel);
            panelSidebar.Controls.Add(pictureBox1);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Controls.Add(label1);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(267, 739);
            panelSidebar.TabIndex = 0;
            panelSidebar.Paint += panelSidebar_Paint;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(30, 293);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(84, 23);
            lblWelcome.TabIndex = 10;
            lblWelcome.Text = "Welcome";
            // 
            // navPanel
            // 
            navPanel.AutoScroll = true;
            navPanel.FlowDirection = FlowDirection.TopDown;
            navPanel.Location = new Point(8, 360);
            navPanel.Name = "navPanel";
            navPanel.Size = new Size(252, 456);
            navPanel.TabIndex = 9;
            navPanel.WrapContents = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Ph_Cebu_Liloan_Seal;
            pictureBox1.Location = new Point(52, 124);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(160, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom;
            btnLogout.BackColor = Color.DarkRed;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 677);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(261, 50);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(30, 24);
            label1.Name = "label1";
            label1.Size = new Size(210, 84);
            label1.TabIndex = 1;
            label1.Text = "  MUNICIPALITY OF\r\n          LILOAN -\r\nNUTRITION SYSTEM ";
            label1.Click += label1_Click;
            // 
            // panelMain
            // 
            panelMain.AutoScroll = true;
            panelMain.BackColor = Color.FromArgb(242, 242, 242);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(267, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1231, 739);
            panelMain.TabIndex = 1;
            panelMain.Paint += panelMain_Paint;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1498, 739);
            Controls.Add(panelMain);
            Controls.Add(panelSidebar);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "frmDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            WindowState = FormWindowState.Maximized;
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Label label1;
        private Panel panelMain;
        private Button btnLogout;
        private PictureBox pictureBox1;
        private FlowLayoutPanel navPanel;
        private Label lblWelcome;
    }
}