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
    public partial class ManageLGUStaff : UserControl
    {
        private string selectedStaffID = "";
        public ManageLGUStaff()
        {
            InitializeComponent();
            this.Load += ucManageLGUStaff_Load;
        }
        private void ucManageLGUStaff_Load(object sender, EventArgs e)
        {
            RoundPanel(btnAdd, 18);
            RoundPanel(btnUpdate, 18);
            RoundPanel(btnDelete, 18);
            RoundPanel(btnClear, 18);

            SetRoundedTextBox(panel4);
            SetRoundedTextBox(panel5);
            SetRoundedTextBox(panel6);

            LoadStaffData();
            StyleGrid();
        }
        private void LoadStaffData()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string query = "SELECT UserID, FullName, Username, [Password] " +
                                   "FROM Users " +
                                   "WHERE [Role] = 'LGU Staff' AND Barangay = ?";

                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    cmd.Parameters.AddWithValue("?", UserSession.Barangay);

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvStaff.DataSource = dt;
                    StyleGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading staff: " + ex.Message);
            }
        }
        private void dgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStaff.Rows[e.RowIndex];

                selectedStaffID = row.Cells["UserID"].Value.ToString();

                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtPassword.Text = row.Cells["Password"].Value.ToString();

                btnAdd.Text = "Update Staff";
            }
        }
        private void ExecuteQuery(string sql, string action)
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    if (action == "Added")
                    {
                        cmd.Parameters.AddWithValue("?", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("?", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("?", txtPassword.Text.Trim());
                        cmd.Parameters.AddWithValue("?", UserSession.Barangay);
                    }
                    else if (action == "Updated")
                    {
                        cmd.Parameters.AddWithValue("?", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("?", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("?", txtPassword.Text.Trim());
                        cmd.Parameters.AddWithValue("?", selectedStaffID);
                    }
                    else if (action == "Deleted")
                    {
                        cmd.Parameters.AddWithValue("?", selectedStaffID);
                    }

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"Staff member successfully {action}.");
                    LoadStaffData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
        private void ClearFields()
        {
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            selectedStaffID = "";
            btnAdd.Text = "Add Staff";
        }
        private void StyleGrid()
        {
            if (dgvStaff.Columns.Count > 0)
            {
                if (dgvStaff.Columns.Contains("UserID")) dgvStaff.Columns["UserID"].Visible = false;
                dgvStaff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvStaff.ReadOnly = true;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private bool IsInputValid() => !string.IsNullOrWhiteSpace(txtFullName.Text) && !string.IsNullOrWhiteSpace(txtUsername.Text);

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (IsInputValid())
            {
                string sql = "INSERT INTO Users (FullName, Username, [Password], [Role], Barangay) " +
                             "VALUES (?, ?, ?, 'LGU Staff', ?)";
                ExecuteQuery(sql, "Added");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(selectedStaffID) && IsInputValid())
            {
                string sql = "UPDATE Users SET FullName = ?, Username = ?, [Password] = ? " +
                             "WHERE UserID = ?";
                ExecuteQuery(sql, "Updated");
            }
            else
            {
                MessageBox.Show("Please select a staff member from the list first.");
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(selectedStaffID))
            {
                if (MessageBox.Show("Delete this staff member?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string sql = "DELETE FROM Users WHERE UserID = ?";
                    ExecuteQuery(sql, "Deleted");
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void panelActions_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
