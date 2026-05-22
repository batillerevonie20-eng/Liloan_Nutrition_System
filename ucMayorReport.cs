using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO; 
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Liloan_Nutrition_System.Helpers;

namespace Liloan_Nutrition_System
{
    public partial class ucMayorReport : UserControl
    {
        public ucMayorReport()
        {
            InitializeComponent();
            this.Load += UcMayorReport_Load;
        }

        private void UcMayorReport_Load(object sender, EventArgs e)
        {
            LoadAllReports();
        }

        private void LoadAllReports()
        {
            using (OleDbConnection conn = DBHelper.GetConnection())
            {
                try
                {
                    conn.Open();

                    try
                    {
                        DataTable dtResidents = new DataTable();
                        string resSql = "SELECT [FullName], [Age], [Gender], [Classification], [Barangay], [DateRegistered] FROM Residents";
                        using (var adapter = new OleDbDataAdapter(resSql, conn))
                        {
                            adapter.Fill(dtResidents);
                        }
                        dgvResidentsReport.DataSource = dtResidents;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Report Load Error (Residents): " + ex.Message);
                    }

                    try
                    {
                        DataTable dtPrograms = new DataTable();

                        string progSql = "SELECT [ProgramID], [ProgramName], [Description], [TargetDate], [EndDate], [Status] FROM Programs";
                        using (var adapter = new OleDbDataAdapter(progSql, conn))
                        {
                            adapter.Fill(dtPrograms);
                        }

                        var columnNames = dtPrograms.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
                        Debug.WriteLine("Programs table columns: " + string.Join(", ", columnNames));

                        dgvProgramsReport.DataSource = dtPrograms;

                        SafeSetColumnHeader(dgvProgramsReport, "ProgramName", "Program Name");
                        SafeSetColumnHeader(dgvProgramsReport, "Description", "Description");
                        SafeSetColumnHeader(dgvProgramsReport, "TargetDate", "Date Scheduled");
                        SafeSetColumnHeader(dgvProgramsReport, "EndDate", "End Date");
                        SafeSetColumnHeader(dgvProgramsReport, "Status", "Status");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Report Load Error (Programs): " + ex.Message);
                    }

                    try
                    {
                        DataTable dtInventory = new DataTable();
                        string invSql = "SELECT [Barangay], [ItemName], [Quantity], [Unit], [Category], [MinThreshold] FROM Inventory";
                        using (var adapter = new OleDbDataAdapter(invSql, conn))
                        {
                            adapter.Fill(dtInventory);
                        }
                        dgvInventoryReport.DataSource = dtInventory;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Report Load Error (Inventory): " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Report Load Error: " + ex.Message);
                }
            }
        }

        private void SafeSetColumnHeader(DataGridView dgv, string columnName, string headerText)
        {
            if (dgv?.Columns == null) return;

            DataGridViewColumn found = null;
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (string.Equals(col.Name, columnName, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(col.HeaderText, columnName, StringComparison.OrdinalIgnoreCase))
                {
                    found = col;
                    break;
                }
            }

            if (found != null)
            {
                found.HeaderText = headerText;
            }
        }

    

        private void btnExportResidents_Click(object sender, EventArgs e)
        {
            ExportToExcel(dgvResidentsReport, "Municipal_Residents_Report");
        }

        private void btnExportPrograms_Click(object sender, EventArgs e)
        {
            ExportToExcel(dgvProgramsReport, "Municipal_Programs_Report");
        }

        private void btnExportInventory_Click(object sender, EventArgs e)
        {
            ExportToExcel(dgvInventoryReport, "Master_Inventory_Report");
        }

        private void ExportToExcel(DataGridView dgv, string fileNamePrefix)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Warning");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            sfd.FileName = $"{fileNamePrefix}_{DateTime.Now:yyyyMMdd}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

           
                    var headers = dgv.Columns.Cast<DataGridViewColumn>()
                                    .Select(c => "\"" + c.HeaderText + "\"");
                    sb.AppendLine(string.Join(",", headers));

                 
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            var cells = row.Cells.Cast<DataGridViewCell>()
                                         .Select(c => "\"" + (c.Value?.ToString().Replace("\"", "\"\"") ?? "") + "\"");
                            sb.AppendLine(string.Join(",", cells));
                        }
                    }

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show($"{fileNamePrefix} exported successfully!", "Success");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export failed: " + ex.Message);
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }
    }
}