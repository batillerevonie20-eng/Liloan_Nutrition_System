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
    public partial class ucViewPrograms : UserControl
    {
        public ucViewPrograms()
        {
            InitializeComponent();
            this.Load += ucViewPrograms_Load;
        }

        private void ucViewPrograms_Load(object sender, EventArgs e)
        {
            
            SetRoundedTextBox(panelSearch);
            LoadPrograms();
            StyleGrid();
        }
        private void LoadPrograms(string searchTerm = "")
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string query = "SELECT ProgramName, [Description], TargetDate, [Status] FROM Programs WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        query += " AND (ProgramName LIKE ? OR [Description] LIKE ?)";
                    }

                    query += " ORDER BY TargetDate DESC";

                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        cmd.Parameters.AddWithValue("?", "%" + searchTerm + "%");
                        cmd.Parameters.AddWithValue("?", "%" + searchTerm + "%");
                    }

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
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
        private void StyleGrid()
        {
            dgvPrograms.ReadOnly = true;
            dgvPrograms.AllowUserToAddRows = false;
            dgvPrograms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrograms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvPrograms.Columns.Contains("TargetDate"))
            {
                dgvPrograms.Columns["TargetDate"].DefaultCellStyle.Format = "MMM dd, yyyy";
                dgvPrograms.Columns["TargetDate"].HeaderText = "Scheduled Date";
            }

            dgvPrograms.CellFormatting += dgvPrograms_CellFormatting;
        }

        private void dgvPrograms_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvPrograms.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                if (status == "Active" || status == "Ongoing")
                {
                    e.CellStyle.ForeColor = Color.Green;
                    e.CellStyle.Font = new Font(dgvPrograms.Font, FontStyle.Bold);
                }
                else if (status == "Cancelled" || status == "Postponed")
                {
                    e.CellStyle.ForeColor = Color.Red;
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadPrograms(txtSearch.Text.Trim());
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelActions_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
