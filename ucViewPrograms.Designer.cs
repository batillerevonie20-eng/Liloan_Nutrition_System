namespace Liloan_Nutrition_System
{
    partial class ucViewPrograms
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
            label2 = new Label();
            panelSearch = new Panel();
            label12 = new Label();
            txtSearch = new TextBox();
            dgvPrograms = new DataGridView();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            panelSearch.SuspendLayout();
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
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(324, 50);
            label1.TabIndex = 0;
            label1.Text = "VIEW PROGRAMS";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(label2);
            panelActions.Controls.Add(panelSearch);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 81);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1499, 90);
            panelActions.TabIndex = 4;
            panelActions.Paint += panelActions_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 12);
            label2.Name = "label2";
            label2.Size = new Size(158, 20);
            label2.TabIndex = 6;
            label2.Text = "Search Program Name";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.White;
            panelSearch.Controls.Add(label12);
            panelSearch.Controls.Add(txtSearch);
            panelSearch.Location = new Point(20, 35);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(570, 37);
            panelSearch.TabIndex = 3;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(5, 8);
            label12.Name = "label12";
            label12.Size = new Size(30, 20);
            label12.TabIndex = 1;
            label12.Text = "🔍︎";
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Location = new Point(39, 8);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(510, 20);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvPrograms
            // 
            dgvPrograms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrograms.Dock = DockStyle.Fill;
            dgvPrograms.Location = new Point(0, 171);
            dgvPrograms.Name = "dgvPrograms";
            dgvPrograms.RowHeadersWidth = 51;
            dgvPrograms.Size = new Size(1499, 574);
            dgvPrograms.TabIndex = 5;
            // 
            // ucViewPrograms
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvPrograms);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucViewPrograms";
            Size = new Size(1499, 745);
            Load += ucViewPrograms_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelActions.ResumeLayout(false);
            panelActions.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrograms).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelActions;
        private Panel panelSearch;
        private Label label12;
        private TextBox txtSearch;
        private Label label2;
        private DataGridView dgvPrograms;
    }
}
