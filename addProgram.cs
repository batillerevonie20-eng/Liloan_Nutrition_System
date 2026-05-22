using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Liloan_Nutrition_System
{
    public partial class addProgram : Form
    {
        public addProgram()
        {
            InitializeComponent();
        }


        private void SetRoundedTextBox(Panel pnl)
        {
            int r = 15;
            int offset = 1;

            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(offset, offset, r, r, 180, 90);
            path.AddArc(pnl.Width - r - offset, offset, r, r, 270, 90);
            path.AddArc(pnl.Width - r - offset, pnl.Height - r - offset, r, r, 0, 90);
            path.AddArc(offset, pnl.Height - r - offset, r, r, 90, 90);
            path.CloseFigure();

            pnl.Region = new Region(path);

            pnl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (Pen pen = new Pen(Color.DarkGray, 2f))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            };
        }
        private void RoundPanel(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0) return;

            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            path.StartFigure();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(control.Width - d, 0, d, d, 270, 90);
            path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
            path.AddArc(0, control.Height - d, d, d, 90, 90);
            path.CloseFigure();

            control.Region = new Region(path);
        }

        private void addProgram_Load(object sender, EventArgs e)
        {

            RoundPanel(btnSaveProgram, 18);
            RoundPanel(btnCancel, 18);

            SetRoundedTextBox(panel1);
            SetRoundedTextBox(panel6);

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSaveProgram_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProgramName.Text))
            {
                MessageBox.Show("Please enter a program name.");
                return;
            }

            if (dtpEndDate.Value < dtpStartDate.Value)
            {
                MessageBox.Show("End date cannot be before the start date.");
                return;
            }

            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Evonie Batiller\Downloads\evon\NutritionSys1.accdb";

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string sql = "INSERT INTO Programs (ProgramName, [Description], StartDate, EndDate) VALUES (?, ?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(sql, conn);

                cmd.Parameters.AddWithValue("?", txtProgramName.Text.Trim());
                cmd.Parameters.AddWithValue("?", rtbDescription.Text.Trim());
                cmd.Parameters.AddWithValue("?", dtpStartDate.Value.Date);
                cmd.Parameters.AddWithValue("?", dtpEndDate.Value.Date);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("New Feeding Program created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving program: " + ex.Message);
                }
            }
        }
    }
}
