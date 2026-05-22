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
    public partial class ucWalkInRegistration : UserControl
    {
        private string selectedResidentID = "";
        public ucWalkInRegistration()
        {
            InitializeComponent();
            this.Load += ucWalkInRegistration_Load;
            this.dtpBirthDate.ValueChanged += new System.EventHandler(this.dtpBirthDate_ValueChanged);
        }
        private void ucWalkInRegistration_Load(object sender, EventArgs e)
        {
            RoundPanel(btnAdd, 18);
            RoundPanel(btnUpdate, 18);
            RoundPanel(btnDelete, 18);
            RoundPanel(btnClear, 18);
            SetRoundedTextBox(panel2);
            SetRoundedTextBox(panel4);

            txtAge.ReadOnly = true;
            dtpBirthDate.Value = DateTime.Today;
            LoadRecentRegistrations();
        }
        private void dtpBirthDate_ValueChanged(object sender, EventArgs e)
        {
            DateTime birthDate = dtpBirthDate.Value;
            DateTime today = DateTime.Today;

            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;

            txtAge.Text = age.ToString();

            if (age <= 12) cmbResidentType.Text = "Child";
            else if (age >= 60) cmbResidentType.Text = "Senior Citizen";
            else cmbResidentType.Text = "Regular";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text)) return;

            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = @"INSERT INTO Residents (FullName, Age, Gender, BirthDate, Barangay, [Classification], DateRegistered) 
                                   VALUES (?, ?, ?, ?, ?, ?, ?)";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    cmd.Parameters.AddWithValue("?", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", int.Parse(txtAge.Text));
                    cmd.Parameters.AddWithValue("?", cmbGender.Text);
                    cmd.Parameters.AddWithValue("?", dtpBirthDate.Value.ToShortDateString());
                    cmd.Parameters.AddWithValue("?", UserSession.Barangay ?? "Liloan");
                    cmd.Parameters.AddWithValue("?", cmbResidentType.Text);
                    cmd.Parameters.AddWithValue("?", DateTime.Now.ToShortDateString());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Resident Registered!");
                    ClearFields();
                    LoadRecentRegistrations();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedResidentID))
            {
                MessageBox.Show("Please select a resident from the list first.");
                return;
            }

            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = @"UPDATE Residents SET FullName=?, Age=?, Gender=?, BirthDate=?, [Classification]=? 
                                   WHERE ResidentID=?";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    cmd.Parameters.AddWithValue("?", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", int.Parse(txtAge.Text));
                    cmd.Parameters.AddWithValue("?", cmbGender.Text);
                    cmd.Parameters.AddWithValue("?", dtpBirthDate.Value.ToShortDateString());
                    cmd.Parameters.AddWithValue("?", cmbResidentType.Text);
                    cmd.Parameters.AddWithValue("?", selectedResidentID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Resident Record Updated!");
                    ClearFields();
                    LoadRecentRegistrations();
                }
            }
            catch (Exception ex) { MessageBox.Show("Update Error: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedResidentID)) return;

            if (MessageBox.Show("Delete this record?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (OleDbConnection conn = DBHelper.GetConnection())
                    {
                        string sql = "DELETE FROM Residents WHERE ResidentID=?";
                        OleDbCommand cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("?", selectedResidentID);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        ClearFields();
                        LoadRecentRegistrations();
                    }
                }
                catch (Exception ex) { MessageBox.Show("Delete Error: " + ex.Message); }
            }
        }

        private void dgvRecentRegistrations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRecentRegistrations.Rows[e.RowIndex];

                selectedResidentID = row.Cells["ResidentID"].Value.ToString();

                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();

                cmbGender.Text = row.Cells["Gender"].Value.ToString();

                cmbResidentType.Text = row.Cells["Classification"].Value.ToString();

                if (DateTime.TryParse(row.Cells["BirthDate"].Value.ToString(), out DateTime bday))
                {
                    dtpBirthDate.Value = bday;
                }
            }
        }

        private void LoadRecentRegistrations()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string query = "SELECT ResidentID, FullName, Age, Gender, BirthDate, [Classification], DateRegistered " +
                                   "FROM Residents WHERE Barangay = ? ORDER BY ResidentID DESC";
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("?", UserSession.Barangay ?? "");

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvRecentRegistrations.DataSource = dt;
                    if (dgvRecentRegistrations.Columns.Contains("ResidentID"))
                        dgvRecentRegistrations.Columns["ResidentID"].Visible = false;
                }
            }
            catch { }
        }

        private void ClearFields()
        {
            txtFullName.Clear();
            txtAge.Clear();
            dtpBirthDate.Value = DateTime.Today;
            cmbGender.SelectedIndex = -1;
            cmbResidentType.SelectedIndex = -1;
            selectedResidentID = "";
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void RoundPanel(Control control, int radius)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = radius * 2;
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(control.Width - d, 0, d, d, 270, 90);
            path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
            path.AddArc(0, control.Height - d, d, d, 90, 90);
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
        private void dgvRecentRegistrations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
