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
    public partial class ucFeeding : UserControl
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Evonie Batiller\Downloads\evon\NutritionSys1.accdb";

        public ucFeeding()
        {
            InitializeComponent();
            this.Load += UcFeeding_Load;
            SetupNameAutoComplete();
            this.Load += (s, e) =>
            {
                AdjustButtonVisibility();
                LoadFeedingGrid();
            };
            this.VisibleChanged += (s, e) =>
            {
                if (this.Visible)
                {
                    AdjustButtonVisibility();
                    LoadFeedingGrid();
                }
            };
        }
        private void UcFeeding_Load(object sender, EventArgs e)
        {
            AdjustButtonVisibility();
            LoadFeedingGrid();

            RoundPanel(btnAdd, 18);
            RoundPanel(btnUpdate, 18);
            RoundPanel(btnDelete, 18);
            RoundPanel(btnClear, 18);
            RoundPanel(btnAddProgram, 18);
            RoundPanel(btnViewPrograms, 18);

            SetRoundedTextBox(panel5);
            SetRoundedTextBox(panel6);
            SetRoundedTextBox(panel4);

        }
        private void LoadFeedingGrid()
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string sql = @"SELECT f.FeedingID, f.ChildID, c.FullName, f.ProgramName, f.DateRegistered 
                               FROM (Feeding f
                               INNER JOIN ChildRecords c ON f.ChildID = c.ChildID)
                               LEFT JOIN Programs p ON f.ProgramName = p.ProgramName
                               ORDER BY f.DateRegistered DESC";

                OleDbDataAdapter adapter = new OleDbDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                try
                {
                    conn.Open();
                    adapter.Fill(dt);
                    dgvFeeding.DataSource = dt;

                    if (dgvFeeding.Columns.Contains("FeedingID")) dgvFeeding.Columns["FeedingID"].Visible = false;
                    if (dgvFeeding.Columns.Contains("EndDate")) dgvFeeding.Columns["EndDate"].Visible = false;
                    dgvFeeding.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading grid: " + ex.Message);
                }
            }
        }


        private void LoadActivePrograms()
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string sql = "SELECT ProgramName FROM Programs WHERE Date() BETWEEN StartDate AND EndDate";
                OleDbCommand cmd = new OleDbCommand(sql, conn);

                try
                {
                    conn.Open();
                    OleDbDataReader reader = cmd.ExecuteReader();
                    cmbProgramNames.Items.Clear();
                    while (reader.Read())
                    {
                        cmbProgramNames.Items.Add(reader["ProgramName"].ToString());
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error loading programs: " + ex.Message); }
            }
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
        public void AdjustButtonVisibility()
        {
            LoadActivePrograms();

            if (UserSession.Role == "Admin")
            {
                btnAddProgram.Visible = true;
                btnViewPrograms.Visible = true;
            }
            else
            {
                btnAddProgram.Visible = false;
                btnViewPrograms.Visible = false;
            }
        }
        private void txtChildID_TextChanged(object sender, EventArgs e)
        {
            if (!txtChildID.Focused) return;

            if (int.TryParse(txtChildID.Text, out int id))
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    // Updated query to fetch both Name and Barangay
                    string sql = "SELECT FullName, Barangay FROM ChildRecords WHERE ChildID = ?";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", id);

                    try
                    {
                        conn.Open();
                        OleDbDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            txtName.Text = reader["FullName"].ToString();
                            txtBarangay.Text = reader["Barangay"].ToString();
                        }
                        else
                        {
                            txtName.Text = "Not Found";
                            txtBarangay.Clear();
                        }
                    }
                    catch { }
                }
            }
            else
            {
                AutoFillBarangay();
            }
        }
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (!txtName.Focused) return;

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                txtChildID.Clear();
                txtBarangay.Clear();
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                // Updated query to fetch both ID and Barangay
                string sql = "SELECT ChildID, Barangay FROM ChildRecords WHERE FullName = ?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("?", txtName.Text.Trim());

                try
                {
                    conn.Open();
                    OleDbDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtChildID.Text = reader["ChildID"].ToString();
                        txtBarangay.Text = reader["Barangay"].ToString(); // Auto-fill Barangay
                    }
                    else
                    {
                        txtChildID.Clear();
                        txtBarangay.Clear();
                    }
                }
                catch { }
            }
        }
        private void SetupNameAutoComplete()
        {
            txtName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection data = new AutoCompleteStringCollection();

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string sql = "SELECT FullName FROM ChildRecords";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                try
                {
                    conn.Open();
                    OleDbDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        data.Add(reader["FullName"].ToString());
                    }
                    txtName.AutoCompleteCustomSource = data;
                }
                catch { /* Handle error */ }
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (addProgram popup = new addProgram())
            {
                DialogResult result = popup.ShowDialog();

                if (result == DialogResult.OK)
                {
                    LoadActivePrograms();
                }
            }
        }
        private void dgvFeeding_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFeeding.Rows[e.RowIndex];

                if (row.Cells["EndDate"].Value != null && row.Cells["EndDate"].Value != DBNull.Value)
                {
                    DateTime programEndDate = Convert.ToDateTime(row.Cells["EndDate"].Value);

                    if (programEndDate >= DateTime.Today)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(200, 255, 200);
                        row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                        row.DefaultCellStyle.SelectionBackColor = Color.ForestGreen;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        row.DefaultCellStyle.SelectionBackColor = Color.IndianRed;
                    }
                }

                row.DefaultCellStyle.SelectionForeColor = Color.White;
            }
        }
        private void dgvFeeding_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFeeding.Rows[e.RowIndex];


                txtFeedingID.Text = row.Cells["FeedingID"].Value.ToString();
                txtChildID.Text = row.Cells["ChildID"].Value.ToString();
                txtName.Text = row.Cells["FullName"].Value.ToString();
                cmbProgramNames.Text = row.Cells["ProgramName"].Value.ToString();
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtChildID.Text) || cmbProgramNames.SelectedItem == null)
            {
                MessageBox.Show("Please provide a Child ID and select a Program.");
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string checkSql = @"SELECT [Nutritional Status] FROM Health 
                            WHERE ChildID = ? 
                            ORDER BY [Checkup Date] DESC";

                OleDbCommand cmdCheck = new OleDbCommand(checkSql, conn);
                cmdCheck.Parameters.AddWithValue("?", txtChildID.Text);

                try
                {
                    conn.Open();
                    object statusObj = cmdCheck.ExecuteScalar();
                    string status = statusObj?.ToString() ?? "";

                    if (status.Contains("Underweight"))
                    {
                        string saveSql = "INSERT INTO Feeding (ChildID, ProgramName, DateRegistered) VALUES (?, ?, ?)";
                        OleDbCommand cmdSave = new OleDbCommand(saveSql, conn);

                        cmdSave.Parameters.AddWithValue("?", txtChildID.Text);
                        cmdSave.Parameters.AddWithValue("?", cmbProgramNames.Text);
                        cmdSave.Parameters.AddWithValue("?", DateTime.Now.Date);

                        cmdSave.ExecuteNonQuery();
                        MessageBox.Show("Child successfully registered to program.");
                        LoadFeedingGrid();

                    }
                    else
                    {
                        MessageBox.Show("Child is not eligible. Status must be 'Underweight' to register.",
                                        "Eligibility Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFeedingID.Clear();
            txtChildID.Clear();
            txtName.Clear();
            cmbProgramNames.SelectedIndex = -1;
            cmbProgramNames.Text = "";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFeedingID.Text))
            {
                MessageBox.Show("Please select a record from the list to update.");
                return;
            }
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string sql = "UPDATE Feeding SET ProgramName = ? WHERE FeedingID = ?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);

                cmd.Parameters.AddWithValue("?", cmbProgramNames.Text);
                cmd.Parameters.AddWithValue("?", txtFeedingID.Text);


                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record updated successfully!");
                    LoadFeedingGrid();
                    btnClear_Click(null, null);
                }
                catch (Exception ex) { MessageBox.Show("Update Error: " + ex.Message); }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFeedingID.Text))
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            DialogResult dialog = MessageBox.Show("Are you sure you want to delete this registration?",
                "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dialog == DialogResult.Yes)
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string sql = "DELETE FROM Feeding WHERE FeedingID = ?";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", txtFeedingID.Text);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record deleted successfully.");
                        LoadFeedingGrid();
                        btnClear_Click(null, null);
                    }
                    catch (Exception ex) { MessageBox.Show("Delete Error: " + ex.Message); }
                }
            }
        }
        private void AutoFillBarangay()
        {
            // If both fields are empty, clear the barangay
            if (string.IsNullOrWhiteSpace(txtChildID.Text) && string.IsNullOrWhiteSpace(txtName.Text))
            {
                txtBarangay.Clear();
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                // Query both fields to find a match in ChildRecords
                string sql = "SELECT Barangay FROM ChildRecords WHERE ChildID = ? OR FullName = ?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);

                // Add parameters based on the current text in your inputs
                cmd.Parameters.AddWithValue("?", txtChildID.Text.Trim());
                cmd.Parameters.AddWithValue("?", txtName.Text.Trim());

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        txtBarangay.Text = result.ToString();
                    }
                    else
                    {
                        txtBarangay.Clear();
                    }
                }
                catch { /* Silent fail to avoid interrupting typing */ }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            frmViewPrograms viewForm = new frmViewPrograms();
            viewForm.ShowDialog();
        }

        private void dgvFeeding_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
