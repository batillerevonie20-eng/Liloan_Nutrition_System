namespace Liloan_Nutrition_System
{
    partial class ucMayorApprovals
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
            panel2 = new Panel();
            txtRemarks = new TextBox();
            label2 = new Label();
            btnDeny = new Button();
            btnApprove = new Button();
            dgvPendingRequests = new DataGridView();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPendingRequests).BeginInit();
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
            label1.Size = new Size(559, 50);
            label1.TabIndex = 0;
            label1.Text = "PENDING RESOURCE REQUESTS";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(panel2);
            panelActions.Controls.Add(label2);
            panelActions.Controls.Add(btnDeny);
            panelActions.Controls.Add(btnApprove);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 81);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1499, 90);
            panelActions.TabIndex = 6;
            panelActions.Paint += panelActions_Paint;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(txtRemarks);
            panel2.Location = new Point(367, 34);
            panel2.Name = "panel2";
            panel2.Size = new Size(294, 39);
            panel2.TabIndex = 18;
            // 
            // txtRemarks
            // 
            txtRemarks.BorderStyle = BorderStyle.None;
            txtRemarks.Location = new Point(17, 9);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.ScrollBars = ScrollBars.Vertical;
            txtRemarks.Size = new Size(262, 19);
            txtRemarks.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(367, 11);
            label2.Name = "label2";
            label2.Size = new Size(244, 20);
            label2.TabIndex = 17;
            label2.Text = "Mayor's Remarks/Reason for Denial";
            // 
            // btnDeny
            // 
            btnDeny.BackColor = Color.FromArgb(220, 53, 69);
            btnDeny.FlatStyle = FlatStyle.Flat;
            btnDeny.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeny.ForeColor = Color.White;
            btnDeny.Location = new Point(200, 18);
            btnDeny.Name = "btnDeny";
            btnDeny.Size = new Size(130, 55);
            btnDeny.TabIndex = 4;
            btnDeny.Text = "Deny";
            btnDeny.UseVisualStyleBackColor = false;
            btnDeny.Click += btnDeny_Click;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.FromArgb(40, 167, 69);
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnApprove.ForeColor = Color.White;
            btnApprove.Location = new Point(31, 18);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(130, 55);
            btnApprove.TabIndex = 0;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // dgvPendingRequests
            // 
            dgvPendingRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPendingRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPendingRequests.Dock = DockStyle.Fill;
            dgvPendingRequests.Location = new Point(0, 171);
            dgvPendingRequests.Name = "dgvPendingRequests";
            dgvPendingRequests.ReadOnly = true;
            dgvPendingRequests.RowHeadersWidth = 51;
            dgvPendingRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPendingRequests.Size = new Size(1499, 574);
            dgvPendingRequests.TabIndex = 7;
            dgvPendingRequests.CellClick += dgvPendingRequests_CellClick;
            dgvPendingRequests.CellContentClick += dgvPendingRequests_CellContentClick;
            // 
            // ucMayorApprovals
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvPendingRequests);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucMayorApprovals";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelActions.ResumeLayout(false);
            panelActions.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPendingRequests).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelActions;
        private Button btnDeny;
        private Button btnApprove;
        private DataGridView dgvPendingRequests;
        private Panel panel2;
        private TextBox txtRemarks;
        private Label label2;
    }
}
