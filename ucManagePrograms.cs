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
    public partial class ucManagePrograms : UserControl
    {

        public ucManagePrograms()
        {
            InitializeComponent();
            this.Load += ucManagePrograms_Load;
        }

        private void ucManagePrograms_Load(object sender, EventArgs e)
        {
            LoadPrograms();
            RoundPanel(btnSave, 18);
            RoundPanel(btnUpdate, 18);
            RoundPanel(btnDelete, 18);
            RoundPanel(btnClear, 18);
            SetRoundedTextBox(panel2);
        }

        private void dgvPrograms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPrograms.Rows[e.RowIndex];

                txtProgramName.Text = row.Cells["ProgramName"].Value.ToString();
                rtbDescription.Text = row.Cells["Description"].Value.ToString();

                dtpStartDate.Value = Convert.ToDateTime(row.Cells["TargetDate"].Value);
                dtpEndDate.Value = Convert.ToDateTime(row.Cells["EndDate"].Value);

                cmbStatus.Text = row.Cells["Status"].Value.ToString();

                btnUpdate.Tag = row.Cells["ProgramID"].Value.ToString();
                btnDelete.Tag = row.Cells["ProgramID"].Value.ToString();
            }
        }

        private void LoadPrograms()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    string autoUpdateSql = "UPDATE Programs SET [Status] = 'Completed' WHERE EndDate < ? AND [Status] <> 'Completed'";
                    using (OleDbCommand autoCmd = new OleDbCommand(autoUpdateSql, conn))
                    {
                        autoCmd.Parameters.AddWithValue("?", DateTime.Now.Date);
                        autoCmd.ExecuteNonQuery();
                    }

                    string query = "SELECT ProgramID, ProgramName, [Description], TargetDate, EndDate, [Status] FROM Programs";
                    OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPrograms.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading programs: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = "INSERT INTO Programs (ProgramName, [Description], TargetDate, EndDate, [Status]) " +
                                 "VALUES (?, ?, ?, ?, ?)";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    string finalStatus = cmbStatus.Text;
                    if (dtpEndDate.Value.Date < DateTime.Now.Date)
                    {
                        finalStatus = "Completed";
                    }

                    cmd.Parameters.AddWithValue("?", txtProgramName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", rtbDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("?", dtpStartDate.Value.Date); 
                    cmd.Parameters.AddWithValue("?", dtpEndDate.Value.Date);
                    cmd.Parameters.AddWithValue("?", finalStatus);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Program successfully added!");
                    LoadPrograms();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (btnUpdate.Tag == null)
            {
                MessageBox.Show("Please select a program from the list first.");
                return;
            }

            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = "UPDATE Programs SET ProgramName = ?, [Description] = ?, TargetDate = ?, EndDate = ?, [Status] = ? " +
                                 "WHERE ProgramID = ?";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    string finalStatus = cmbStatus.Text;
                    if (dtpEndDate.Value.Date < DateTime.Now.Date)
                    {
                        finalStatus = "Completed";
                    }

                    cmd.Parameters.AddWithValue("?", txtProgramName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", rtbDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("?", dtpStartDate.Value.Date);
                    cmd.Parameters.AddWithValue("?", dtpEndDate.Value.Date);
                    cmd.Parameters.AddWithValue("?", finalStatus);
                    cmd.Parameters.AddWithValue("?", btnUpdate.Tag);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Program updated successfully!");
                    LoadPrograms();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (btnDelete.Tag == null)
            {
                MessageBox.Show("Please select a program to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this program?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (OleDbConnection conn = DBHelper.GetConnection())
                    {
                        string sql = "DELETE FROM Programs WHERE ProgramID = ?";
                        OleDbCommand cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("?", btnDelete.Tag);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Program deleted.");
                        LoadPrograms();
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete Error: " + ex.Message);
                }
            }
        }

        private void ClearFields()
        {
            txtProgramName.Clear();
            rtbDescription.Clear();
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now;
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;

            btnUpdate.Tag = null;
            btnDelete.Tag = null;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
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
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(1, 1, r, r, 180, 90);
            path.AddArc(pnl.Width - r - 1, 1, r, r, 270, 90);
            path.AddArc(pnl.Width - r - 1, pnl.Height - r - 1, r, r, 0, 90);
            path.AddArc(1, pnl.Height - r - 1, r, r, 90, 90);
            path.CloseFigure();
            pnl.Region = new Region(path);
            pnl.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(Color.DarkGray, 2f)) { e.Graphics.DrawPath(pen, path); }
            };
        }
        private void dgvPrograms_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvPrograms.Rows)
            {
                if (row.Cells["Status"].Value?.ToString() == "Completed")
                {
                    row.Cells["Status"].Style.ForeColor = Color.ForestGreen;
                    row.Cells["Status"].Style.Font = new Font(dgvPrograms.Font, FontStyle.Bold);
                }
            }
        }

        private void dgvPrograms_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panelActions_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelForm_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
