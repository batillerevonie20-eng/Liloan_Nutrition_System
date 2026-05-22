namespace Liloan_Nutrition_System
{
    partial class ucManageAppointments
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
            btnCancelAppt = new Button();
            btnUpdate = new Button();
            panelForm = new Panel();
            lblServiceType = new Label();
            panel2 = new Panel();
            txtRemarks = new TextBox();
            label2 = new Label();
            lblCurrentDate = new Label();
            lblResidentName = new Label();
            cmbStatus = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            dtpReschedule = new DateTimePicker();
            dgvAppointments = new DataGridView();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            panelForm.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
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
            label1.Size = new Size(466, 50);
            label1.TabIndex = 0;
            label1.Text = "MANAGE APPOINTMENTS";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(btnClear);
            panelActions.Controls.Add(btnCancelAppt);
            panelActions.Controls.Add(btnUpdate);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 81);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1499, 90);
            panelActions.TabIndex = 6;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(108, 117, 125);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(366, 16);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 55);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnCancelAppt
            // 
            btnCancelAppt.BackColor = Color.FromArgb(220, 53, 69);
            btnCancelAppt.FlatStyle = FlatStyle.Flat;
            btnCancelAppt.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelAppt.ForeColor = Color.White;
            btnCancelAppt.Location = new Point(196, 16);
            btnCancelAppt.Name = "btnCancelAppt";
            btnCancelAppt.Size = new Size(130, 55);
            btnCancelAppt.TabIndex = 2;
            btnCancelAppt.Text = "Cancel";
            btnCancelAppt.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(0, 123, 255);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(31, 16);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(130, 55);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // panelForm
            // 
            panelForm.Controls.Add(lblServiceType);
            panelForm.Controls.Add(panel2);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(lblCurrentDate);
            panelForm.Controls.Add(lblResidentName);
            panelForm.Controls.Add(cmbStatus);
            panelForm.Controls.Add(label4);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(dtpReschedule);
            panelForm.Dock = DockStyle.Top;
            panelForm.Location = new Point(0, 171);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(1499, 142);
            panelForm.TabIndex = 7;
            // 
            // lblServiceType
            // 
            lblServiceType.AutoSize = true;
            lblServiceType.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServiceType.Location = new Point(514, 28);
            lblServiceType.Name = "lblServiceType";
            lblServiceType.Size = new Size(73, 23);
            lblServiceType.TabIndex = 21;
            lblServiceType.Text = "Service:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(txtRemarks);
            panel2.Location = new Point(814, 48);
            panel2.Name = "panel2";
            panel2.Size = new Size(294, 69);
            panel2.TabIndex = 20;
            // 
            // txtRemarks
            // 
            txtRemarks.BorderStyle = BorderStyle.None;
            txtRemarks.Location = new Point(17, 9);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.ScrollBars = ScrollBars.Vertical;
            txtRemarks.Size = new Size(262, 45);
            txtRemarks.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(814, 25);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 19;
            label2.Text = "Remarks";
            // 
            // lblCurrentDate
            // 
            lblCurrentDate.AutoSize = true;
            lblCurrentDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentDate.Location = new Point(259, 28);
            lblCurrentDate.Name = "lblCurrentDate";
            lblCurrentDate.Size = new Size(119, 23);
            lblCurrentDate.TabIndex = 16;
            lblCurrentDate.Text = "Current Date:";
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
            cmbStatus.Location = new Point(31, 89);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(294, 28);
            cmbStatus.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(379, 66);
            label4.Name = "label4";
            label4.Size = new Size(120, 20);
            label4.TabIndex = 6;
            label4.Text = "Reschedule Date";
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
            // dtpReschedule
            // 
            dtpReschedule.Format = DateTimePickerFormat.Short;
            dtpReschedule.Location = new Point(379, 89);
            dtpReschedule.Name = "dtpReschedule";
            dtpReschedule.Size = new Size(274, 27);
            dtpReschedule.TabIndex = 1;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Dock = DockStyle.Fill;
            dgvAppointments.Location = new Point(0, 313);
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.RowHeadersWidth = 51;
            dgvAppointments.Size = new Size(1499, 432);
            dgvAppointments.TabIndex = 8;
            dgvAppointments.CellClick += dgvAppointments_CellClick;
            dgvAppointments.CellContentClick += dgvAppointments_CellContentClick;
            // 
            // ucManageAppointments
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvAppointments);
            Controls.Add(panelForm);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucManageAppointments";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelActions.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelActions;
        private Button btnClear;
        private Button btnCancelAppt;
        private Button btnUpdate;
        private Panel panelForm;
        private Label lblCurrentDate;
        private Label lblResidentName;
        private ComboBox cmbStatus;
        private Label label4;
        private Label label3;
        private DateTimePicker dtpReschedule;
        private Panel panel2;
        private TextBox txtRemarks;
        private Label label2;
        private DataGridView dgvAppointments;
        private Label lblServiceType;
    }
}
