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
using Liloan_Nutrition_System.Helpers;

namespace Liloan_Nutrition_System
{
    public partial class ucProgramApplications : UserControl
    {
        private string selectedApplicationID = "";
        public ucProgramApplications()
        {
            InitializeComponent();
            this.Load += ucProgramApplications_Load;
        }
        private void ucProgramApplications_Load(object sender, EventArgs e)
        {
            RoundPanel(btnSave, 18);
            RoundPanel(btnClear, 18);
            SetRoundedTextBox(panel2);
            LoadApplications();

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
        private void LoadApplications()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection()) 
                {
                    string sql = @"SELECT a.ApplicationID, p.ProgramName, a.ResidentName, 
                                   a.ApplicationDate, a.Status 
                                   FROM ProgramApplications a 
                                   INNER JOIN Programs p ON a.ProgramID = p.ProgramID
                                   WHERE a.Barangay = ? 
                                   ORDER BY a.ApplicationID DESC";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", UserSession.Barangay);

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvApplications.DataSource = dt;

                    if (dgvApplications.Columns.Contains("ApplicationID"))
                        dgvApplications.Columns["ApplicationID"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void dgvApplications_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvApplications.Rows[e.RowIndex];

                selectedApplicationID = row.Cells["ApplicationID"].Value.ToString();

                lblResidentName.Text = "Resident: " + row.Cells["ResidentName"].Value.ToString();
                lblProgramName.Text = "Program Name: " + row.Cells["ProgramName"].Value.ToString();
                cmbStatus.Text = row.Cells["Status"].Value.ToString();
            }
        }


        private void dgvApplications_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void ClearFields()
        {
            selectedApplicationID = "";
            lblResidentName.Text = "Resident:";
            lblProgramName.Text = "Program Name:";
            cmbStatus.SelectedIndex = -1;
            txtRemarks.Clear(); 
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedApplicationID))
            {
                MessageBox.Show("Please select an application from the table first.");
                return;
            }

            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = "UPDATE ProgramApplications SET Status = ? WHERE ApplicationID = ?";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    cmd.Parameters.AddWithValue("?", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("?", selectedApplicationID);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Application status updated successfully!", "Management System");
                    LoadApplications(); 
                    ClearFields();
                }
            }
            catch (Exception ex) { MessageBox.Show("Save Error: " + ex.Message); }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
