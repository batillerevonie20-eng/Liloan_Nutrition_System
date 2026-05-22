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
    public partial class ucAllInventory : UserControl
    {
        public ucAllInventory()
        {
            InitializeComponent();
            this.Load += ucAllInventory_Load;

            dgvMasterInventory.CellFormatting += dgvMasterInventory_CellFormatting;
            cmbBarangayFilter.SelectedIndexChanged += cmbBarangayFilter_SelectedIndexChanged;
        }
        private void ucAllInventory_Load(object sender, EventArgs e)
        {
            SetRoundedTextBox(panelSearch);
            PopulateBarangayFilter();
            LoadAllInventory();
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
        private void cmbBarangayFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBarangayFilter.SelectedItem != null)
            {
                string selectedBarangay = cmbBarangayFilter.SelectedItem.ToString();
                LoadAllInventory(selectedBarangay);
            }
        }
        private void LoadAllInventory(string barangay = "All")
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = "SELECT * FROM Inventory";

                    if (barangay != "All")
                    {
                        sql += " WHERE Barangay = ?";
                    }

                    sql += " ORDER BY DateRecorded DESC";

                    OleDbDataAdapter adapter = new OleDbDataAdapter(sql, conn);

                    if (barangay != "All")
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("?", barangay);
                    }

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvMasterInventory.DataSource = dt;

                    int criticalCount = dt.AsEnumerable().Count(row =>
                        row.Field<int>("Quantity") <= row.Field<int>("MinThreshold"));

                    lblCriticalCount.Text = $"CRITICAL ITEMS: {criticalCount}";
                    lblTotalItems.Text = $"TOTAL ITEMS: {dt.Rows.Count}";

                    lblCriticalCount.ForeColor = criticalCount > 0 ? Color.Red : Color.Black;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        private void PopulateBarangayFilter()
        {
            cmbBarangayFilter.Items.Clear();
            cmbBarangayFilter.Items.Add("All"); 
            cmbBarangayFilter.Items.AddRange(new string[] {
        "Calero", "Cabadiangan", "Catarman", "Cotcot", "Jubay",
        "Lataban", "Mulao", "Poblacion", "San Roque",
        "San Vicente", "Santa Cruz", "Tabla", "Tayud", "Yati"
    });
            cmbBarangayFilter.SelectedIndex = 0;
        }

        private void txtSearchItem_TextChanged(object sender, EventArgs e)
        {
            if (dgvMasterInventory.DataSource is DataTable dt)
            {
                string filter = string.Format("ItemName LIKE '%{0}%'", txtSearchItem.Text.Replace("'", "''"));
                dt.DefaultView.RowFilter = filter;

                int searchCritical = dt.DefaultView.ToTable().AsEnumerable()
                                       .Count(row => row.Field<int>("Quantity") <= row.Field<int>("MinThreshold"));

                lblCriticalCount.Text = $"CRITICAL ITEMS: {searchCritical}";
                lblTotalItems.Text = $"RESULTS: {dt.DefaultView.Count}";
            }
        }
        private void dgvMasterInventory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex == dgvMasterInventory.NewRowIndex) return;

            if (dgvMasterInventory.Columns[e.ColumnIndex].Name == "Quantity" && e.Value != null)
            {
                int quantity = Convert.ToInt32(e.Value);

                int threshold = Convert.ToInt32(dgvMasterInventory.Rows[e.RowIndex].Cells["MinThreshold"].Value);

                if (quantity <= threshold)
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(dgvMasterInventory.Font, FontStyle.Bold);
                    dgvMasterInventory.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230); 
                }
                else
                {
                    e.CellStyle.ForeColor = Color.Black;
                    e.CellStyle.Font = new Font(dgvMasterInventory.Font, FontStyle.Regular);
                    dgvMasterInventory.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                }
            }
        }
        private void panelActions_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvMasterInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
