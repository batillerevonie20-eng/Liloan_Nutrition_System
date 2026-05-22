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
using Microsoft.VisualBasic;

namespace Liloan_Nutrition_System
{
    public partial class ucHealth : UserControl
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Evonie Batiller\Downloads\evon\NutritionSys1.accdb";
        public ucHealth()
        {
            InitializeComponent();
            this.Load += UcHealth_Load;
            dgvHealth.DataBindingComplete += dgvHealth_DataBindingComplete;
        }


        private void UcHealth_Load(object sender, EventArgs e)
        {
            RoundPanel(btnAdd, 18);
            RoundPanel(btnUpdate, 18);
            RoundPanel(btnDelete, 18);
            RoundPanel(btnClear, 18);

            SetRoundedTextBox(panel1);
            SetRoundedTextBox(panel3);
            SetRoundedTextBox(panel4);
            SetRoundedTextBox(panel5);
            SetRoundedTextBox(panel6);
            SetRoundedTextBox(panel7);
            SetRoundedTextBox(panel9);
            SetRoundedTextBox(panel10);

            SetupNameAutoComplete();

            LoadHealthData();

        }
        public void LoadHealthData()
        {
            using (OleDbConnection myConn = new OleDbConnection(connectionString))
            {
                string query = @"SELECT Health.HealthID, Health.ChildID, ChildRecords.FullName, 
                               ChildRecords.Barangay, ChildRecords.Age, 
                               Health.Weight, Health.Height, Health.BMI, 
                               Health.[Nutritional Status], Health.[Checkup Date]
                        FROM Health 
                        INNER JOIN ChildRecords ON Health.ChildID = ChildRecords.ChildID";

                try
                {
                    OleDbDataAdapter da = new OleDbDataAdapter(query, myConn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvHealth.DataSource = dt;

                    if (dgvHealth.Columns.Contains("HealthID")) dgvHealth.Columns["HealthID"].Visible = false;
                 

                    dgvHealth.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex) { MessageBox.Show("Grid Error: " + ex.Message); }
            }
        }
        private void txtChildID_TextChanged(object sender, EventArgs e)
        {
            if (!txtChildID.Focused) return;

            if (string.IsNullOrWhiteSpace(txtChildID.Text))
            {
                txtName.Clear();
                txtBarangay.Clear(); 
                return;
            }
            if (int.TryParse(txtChildID.Text, out int id))
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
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
                    catch (Exception ex)
                    {
                        
                    }
                }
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
        private void CalculateBMIAndStatus()
        {
            if (double.TryParse(txtWeight.Text, out double weight) && double.TryParse(txtHeight.Text, out double height))
            {
                if (weight < 2 || weight > 150 || height < 40 || height > 220)
                {
                    txtStatus.Text = "Invalid Range";
                    txtBMI.Clear();
                    return;
                }
                double hMeter = height / 100;
                double bmi = weight / (hMeter * hMeter);
                txtBMI.Text = bmi.ToString("F2");

                if (bmi < 14.5)
                    txtStatus.Text = "Underweight";
                else if (bmi < 18.5)
                    txtStatus.Text = "Normal weight";
                else if (bmi < 21.0)
                    txtStatus.Text = "Overweight";
                else
                    txtStatus.Text = "Obese";
            }
            else
            {
                txtBMI.Clear();
                txtStatus.Clear();
            }
        }
        private void txtWeight_TextChanged(object sender, EventArgs e)
        {
            CalculateBMIAndStatus();  
        }

        private void txtHeight_TextChanged(object sender, EventArgs e)
        {
            CalculateBMIAndStatus();  
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelActions_Paint(object sender, PaintEventArgs e)
        {

        }
        private void ClearHealthFields()
        {
            txtChildID.Clear();
            txtName.Clear();
            txtBarangay.Clear(); 

            txtWeight.Clear();
            txtHeight.Clear();

            txtBMI.Clear();
            txtStatus.Clear(); 

            dtpDate.Value = DateTime.Now;

            txtChildID.Focus();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            CalculateBMIAndStatus();

            if (string.IsNullOrWhiteSpace(txtChildID.Text) || string.IsNullOrWhiteSpace(txtBMI.Text))
            {
                MessageBox.Show("Please enter valid data before saving.");
                return;
            }

            string query = "INSERT INTO Health (ChildID, Weight, Height, BMI, [Nutritional Status], [Checkup Date]) VALUES (?, ?, ?, ?, ?, ?)";

            using (OleDbConnection myConn = new OleDbConnection(connectionString))
            {
                using (OleDbCommand cmd = new OleDbCommand(query, myConn))
                {
                    try
                    {
                        cmd.Parameters.AddWithValue("?", Convert.ToInt32(txtChildID.Text));
                        cmd.Parameters.AddWithValue("?", Convert.ToDouble(txtWeight.Text));
                        cmd.Parameters.AddWithValue("?", Convert.ToDouble(txtHeight.Text));
                        cmd.Parameters.AddWithValue("?", Convert.ToDouble(txtBMI.Text));
                        cmd.Parameters.AddWithValue("?", txtStatus.Text);
                        cmd.Parameters.AddWithValue("?", dtpDate.Value.Date); 

                        myConn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record saved for " + txtName.Text);

                        LoadHealthData();
                        ClearHealthFields();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error saving: " + ex.Message);
                    }
                }
            }
        }
        private void dgvHealth_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHealth.Rows[e.RowIndex];

                txtName.Text = row.Cells["FullName"].Value?.ToString();
                txtBarangay.Text = row.Cells["Barangay"].Value?.ToString();
                txtWeight.Text = row.Cells["Weight"].Value?.ToString();
                txtHeight.Text = row.Cells["Height"].Value?.ToString();
                txtBMI.Text = row.Cells["BMI"].Value?.ToString();
                txtStatus.Text = row.Cells["Nutritional Status"].Value?.ToString();
                txtChildID.Text = row.Cells["ChildID"].Value?.ToString();

                if (row.Cells["Checkup Date"].Value != DBNull.Value)
                {
                    dtpDate.Value = Convert.ToDateTime(row.Cells["Checkup Date"].Value);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearHealthFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvHealth.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record from the grid first.");
                return;
            }

            CalculateBMIAndStatus();

            if (string.IsNullOrWhiteSpace(txtWeight.Text) || string.IsNullOrWhiteSpace(txtHeight.Text) ||
                string.IsNullOrWhiteSpace(txtBMI.Text) || string.IsNullOrWhiteSpace(txtStatus.Text))
            {
                MessageBox.Show("Please ensure Weight and Height are entered to calculate BMI and Status.");
                return;
            }

            int healthID = Convert.ToInt32(dgvHealth.SelectedRows[0].Cells["HealthID"].Value);

            string query = "UPDATE Health SET [Weight] = ?, [Height] = ?, BMI = ?, [Nutritional Status] = ?, [Checkup Date] = ? WHERE HealthID = ?";

            using (OleDbConnection myConn = new OleDbConnection(connectionString))
            {
                using (OleDbCommand cmd = new OleDbCommand(query, myConn))
                {
                    try
                    {
                        cmd.Parameters.AddWithValue("?", Convert.ToDouble(txtWeight.Text));
                        cmd.Parameters.AddWithValue("?", Convert.ToDouble(txtHeight.Text));
                        cmd.Parameters.AddWithValue("?", Convert.ToDouble(txtBMI.Text));
                        cmd.Parameters.AddWithValue("?", txtStatus.Text);
                        cmd.Parameters.AddWithValue("?", dtpDate.Value.Date);
                        cmd.Parameters.AddWithValue("?", healthID);

                        myConn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Assessment updated successfully!");
                        LoadHealthData();
                        ClearHealthFields();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Update Error: " + ex.Message);
                    }
                }
            }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (OleDbConnection myConn = new OleDbConnection(connectionString))
            {
                string query = @"SELECT Health.HealthID, Health.ChildID, ChildRecords.FullName, ChildRecords.Barangay, 
                               Health.Weight, Health.Height, Health.BMI, 
                               Health.[Nutritional Status], Health.[Checkup Date]
                        FROM Health 
                        INNER JOIN ChildRecords ON Health.ChildID = ChildRecords.ChildID
                        WHERE ChildRecords.FullName LIKE ? 
                           OR ChildRecords.Barangay LIKE ? 
                           OR Health.[Nutritional Status] LIKE ?";

                try
                {
                    OleDbDataAdapter da = new OleDbDataAdapter(query, myConn);

                    string searchTerm = "%" + txtSearch.Text + "%";
                    da.SelectCommand.Parameters.AddWithValue("?", searchTerm);
                    da.SelectCommand.Parameters.AddWithValue("?", searchTerm);
                    da.SelectCommand.Parameters.AddWithValue("?", searchTerm);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvHealth.DataSource = dt;

                    if (dgvHealth.Columns.Contains("HealthID")) dgvHealth.Columns["HealthID"].Visible = false;
                   
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Search Error: " + ex.Message);
                }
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
                        txtBarangay.Text = reader["Barangay"].ToString();
                    }
                    else
                    {
                        txtChildID.Clear();
                        txtBarangay.Clear();
                    }
                }
                catch (Exception ex)
                {
                   
                }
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
                catch { /* Handle connection errors */ }
            }
        }
        private void dgvHealth_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvHealth.Rows)
            {
                string status = row.Cells["Nutritional Status"].Value?.ToString() ?? "";

                int age = 0;
                if (row.Cells["Age"].Value != null)
                {
                    int.TryParse(row.Cells["Age"].Value.ToString(), out age);
                }

                if (age >= 2 && age <= 12 && status.Contains("Underweight"))
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvHealth.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record from the grid to delete.");
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this health record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                int healthID = Convert.ToInt32(dgvHealth.SelectedRows[0].Cells["HealthID"].Value);
                string query = "DELETE FROM Health WHERE HealthID = ?";

                using (OleDbConnection myConn = new OleDbConnection(connectionString))
                {
                    using (OleDbCommand cmd = new OleDbCommand(query, myConn))
                    {
                        cmd.Parameters.AddWithValue("?", healthID);
                        try
                        {
                            myConn.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Record deleted successfully.");

                            LoadHealthData();
                            ClearHealthFields();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Delete Error: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void panelForm_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
