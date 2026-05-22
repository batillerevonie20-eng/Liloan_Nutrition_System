namespace Liloan_Nutrition_System
{
    partial class ucBrowsePrograms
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
            flpProgramsContainer = new FlowLayoutPanel();
            panel1.SuspendLayout();
            panelActions.SuspendLayout();
            panelSearch.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1499, 81);
            panel1.TabIndex = 7;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 11);
            label1.Name = "label1";
            label1.Size = new Size(381, 50);
            label1.TabIndex = 0;
            label1.Text = "BROWSE PROGRAMS";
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
            panelActions.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 11);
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
            panelSearch.Location = new Point(20, 34);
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
            // flpProgramsContainer
            // 
            flpProgramsContainer.AutoScroll = true;
            flpProgramsContainer.Dock = DockStyle.Fill;
            flpProgramsContainer.Location = new Point(0, 171);
            flpProgramsContainer.Name = "flpProgramsContainer";
            flpProgramsContainer.Size = new Size(1499, 574);
            flpProgramsContainer.TabIndex = 8;
            // 
            // ucBrowsePrograms
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flpProgramsContainer);
            Controls.Add(panelActions);
            Controls.Add(panel1);
            Name = "ucBrowsePrograms";
            Size = new Size(1499, 745);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelActions.ResumeLayout(false);
            panelActions.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panelActions;
        private Label label2;
        private Panel panelSearch;
        private Label label12;
        private TextBox txtSearch;
        private FlowLayoutPanel flpProgramsContainer;
    }
}
