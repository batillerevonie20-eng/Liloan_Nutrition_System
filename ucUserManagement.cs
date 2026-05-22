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
    public partial class ucUserManagement : UserControl
    {
        private string selectedUserId = null;

        public ucUserManagement()
        {
            InitializeComponent();
            this.Load += ucUserManagement_Load;
        }
        private void ucUserManagement_Load(object sender, EventArgs e)
        {
            SetRoundedTextBox(panel4);
            SetRoundedTextBox(panel5);
            SetRoundedTextBox(panel6);
            RoundPanel(btnSaveUser, 18);
            RoundPanel(btnUpdate, 18);
            RoundPanel(btnDelete, 18);
            RoundPanel(btnClear, 18);
            dgvCaptains.BringToFront();
            LoadCaptains();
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

        private void panelActions_Paint(object sender, PaintEventArgs e)
        {

        }
        private void LoadCaptains()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = "SELECT UserID, FullName, Barangay, Username, [Password] FROM Users WHERE [Role] LIKE '%Barangay Captain%'";
                    OleDbDataAdapter adapter = new OleDbDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvCaptains.DataSource = null;
                    dgvCaptains.AutoGenerateColumns = true;
                    dgvCaptains.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        Console.WriteLine("No rows found. Check if the Role in Access exactly matches 'Barangay Captain'");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        private void ExecuteQuery(string sql, string actionText)
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    if (actionText != "Deleted")
                    {
                        cmd.Parameters.AddWithValue("?", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("?", comboBarangay.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("?", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("?", txtPassword.Text.Trim());
                    }

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Captain successfully {actionText}!");
                        LoadCaptains();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Operation Error: " + ex.Message);
            }
        }

        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            if (ValidateFields())
            {
                ExecuteQuery("INSERT INTO Users (FullName, Barangay, Username, [Password], [Role]) VALUES (?, ?, ?, ?, 'Barangay Captain')", "Registered");
            }

        }


        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full Name is missing.");
                return false;
            }
            if (comboBarangay.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Barangay.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username is missing.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is missing.");
                return false;
            }
            return true;
        }

        private void dgvCaptains_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCaptains.Rows[e.RowIndex];
                selectedUserId = row.Cells["UserID"].Value.ToString();
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                comboBarangay.SelectedItem = row.Cells["Barangay"].Value.ToString();
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtPassword.Text = row.Cells["Password"].Value.ToString();

                btnSaveUser.Enabled = false;
            }
        }

        private void ClearFields()
        {
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            comboBarangay.SelectedIndex = -1;
            selectedUserId = null;
            btnSaveUser.Enabled = true;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedUserId))
            {
                MessageBox.Show("Please select a user from the list to update.");
                return;
            }

            if (ValidateFields())
            {
                string sql = "UPDATE Users SET FullName=?, Barangay=?, Username=?, [Password]=? WHERE UserID = ?";

                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", comboBarangay.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("?", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("?", txtPassword.Text.Trim());
                    cmd.Parameters.AddWithValue("?", selectedUserId); 

                    conn.Open();
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Captain successfully Updated!");
                        LoadCaptains();
                        ClearFields();
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedUserId))
            {
                MessageBox.Show("Please select a user to delete.");
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = "DELETE FROM Users WHERE UserID = ?";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", selectedUserId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Captain Deleted.");
                    LoadCaptains();
                    ClearFields();
                }
            }
        }



        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
