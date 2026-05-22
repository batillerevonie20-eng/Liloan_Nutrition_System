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
    public partial class ucChildRecords : UserControl
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Evonie Batiller\Downloads\evon\NutritionSys1.accdb";

        string[] liloanBarangays = {
            "Catarman", "Cabadiangan", "Calero", "Cotcot", "Jubay",
            "Lataban", "Mulao", "Poblacion", "San Roque", "San Vicente",
            "Santa Cruz", "Tabla", "Tayud", "Yati"
        };
        public ucChildRecords()
        {
            InitializeComponent();
            this.Load += UcChildRecords_Load;
        }
        private void UcChildRecords_Load(object sender, EventArgs e)
        {
            RoundPanel(btnAdd, 18);
            RoundPanel(btnUpdate, 18);
            RoundPanel(btnDelete, 18);
            RoundPanel(btnClear, 18);

            SetRoundedTextBox(panel2);
            SetRoundedTextBox(panel4);

            dtpBirthDate.ValueChanged += (s, ev) => CalculateAge();

            LoadChildRecords();
            LoadBarangayComboBoxes();

        }
        private void LoadBarangayComboBoxes()
        {
            cmbBarangay.Items.Clear();
            cmbBarangay.Items.AddRange(liloanBarangays);
            cmbSortBarangay.Items.Clear();
            cmbSortBarangay.Items.Add("All");
            cmbSortBarangay.Items.AddRange(liloanBarangays);
            cmbSortBarangay.SelectedIndex = 0; 
        }
        private void cmbSortBarangay_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = cmbSortBarangay.SelectedItem.ToString();
            using (OleDbConnection myConn = new OleDbConnection(connectionString))
            {
                string query = (selected == "All")
                    ? "SELECT * FROM ChildRecords"
                    : "SELECT * FROM ChildRecords WHERE Barangay = ?";

                OleDbDataAdapter da = new OleDbDataAdapter(query, myConn);
                if (selected != "All") da.SelectCommand.Parameters.AddWithValue("?", selected);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvChild.DataSource = dt;
            }
        }
        private void dgvChildRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvChild.Rows[e.RowIndex];
                txtName.Text = row.Cells["FullName"].Value?.ToString();
                txtAge.Text = row.Cells["Age"].Value?.ToString();
                cmbGender.Text = row.Cells["Gender"].Value?.ToString(); 
                cmbBarangay.Text = row.Cells["Barangay"].Value?.ToString();

                if (row.Cells["BirthDate"].Value != DBNull.Value)
                {
                    dtpBirthDate.Value = Convert.ToDateTime(row.Cells["BirthDate"].Value);
                }
            }
        }

        public void LoadChildRecords()
        {
            using (OleDbConnection myConn = new OleDbConnection(connectionString))
            {
                try
                {
                    string query = "SELECT * FROM ChildRecords";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, myConn);
                    DataTable dt = new DataTable();

                    myConn.Open();
                    da.Fill(dt);

                    dgvChild.DataSource = dt;


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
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
        private void PanelBorderPaint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;

            int r = 18;
            int d = r * 2;
            int offset = 1;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.StartFigure();
                path.AddArc(offset, offset, d, d, 180, 90);
                path.AddArc(p.Width - d - offset, offset, d, d, 270, 90);
                path.AddArc(p.Width - d - offset, p.Height - d - offset, d, d, 0, 90);
                path.AddArc(offset, p.Height - d - offset, d, d, 90, 90);

                using (Pen pen = new Pen(Color.FromArgb(230, 230, 230), 1.5f))
                {
                    e.Graphics.DrawPath(pen, path);
                }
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

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panelContainer_Paint(object sender, PaintEventArgs e)
        {

        }
        private void ClearFields()
        {
            txtName.Clear();
            txtAge.Clear();
            cmbGender.SelectedIndex = -1;
            cmbGender.Text = "";
            cmbBarangay.SelectedIndex = -1;
            cmbBarangay.Text = "";
            dtpBirthDate.Value = DateTime.Now;
            txtName.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || cmbBarangay.SelectedIndex == -1 ||
                string.IsNullOrEmpty(txtAge.Text) || cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all the fields.");
                return;
            }
            int age;
            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Please enter a valid number for Age.");
                return;
            }

            if (age < 0 || age > 18)
            {
                MessageBox.Show("Age must be between 0 and 18.");
                return;
            }
            string query = "INSERT INTO ChildRecords (FullName, Barangay, Gender, Age, BirthDate) VALUES (?, ?, ?, ?, ?)";

            using (OleDbConnection myConn = new OleDbConnection(connectionString))
            {
                using (OleDbCommand cmd = new OleDbCommand(query, myConn))
                {
                    cmd.Parameters.AddWithValue("?", txtName.Text);
                    cmd.Parameters.AddWithValue("?", cmbBarangay.Text);
                    cmd.Parameters.AddWithValue("?", cmbGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("?", Convert.ToInt32(txtAge.Text));
                    cmd.Parameters.AddWithValue("?", dtpBirthDate.Value.Date);

                    try
                    {
                        myConn.Open();
                        cmd.ExecuteNonQuery(); 
                        MessageBox.Show("Record added successfully.");
                        LoadChildRecords();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error adding data: " + ex.Message);
                    }
                }

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvChild.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record from the list first.");
                return;
            }
            int age;
            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Please enter a valid number for Age.");
                return;
            }

            if (age < 0 || age > 18)
            {
                MessageBox.Show("Age must be between 0 and 18.");
                return;
            }

            string query = "UPDATE ChildRecords SET FullName = ?, Barangay = ?, Gender = ?, Age = ?, BirthDate = ? WHERE ChildID = ?";

            using (OleDbConnection myConn = new OleDbConnection(connectionString))
            {
                using (OleDbCommand cmd = new OleDbCommand(query, myConn))
                {
                    cmd.Parameters.AddWithValue("?", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", cmbBarangay.Text);

                    cmd.Parameters.AddWithValue("?", cmbGender.Text);

                    int ageValue;
                    int.TryParse(txtAge.Text, out ageValue);
                    cmd.Parameters.AddWithValue("?", ageValue);

                    cmd.Parameters.AddWithValue("?", dtpBirthDate.Value.Date);

                    var selectedID = dgvChild.SelectedRows[0].Cells["ChildID"].Value;
                    cmd.Parameters.AddWithValue("?", Convert.ToInt32(selectedID));

                    try
                    {
                        myConn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record updated successfully!");
                            LoadChildRecords();
                        }
                        else
                        {
                            MessageBox.Show("Update failed. Record might not exist.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating data: " + ex.Message);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvChild.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this record? This action cannot be undone.",
                                                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM ChildRecords WHERE ChildID = ?";

                using (OleDbConnection myConn = new OleDbConnection(connectionString))
                {
                    using (OleDbCommand cmd = new OleDbCommand(query, myConn))
                    {
                        var selectedID = dgvChild.SelectedRows[0].Cells["ChildID"].Value;
                        cmd.Parameters.AddWithValue("?", Convert.ToInt32(selectedID));

                        try
                        {
                            myConn.Open();
                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("Record deleted successfully.");
                                LoadChildRecords(); 

                                ClearFields();

                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error deleting data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private void CalculateAge()
        {
            DateTime birthDate = dtpBirthDate.Value;
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age))
            {
                age--;
            }

            if (age < 0) age = 0;

            txtAge.Text = age.ToString();
        }
        private void txtAge_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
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
