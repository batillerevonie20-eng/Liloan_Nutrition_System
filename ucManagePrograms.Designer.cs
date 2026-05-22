namespace Liloan_Nutrition_System
{
    partial class ucManagePrograms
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
            btnSave = new Button();
            panelForm = new Panel();
            label6 = new Label();
            dtpEndDate = new DateTimePicker();
            label3 = new Label();
            rtbDescription = new RichTextBox();
            panel2 = new Panel();
            txtProgramName = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            cmbStatus = new ComboBox();
            dtpStartDate = new DateTimePicker();
            dgvPrograms = new DataGridView();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            panelForm.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrograms).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1499, 81);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(390, 50);
            label1.TabIndex = 0;
            label1.Text = "MANAGE PROGRAMS";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(btnClear);
            panelActions.Controls.Add(btnDelete);
            panelActions.Controls.Add(btnUpdate);
            panelActions.Controls.Add(btnSave);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 81);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1499, 90);
            panelActions.TabIndex = 3;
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
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(31, 18);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 55);
            btnSave.TabIndex = 0;
            btnSave.Text = "Add";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnAdd_Click;
            // 
            // panelForm
            // 
            panelForm.Controls.Add(label6);
            panelForm.Controls.Add(dtpEndDate);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(rtbDescription);
            panelForm.Controls.Add(panel2);
            panelForm.Controls.Add(label5);
            panelForm.Controls.Add(label4);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(cmbStatus);
            panelForm.Controls.Add(dtpStartDate);
            panelForm.Dock = DockStyle.Top;
            panelForm.Location = new Point(0, 171);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(1499, 173);
            panelForm.TabIndex = 4;
            panelForm.Paint += panelForm_Paint;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(188, 99);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 16;
            label6.Text = "End Date";
            // 
            // dtpEndDate
            // 
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(188, 122);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(137, 27);
            dtpEndDate.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(360, 23);
            label3.Name = "label3";
            label3.Size = new Size(85, 20);
            label3.TabIndex = 14;
            label3.Text = "Description\r\n";
            // 
            // rtbDescription
            // 
            rtbDescription.Location = new Point(360, 46);
            rtbDescription.Name = "rtbDescription";
            rtbDescription.Size = new Size(363, 106);
            rtbDescription.TabIndex = 13;
            rtbDescription.Text = "";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(txtProgramName);
            panel2.Location = new Point(31, 46);
            panel2.Name = "panel2";
            panel2.Size = new Size(294, 39);
            panel2.TabIndex = 12;
            // 
            // txtProgramName
            // 
            txtProgramName.BorderStyle = BorderStyle.None;
            txtProgramName.Location = new Point(17, 9);
            txtProgramName.Name = "txtProgramName";
            txtProgramName.Size = new Size(262, 20);
            txtProgramName.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(758, 101);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 7;
            label5.Text = "Status";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 99);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 6;
            label4.Text = "Start Date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 23);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 5;
            label2.Text = "Program Name";
            // 
            // cmbStatus
            // 
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Active", "Completed", "Draft" });
            cmbStatus.Location = new Point(758, 124);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(131, 28);
            cmbStatus.TabIndex = 4;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(31, 122);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(137, 27);
            dtpStartDate.TabIndex = 1;
            // 
            // dgvPrograms
            // 
            dgvPrograms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrograms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrograms.Dock = DockStyle.Fill;
            dgvPrograms.Location = new Point(0, 344);
            dgvPrograms.Name = "dgvPrograms";
            dgvPrograms.ReadOnly = true;
            dgvPrograms.RowHeadersWidth = 51;
            dgvPrograms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrograms.Size = new Size(1499, 401);
            dgvPrograms.TabIndex = 5;
            dgvPrograms.CellClick += dgvPrograms_CellClick;
            dgvPrograms.CellContentClick += dgvPrograms_CellContentClick;
            dgvPrograms.DataBindingComplete += dgvPrograms_DataBindingComplete;
            // 
            // ucManagePrograms
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvPrograms);
            Controls.Add(panelForm);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucManagePrograms";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelActions.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrograms).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelActions;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnSave;
        private Panel panelForm;
        private RichTextBox rtbDescription;
        private Panel panel2;
        private TextBox txtProgramName;
        private Label label5;
        private Label label4;
        private Label label2;
        private ComboBox cmbStatus;
        private DateTimePicker dtpStartDate;
        private Label label3;
        private DataGridView dgvPrograms;
        private Label label6;
        private DateTimePicker dtpEndDate;
    }
}
