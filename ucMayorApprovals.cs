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
    public partial class ucMayorApprovals : UserControl
    {
        private string selectedRequestID = "";

        public ucMayorApprovals()
        {
            InitializeComponent();
            this.Load += ucMayorApprovals_Load;
        }
        private void ucMayorApprovals_Load(object sender, EventArgs e)
        {
            RoundPanel(btnApprove, 18);
            RoundPanel(btnDeny, 18);
            SetRoundedTextBox(panel2);
            LoadPendingRequests();
        }
        private void LoadPendingRequests()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string query = "SELECT RequestID, Barangay, ItemService, Quantity, Purpose, RequestedBy, RequestDate " +
                                   "FROM Requests WHERE Status = 'Pending' ORDER BY RequestDate DESC";

                    OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPendingRequests.DataSource = dt;

                    if (dgvPendingRequests.Columns.Contains("RequestID"))
                        dgvPendingRequests.Columns["RequestID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requests: " + ex.Message);
            }
        }
        private void dgvPendingRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedRequestID = dgvPendingRequests.Rows[e.RowIndex].Cells["RequestID"].Value.ToString();
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            UpdateStatus("Approved");
        }

        private void btnDeny_Click(object sender, EventArgs e)
        {
            UpdateStatus("Denied");
        }

        private void UpdateStatus(string newStatus)
        {
            if (string.IsNullOrEmpty(selectedRequestID))
            {
                MessageBox.Show("Please select a request from the list first.");
                return;
            }

            if (newStatus == "Denied" && string.IsNullOrWhiteSpace(txtRemarks.Text))
            {
                MessageBox.Show("Please provide a reason in the Remarks box before denying.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = "UPDATE Requests SET Status = ?, AdminRemarks = ? WHERE RequestID = ?";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    cmd.Parameters.AddWithValue("?", newStatus);
                    cmd.Parameters.AddWithValue("?", txtRemarks.Text.Trim());
                    cmd.Parameters.AddWithValue("?", selectedRequestID);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show($"Request {newStatus} successfully.");

                    txtRemarks.Clear();
                    LoadPendingRequests();
                    selectedRequestID = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status: " + ex.Message);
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
        private void panelActions_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvPendingRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
