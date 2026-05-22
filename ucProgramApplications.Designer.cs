namespace Liloan_Nutrition_System
{
    partial class ucProgramApplications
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
            btnSave = new Button();
            panelForm = new Panel();
            panel2 = new Panel();
            txtRemarks = new TextBox();
            label2 = new Label();
            lblProgramName = new Label();
            lblResidentName = new Label();
            cmbStatus = new ComboBox();
            label3 = new Label();
            dgvApplications = new DataGridView();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            panelForm.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApplications).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1499, 81);
            panel1.TabIndex = 6;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(731, 50);
            label1.TabIndex = 0;
            label1.Text = "PROGRAM APPLICATIONS MANAGEMENT";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(btnClear);
            panelActions.Controls.Add(btnSave);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 81);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1499, 90);
            panelActions.TabIndex = 7;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(108, 117, 125);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(195, 16);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 55);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 123, 255);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(31, 16);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 55);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // panelForm
            // 
            panelForm.Controls.Add(panel2);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(lblProgramName);
            panelForm.Controls.Add(lblResidentName);
            panelForm.Controls.Add(cmbStatus);
            panelForm.Controls.Add(label3);
            panelForm.Dock = DockStyle.Top;
            panelForm.Location = new Point(0, 171);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(1499, 154);
            panelForm.TabIndex = 8;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(txtRemarks);
            panel2.Location = new Point(379, 89);
            panel2.Name = "panel2";
            panel2.Size = new Size(294, 45);
            panel2.TabIndex = 20;
            // 
            // txtRemarks
            // 
            txtRemarks.BorderStyle = BorderStyle.None;
            txtRemarks.Location = new Point(17, 9);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.ScrollBars = ScrollBars.Vertical;
            txtRemarks.Size = new Size(262, 25);
            txtRemarks.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(379, 66);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 19;
            label2.Text = "Remarks";
            // 
            // lblProgramName
            // 
            lblProgramName.AutoSize = true;
            lblProgramName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProgramName.Location = new Point(379, 28);
            lblProgramName.Name = "lblProgramName";
            lblProgramName.Size = new Size(137, 23);
            lblProgramName.TabIndex = 16;
            lblProgramName.Text = "Program Name:";
            // 
            // lblResidentName
            // 
            lblResidentName.AutoSize = true;
            lblResidentName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResidentName.Location = new Point(31, 28);
            lblResidentName.Name = "lblResidentName";
            lblResidentName.Size = new Size(84, 23);
            lblResidentName.TabIndex = 15;
            lblResidentName.Text = "Resident:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Pending", "Approved", "Rejected" });
            cmbStatus.Location = new Point(31, 89);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(294, 28);
            cmbStatus.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 66);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 6;
            label3.Text = "Status";
            // 
            // dgvApplications
            // 
            dgvApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApplications.Dock = DockStyle.Fill;
            dgvApplications.Location = new Point(0, 325);
            dgvApplications.Name = "dgvApplications";
            dgvApplications.RowHeadersWidth = 51;
            dgvApplications.Size = new Size(1499, 420);
            dgvApplications.TabIndex = 9;
            dgvApplications.CellClick += dgvApplications_CellClick;
            dgvApplications.CellContentClick += dgvApplications_CellContentClick;
            // 
            // ucProgramApplications
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvApplications);
            Controls.Add(panelForm);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucProgramApplications";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelActions.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApplications).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelActions;
        private Button btnClear;
        private Button btnSave;
        private Panel panelForm;
        private Panel panel2;
        private TextBox txtRemarks;
        private Label label2;
        private Label lblProgramName;
        private Label lblResidentName;
        private ComboBox cmbStatus;
        private Label label3;
        private DataGridView dgvApplications;
    }
}
