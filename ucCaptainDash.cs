using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;
using Liloan_Nutrition_System.Helpers;

namespace Liloan_Nutrition_System
{
    public partial class ucCaptainDash : UserControl
    {
        public ucCaptainDash()
        {
            InitializeComponent();
            this.Load += UcCaptainDash_Load;
        }

        private void UcCaptainDash_Load(object sender, EventArgs e)
        {
            LoadCaptainDashboard();
        }

        private void LoadCaptainDashboard()
        {
            string brgy = UserSession.Barangay;

            using (OleDbConnection conn = DBHelper.GetConnection())
            {
                try
                {
                    conn.Open();

                    lblTotalChildren.Text = GetCount(conn, "SELECT COUNT(*) FROM Residents WHERE Classification = 'Child' AND Barangay = ?", brgy);
                    lblTotalSeniors.Text = GetCount(conn, "SELECT COUNT(*) FROM Residents WHERE Classification = 'Senior Citizen' AND Barangay = ?", brgy);
                    lblTotalPregnant.Text = GetCount(conn, "SELECT COUNT(*) FROM Residents WHERE Classification = 'Pregnant' AND Barangay = ?", brgy);
                    lblTotalResidents.Text = GetCount(conn, "SELECT COUNT(*) FROM Residents WHERE Barangay = ?", brgy);

                    DataTable dtApproved = new DataTable();
                    string reqSql = "SELECT ItemService, Quantity, Purpose, Status, RequestDate FROM Requests WHERE Barangay = ? AND Status = 'Approved' ORDER BY RequestDate DESC";
                    using (OleDbCommand cmd = new OleDbCommand(reqSql, conn))
                    {
                        cmd.Parameters.AddWithValue("?", brgy);
                        new OleDbDataAdapter(cmd).Fill(dtApproved);
                    }
                    dgvApprovedRequests.DataSource = dtApproved;

                    DataTable dtInventory = new DataTable();
                    string invSql = "SELECT ItemName, Quantity, Unit, MinThreshold FROM Inventory WHERE Barangay = ? AND Quantity <= MinThreshold";
                    using (OleDbCommand cmd = new OleDbCommand(invSql, conn))
                    {
                        cmd.Parameters.AddWithValue("?", brgy);
                        new OleDbDataAdapter(cmd).Fill(dtInventory);
                    }
                    dgvCriticalInventory.DataSource = dtInventory;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dashboard Load Error: " + ex.Message);
                }
            }
        }

        private string GetCount(OleDbConnection conn, string sql, string brgy)
        {
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("?", brgy);
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "0";
            }
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

      

    }
}