namespace Liloan_Nutrition_System
{
    partial class ucBookAppointment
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
            label3 = new Label();
            cmbTime = new ComboBox();
            label2 = new Label();
            cmbService = new ComboBox();
            btnBook = new Button();
            dtpDate = new DateTimePicker();
            label6 = new Label();
            dgvMyStatus = new DataGridView();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyStatus).BeginInit();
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
            label1.Size = new Size(390, 50);
            label1.TabIndex = 0;
            label1.Text = "BOOK APPOINTMENT";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(label3);
            panelActions.Controls.Add(cmbTime);
            panelActions.Controls.Add(label2);
            panelActions.Controls.Add(cmbService);
            panelActions.Controls.Add(btnBook);
            panelActions.Controls.Add(dtpDate);
            panelActions.Controls.Add(label6);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 81);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1499, 196);
            panelActions.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(379, 29);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 10;
            label3.Text = "Time";
            // 
            // cmbTime
            // 
            cmbTime.FormattingEnabled = true;
            cmbTime.Location = new Point(426, 26);
            cmbTime.Name = "cmbTime";
            cmbTime.Size = new Size(215, 28);
            cmbTime.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 79);
            label2.Name = "label2";
            label2.Size = new Size(121, 20);
            label2.TabIndex = 8;
            label2.Text = "Service Selection";
            // 
            // cmbService
            // 
            cmbService.FormattingEnabled = true;
            cmbService.Location = new Point(161, 76);
            cmbService.Name = "cmbService";
            cmbService.Size = new Size(170, 28);
            cmbService.TabIndex = 7;
            // 
            // btnBook
            // 
            btnBook.BackColor = Color.FromArgb(40, 167, 69);
            btnBook.FlatStyle = FlatStyle.Flat;
            btnBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBook.ForeColor = Color.White;
            btnBook.Location = new Point(34, 121);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(151, 55);
            btnBook.TabIndex = 0;
            btnBook.Text = "Book";
            btnBook.UseVisualStyleBackColor = false;
            btnBook.Click += btnBook_Click;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(81, 27);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(250, 27);
            dtpDate.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(34, 32);
            label6.Name = "label6";
            label6.Size = new Size(41, 20);
            label6.TabIndex = 5;
            label6.Text = "Date";
            // 
            // dgvMyStatus
            // 
            dgvMyStatus.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyStatus.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyStatus.Dock = DockStyle.Fill;
            dgvMyStatus.Location = new Point(0, 277);
            dgvMyStatus.Name = "dgvMyStatus";
            dgvMyStatus.RowHeadersWidth = 51;
            dgvMyStatus.Size = new Size(1499, 468);
            dgvMyStatus.TabIndex = 8;
            dgvMyStatus.CellFormatting += dgvMyStatus_CellFormatting;
            // 
            // ucBookAppointment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvMyStatus);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucBookAppointment";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelActions.ResumeLayout(false);
            panelActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyStatus).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelActions;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnBook;
        private DateTimePicker dtpDate;
        private Label label6;
        private DataGridView dgvMyStatus;
        private Label label2;
        private ComboBox cmbService;
        private Label label3;
        private ComboBox cmbTime;
    }
}
