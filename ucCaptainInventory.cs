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
    public partial class ucCaptainInventory : UserControl
    {
        private string selectedItemID = "";
        public ucCaptainInventory()
        {
            InitializeComponent();
            this.Load += ucCaptainInventory_Load;
        }
        private void ucCaptainInventory_Load(object sender, EventArgs e)
        {
            RoundPanel(btnAdd, 18);
            RoundPanel(btnUpdate, 18);
            RoundPanel(btnDelete, 18);
            RoundPanel(btnClear, 18);
            SetRoundedTextBox(panel4);
            SetRoundedTextBox(panel5);
            SetupComboBoxes();
            LoadInventoryData();

            dgvInventory.RowHeaderMouseClick += dgvInventory_RowHeaderMouseClick;
        }
        private void SetupComboBoxes()
        {
            cmbUnit.Items.Clear();
            cmbUnit.Items.AddRange(new string[] { "None", "Sacks", "Boxes", "Kilos", "Pieces", "Liters", "Trays" });

            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new string[] { "Food Supplies", "Medical/Supplements", "Equipment", "Hygiene Kits" });

            cmbUnit.SelectedIndex = 0; 
            cmbCategory.SelectedIndex = -1;
        }
        private void LoadInventoryData()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string query = "SELECT InventoryID, ItemName, Quantity, Unit, Category, DateRecorded, RecordedBy " +
                                   "FROM Inventory WHERE Barangay = ?";

                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("?", UserSession.Barangay);

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvInventory.DataSource = dt;
                    StyleGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message);
            }
        }
        private void ExecuteInventoryQuery(string sql, string action)
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    if (action == "Added")
                    {
                        cmd.Parameters.AddWithValue("?", UserSession.Barangay);
                        cmd.Parameters.AddWithValue("?", txtItemName.Text.Trim());

                        int qty = int.TryParse(txtQuantity.Text.Trim(), out int q) ? q : 0;
                        cmd.Parameters.AddWithValue("?", qty);

                        cmd.Parameters.AddWithValue("?", cmbUnit.Text);
                        cmd.Parameters.AddWithValue("?", cmbCategory.Text);
                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Date) { Value = DateTime.Now });

                        cmd.Parameters.AddWithValue("?", UserSession.FullName);
                    }
                    else if (action == "Updated")
                    {
                        cmd.Parameters.AddWithValue("?", txtItemName.Text.Trim());

                        int qty = int.TryParse(txtQuantity.Text.Trim(), out int q) ? q : 0;
                        cmd.Parameters.AddWithValue("?", qty);

                        cmd.Parameters.AddWithValue("?", cmbUnit.Text);
                        cmd.Parameters.AddWithValue("?", cmbCategory.Text);
                        cmd.Parameters.AddWithValue("?", selectedItemID);
                    }

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show($"{txtItemName.Text} has been successfully {action.ToLower()}!",
                                    "Liloan Inventory System", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadInventoryData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInventory.Rows[e.RowIndex];

                FillFieldsFromRow(row);
            }
        }

        private void dgvInventory_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInventory.Rows[e.RowIndex];
                FillFieldsFromRow(row);
            }
        }

        private void FillFieldsFromRow(DataGridViewRow row)
        {
            selectedItemID = row.Cells["InventoryID"].Value?.ToString();

            txtItemName.Text = row.Cells["ItemName"].Value?.ToString();
            txtQuantity.Text = row.Cells["Quantity"].Value?.ToString();
            cmbUnit.Text = row.Cells["Unit"].Value?.ToString();
            cmbCategory.Text = row.Cells["Category"].Value?.ToString();

            btnAdd.Enabled = false;

            txtQuantity.Focus();
        }

        private void ClearFields()
        {
            txtItemName.Clear();
            txtQuantity.Clear();
            cmbUnit.SelectedIndex = 0;
            cmbCategory.SelectedIndex = -1;

            selectedItemID = "";
            btnAdd.Enabled = true;

            txtItemName.Focus();
        }

        private bool IsInputValid()
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text) || cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in Item Name and select a Category.");
                return false;
            }
            return true;
        }

        private void StyleGrid()
        {
            if (dgvInventory.Columns.Contains("InventoryID"))
                dgvInventory.Columns["InventoryID"].Visible = false;

            if (dgvInventory.Columns.Contains("DateRecorded"))
            {
                dgvInventory.Columns["DateRecorded"].DefaultCellStyle.Format = "MMM dd, yyyy";
                dgvInventory.Columns["DateRecorded"].HeaderText = "Date Added";
            }

            dgvInventory.RowHeadersVisible = true;
            dgvInventory.RowHeadersWidth = 30; 

            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.ReadOnly = true;
            dgvInventory.MultiSelect = false;
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsInputValid()) return;

            string sql = "INSERT INTO Inventory (Barangay, ItemName, Quantity, Unit, Category, [DateRecorded], RecordedBy) " +
                         "VALUES (?, ?, ?, ?, ?, ?, ?)";

            ExecuteInventoryQuery(sql, "Added");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedItemID))
            {
                MessageBox.Show("Please select an item from the list to update.");
                return;
            }

            if (!IsInputValid()) return;

            string sql = "UPDATE Inventory SET ItemName = ?, Quantity = ?, Unit = ?, Category = ? " +
                         "WHERE InventoryID = ?";

            ExecuteInventoryQuery(sql, "Updated");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedItemID))
            {
                MessageBox.Show("Please select an item from the list to delete.");
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete", MessageBoxButtons.YesNo);

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    using (OleDbConnection conn = DBHelper.GetConnection())
                    {
                        string sql = "DELETE FROM Inventory WHERE InventoryID = ?";
                        OleDbCommand cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("?", selectedItemID);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Item deleted successfully.");

                        LoadInventoryData();  
                        ClearFields();      
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete Error: " + ex.Message);
                }
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panelActions_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
