namespace Liloan_Nutrition_System
{
    partial class ucFeeding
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
            panelContainer = new Panel();
            dgvFeeding = new DataGridView();
            panel1 = new Panel();
            panel4 = new Panel();
            txtBarangay = new TextBox();
            label3 = new Label();
            panel3 = new Panel();
            txtFeedingID = new TextBox();
            cmbProgramNames = new ComboBox();
            panel6 = new Panel();
            txtName = new TextBox();
            panel5 = new Panel();
            txtChildID = new TextBox();
            label8 = new Label();
            label5 = new Label();
            label2 = new Label();
            panelActions = new Panel();
            btnViewPrograms = new Button();
            btnAddProgram = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            panel2 = new Panel();
            label1 = new Label();
            panelContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFeeding).BeginInit();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panelActions.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panelContainer
            // 
            panelContainer.Controls.Add(dgvFeeding);
            panelContainer.Controls.Add(panel1);
            panelContainer.Controls.Add(panelActions);
            panelContainer.Controls.Add(panel2);
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 0);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(1499, 745);
            panelContainer.TabIndex = 0;
            // 
            // dgvFeeding
            // 
            dgvFeeding.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFeeding.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFeeding.Dock = DockStyle.Fill;
            dgvFeeding.Location = new Point(0, 344);
            dgvFeeding.MultiSelect = false;
            dgvFeeding.Name = "dgvFeeding";
            dgvFeeding.RowHeadersWidth = 51;
            dgvFeeding.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFeeding.Size = new Size(1499, 401);
            dgvFeeding.TabIndex = 5;
            dgvFeeding.CellClick += dgvFeeding_CellClick;
            dgvFeeding.CellContentClick += dgvFeeding_CellContentClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(cmbProgramNames);
            panel1.Controls.Add(panel6);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 171);
            panel1.Name = "panel1";
            panel1.Size = new Size(1499, 173);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(txtBarangay);
            panel4.Location = new Point(360, 46);
            panel4.Name = "panel4";
            panel4.Size = new Size(294, 39);
            panel4.TabIndex = 38;
            // 
            // txtBarangay
            // 
            txtBarangay.BorderStyle = BorderStyle.None;
            txtBarangay.Location = new Point(17, 9);
            txtBarangay.Name = "txtBarangay";
            txtBarangay.Size = new Size(262, 20);
            txtBarangay.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(360, 23);
            label3.Name = "label3";
            label3.Size = new Size(71, 20);
            label3.TabIndex = 39;
            label3.Text = "Barangay";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(txtFeedingID);
            panel3.Location = new Point(505, 118);
            panel3.Name = "panel3";
            panel3.Size = new Size(120, 39);
            panel3.TabIndex = 39;
            panel3.Visible = false;
            // 
            // txtFeedingID
            // 
            txtFeedingID.BorderStyle = BorderStyle.None;
            txtFeedingID.Location = new Point(17, 9);
            txtFeedingID.Name = "txtFeedingID";
            txtFeedingID.Size = new Size(87, 20);
            txtFeedingID.TabIndex = 0;
            // 
            // cmbProgramNames
            // 
            cmbProgramNames.FormattingEnabled = true;
            cmbProgramNames.Location = new Point(180, 124);
            cmbProgramNames.Name = "cmbProgramNames";
            cmbProgramNames.Size = new Size(274, 28);
            cmbProgramNames.TabIndex = 41;
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(txtName);
            panel6.Location = new Point(31, 46);
            panel6.Name = "panel6";
            panel6.Size = new Size(294, 39);
            panel6.TabIndex = 29;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.None;
            txtName.Location = new Point(17, 9);
            txtName.Name = "txtName";
            txtName.Size = new Size(262, 20);
            txtName.TabIndex = 0;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(txtChildID);
            panel5.Location = new Point(31, 118);
            panel5.Name = "panel5";
            panel5.Size = new Size(120, 39);
            panel5.TabIndex = 38;
            // 
            // txtChildID
            // 
            txtChildID.BorderStyle = BorderStyle.None;
            txtChildID.Location = new Point(17, 9);
            txtChildID.Name = "txtChildID";
            txtChildID.Size = new Size(87, 20);
            txtChildID.TabIndex = 0;
            txtChildID.TextChanged += txtChildID_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(31, 23);
            label8.Name = "label8";
            label8.Size = new Size(76, 20);
            label8.TabIndex = 37;
            label8.Text = "Full Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 95);
            label5.Name = "label5";
            label5.Size = new Size(62, 20);
            label5.TabIndex = 33;
            label5.Text = "Child ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(180, 95);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 28;
            label2.Text = "Program Name";
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(btnViewPrograms);
            panelActions.Controls.Add(btnAddProgram);
            panelActions.Controls.Add(btnClear);
            panelActions.Controls.Add(btnDelete);
            panelActions.Controls.Add(btnUpdate);
            panelActions.Controls.Add(btnAdd);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 81);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1499, 90);
            panelActions.TabIndex = 1;
            // 
            // btnViewPrograms
            // 
            btnViewPrograms.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewPrograms.BackColor = Color.Maroon;
            btnViewPrograms.FlatStyle = FlatStyle.Flat;
            btnViewPrograms.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewPrograms.ForeColor = Color.White;
            btnViewPrograms.Location = new Point(1286, 18);
            btnViewPrograms.Name = "btnViewPrograms";
            btnViewPrograms.Size = new Size(194, 55);
            btnViewPrograms.TabIndex = 12;
            btnViewPrograms.Text = "View Programs";
            btnViewPrograms.UseVisualStyleBackColor = false;
            btnViewPrograms.Click += button1_Click_1;
            // 
            // btnAddProgram
            // 
            btnAddProgram.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddProgram.BackColor = Color.Maroon;
            btnAddProgram.FlatStyle = FlatStyle.Flat;
            btnAddProgram.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddProgram.ForeColor = Color.White;
            btnAddProgram.Location = new Point(1086, 18);
            btnAddProgram.Name = "btnAddProgram";
            btnAddProgram.Size = new Size(194, 55);
            btnAddProgram.TabIndex = 11;
            btnAddProgram.Text = "Add New Program";
            btnAddProgram.UseVisualStyleBackColor = false;
            btnAddProgram.Click += button1_Click;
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
            btnClear.TabIndex = 9;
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
            btnDelete.TabIndex = 10;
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
            btnUpdate.TabIndex = 8;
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
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1499, 81);
            panel2.TabIndex = 0;
            panel2.Paint += panel2_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(171, 50);
            label1.TabIndex = 1;
            label1.Text = "FEEDING";
            // 
            // ucFeeding
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelContainer);
            Name = "ucFeeding";
            Size = new Size(1499, 745);
            panelContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFeeding).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panelActions.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContainer;
        private Panel panel2;
        private Label label1;
        private Panel panelActions;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private Panel panel1;
        private Label label5;
        private TextBox txtStatus;
        private Label label2;
        private DataGridView dgvFeeding;
        private Label label8;
        private Panel panel5;
        private TextBox txtChildID;
        private Panel panel6;
        private TextBox txtName;
        private Button btnAddProgram;
        private ComboBox cmbProgramNames;
        private Panel panel3;
        private TextBox txtFeedingID;
        private Button btnViewPrograms;
        private Panel panel4;
        private TextBox txtBarangay;
        private Label label3;
    }
}
