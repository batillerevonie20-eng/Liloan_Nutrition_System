namespace Liloan_Nutrition_System
{
    partial class addProgram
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
            label1 = new Label();
            panel6 = new Panel();
            txtProgramName = new TextBox();
            rtbDescription = new RichTextBox();
            panel1 = new Panel();
            label2 = new Label();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            label3 = new Label();
            label4 = new Label();
            btnSaveProgram = new Button();
            btnCancel = new Button();
            panel6.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(26, 27);
            label1.Name = "label1";
            label1.Size = new Size(132, 23);
            label1.TabIndex = 0;
            label1.Text = "Program Name";
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(txtProgramName);
            panel6.Location = new Point(26, 53);
            panel6.Name = "panel6";
            panel6.Size = new Size(364, 39);
            panel6.TabIndex = 30;
            // 
            // txtProgramName
            // 
            txtProgramName.BorderStyle = BorderStyle.None;
            txtProgramName.Location = new Point(17, 9);
            txtProgramName.Name = "txtProgramName";
            txtProgramName.Size = new Size(329, 20);
            txtProgramName.TabIndex = 0;
            // 
            // rtbDescription
            // 
            rtbDescription.Location = new Point(9, 8);
            rtbDescription.Name = "rtbDescription";
            rtbDescription.Size = new Size(337, 170);
            rtbDescription.TabIndex = 31;
            rtbDescription.Text = "";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(rtbDescription);
            panel1.Location = new Point(26, 121);
            panel1.Name = "panel1";
            panel1.Size = new Size(364, 187);
            panel1.TabIndex = 32;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(26, 95);
            label2.Name = "label2";
            label2.Size = new Size(102, 23);
            label2.TabIndex = 33;
            label2.Text = "Description";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(26, 355);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(364, 27);
            dtpStartDate.TabIndex = 34;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(26, 426);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(364, 27);
            dtpEndDate.TabIndex = 35;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(26, 329);
            label3.Name = "label3";
            label3.Size = new Size(93, 23);
            label3.TabIndex = 36;
            label3.Text = "Start Date";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(26, 400);
            label4.Name = "label4";
            label4.Size = new Size(83, 23);
            label4.TabIndex = 37;
            label4.Text = "End Date";
            // 
            // btnSaveProgram
            // 
            btnSaveProgram.BackColor = Color.White;
            btnSaveProgram.FlatStyle = FlatStyle.Flat;
            btnSaveProgram.Location = new Point(26, 497);
            btnSaveProgram.Name = "btnSaveProgram";
            btnSaveProgram.Size = new Size(132, 40);
            btnSaveProgram.TabIndex = 38;
            btnSaveProgram.Text = "Save Program";
            btnSaveProgram.UseVisualStyleBackColor = false;
            btnSaveProgram.Click += btnSaveProgram_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(260, 497);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(130, 40);
            btnCancel.TabIndex = 39;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // addProgram
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Maroon;
            ClientSize = new Size(421, 579);
            Controls.Add(btnCancel);
            Controls.Add(btnSaveProgram);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dtpEndDate);
            Controls.Add(dtpStartDate);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(panel6);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "addProgram";
            StartPosition = FormStartPosition.CenterParent;
            Text = "addProgram";
            Load += addProgram_Load;
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel6;
        private TextBox txtProgramName;
        private RichTextBox rtbDescription;
        private Panel panel1;
        private Label label2;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Label label3;
        private Label label4;
        private Button btnSaveProgram;
        private Button btnCancel;
    }
}