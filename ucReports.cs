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
    public partial class ucReports : UserControl
    {
        public ucReports()
        {
            InitializeComponent();
            this.Load += UcReports_Load;
        }
        private void UcReports_Load(object sender, EventArgs e)
        {
            RoundPanel(btnFilter, 18);

            RoundPanel(btnExportExcel, 18);

            LoadLiloanBarangays();

        }
        private void LoadDataGrid(string sql, string barangay)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Evonie Batiller\Downloads\evon\NutritionSys1.accdb"))
                {
                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    string searchBrgy = (string.IsNullOrEmpty(barangay) || barangay == "All") ? "%" : barangay;
                    cmd.Parameters.AddWithValue("@brgy", "%" + searchBrgy + "%");

                    if (conn.State == ConnectionState.Closed) conn.Open();

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvReports.DataSource = null;
                    dgvReports.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No records found in the database for: " + searchBrgy);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
        private void LoadLiloanBarangays()
        {
            cmbBarangay.Items.Clear();
            cmbBarangay.Items.Add("All");
            cmbBarangay.Items.Add("Cabadiangan");
            cmbBarangay.Items.Add("Calero");
            cmbBarangay.Items.Add("Catarman");
            cmbBarangay.Items.Add("Cotcot");
            cmbBarangay.Items.Add("Jubay");
            cmbBarangay.Items.Add("Lataban");
            cmbBarangay.Items.Add("Mulao");
            cmbBarangay.Items.Add("Poblacion");
            cmbBarangay.Items.Add("Pulo");
            cmbBarangay.Items.Add("San Roque");
            cmbBarangay.Items.Add("San Vicente");
            cmbBarangay.Items.Add("Santa Cruz");
            cmbBarangay.Items.Add("Tabla");
            cmbBarangay.Items.Add("Yati");

            cmbBarangay.SelectedIndex = 0; 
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

        private void panelTitle_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string selectedBrgy = cmbBarangay.SelectedItem?.ToString() ?? "";

            string sql = "SELECT * FROM ChildRecords WHERE Barangay LIKE @brgy";

            LoadDataGrid(sql, selectedBrgy);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvReports.Rows.Count == 0)
            {
                MessageBox.Show("There is no data in the table to export.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "Liloan_Nutrition_Masterlist_" + DateTime.Now.ToString("yyyyMMdd");

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    string[] columnNames = dgvReports.Columns.Cast<DataGridViewColumn>()
                                           .Select(column => column.HeaderText).ToArray();
                    sb.AppendLine(string.Join(",", columnNames));

                    foreach (DataGridViewRow row in dgvReports.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string[] cells = row.Cells.Cast<DataGridViewCell>()
                                             .Select(cell => cell.Value?.ToString()?.Replace(",", " ") ?? "").ToArray();
                            sb.AppendLine(string.Join(",", cells));
                        }
                    }

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString());
                    MessageBox.Show("Masterlist exported successfully to Excel!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export Error: " + ex.Message);
                }
            }
        }

        private void dgvReports_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
