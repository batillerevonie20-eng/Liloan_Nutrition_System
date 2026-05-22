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
    public partial class frmViewPrograms : Form
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Evonie Batiller\Downloads\evon\NutritionSys1.accdb";
        public frmViewPrograms()
        {
            InitializeComponent();
            this.Load += (s, e) => LoadPrograms();
        }
        private void FrmViewPrograms_Load(object sender, EventArgs e)
        {
            RoundPanel(btnDelete, 15);
            RoundPanel(btnExit, 15);

            LoadPrograms();
        }
        private void LoadPrograms()
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "SELECT ProgramID, ProgramName, Description, StartDate, EndDate FROM Programs";
                try
                {
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPrograms.DataSource = dt;

                    if (dgvPrograms.Columns.Contains("ProgramID")) dgvPrograms.Columns["ProgramID"].Visible = false;
                    dgvPrograms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex) { MessageBox.Show("Error loading programs: " + ex.Message); }
            }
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvPrograms.CurrentRow == null) return;

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "UPDATE Programs SET ProgramName = ?, Description = ?, StartDate = ?, EndDate = ? WHERE ProgramID = ?";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                DataGridViewRow row = dgvPrograms.CurrentRow;

                cmd.Parameters.AddWithValue("?", row.Cells["ProgramName"].Value ?? "");
                cmd.Parameters.AddWithValue("?", row.Cells["Description"].Value ?? "");
                cmd.Parameters.AddWithValue("?", Convert.ToDateTime(row.Cells["StartDate"].Value));
                cmd.Parameters.AddWithValue("?", Convert.ToDateTime(row.Cells["EndDate"].Value));
                cmd.Parameters.AddWithValue("?", row.Cells["ProgramID"].Value);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Program details updated successfully!");
                    LoadPrograms();
                }
                catch (Exception ex) { MessageBox.Show("Update Error: " + ex.Message); }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPrograms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a full row to delete.");
                return;
            }

            var result = MessageBox.Show("Are you sure the Mayor wants to delete this program?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvPrograms.SelectedRows[0].Cells["ProgramID"].Value);
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string query = "DELETE FROM Programs WHERE ProgramID = ?";
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("?", id);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        LoadPrograms();
                    }
                    catch (Exception ex) { MessageBox.Show("Delete Error: " + ex.Message); }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
