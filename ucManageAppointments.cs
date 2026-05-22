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
    public partial class ucManageAppointments : UserControl
    {
        private string selectedID = "";

        public ucManageAppointments()
        {
            InitializeComponent();
            this.Load += ucManageAppointments_Load;
        }

        private void ucManageAppointments_Load(object sender, EventArgs e)
        {
            RoundPanel(btnUpdate, 18);
            RoundPanel(btnCancelAppt, 18);
            RoundPanel(btnClear, 18);
            SetRoundedTextBox(panel2);

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "Pending", "Approved", "Completed", "Rescheduled" });

            LoadAppointments();
        }

        private void LoadAppointments()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = @"SELECT AppointmentID, ResidentName, ServiceType, AppointmentDate, AppointmentTime, Status, Remarks 
                                   FROM Appointments WHERE Barangay = ? 
                                   ORDER BY AppointmentDate DESC, AppointmentTime DESC";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", UserSession.Barangay);

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvAppointments.DataSource = dt;

                    if (dgvAppointments.Columns.Contains("AppointmentID"))
                        dgvAppointments.Columns["AppointmentID"].Visible = false;

                    if (dgvAppointments.Columns.Contains("ServiceType"))
                        dgvAppointments.Columns["ServiceType"].HeaderText = "Service Requested";

                    if (dgvAppointments.Columns.Contains("AppointmentTime"))
                        dgvAppointments.Columns["AppointmentTime"].HeaderText = "Scheduled Time";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading appointments: " + ex.Message); }
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];
                selectedID = row.Cells["AppointmentID"].Value.ToString();

                lblResidentName.Text = "Resident: " + row.Cells["ResidentName"].Value.ToString();
                lblServiceType.Text = "Service: " + row.Cells["ServiceType"].Value.ToString();

                string dateStr = Convert.ToDateTime(row.Cells["AppointmentDate"].Value).ToShortDateString();
                string timeStr = row.Cells["AppointmentTime"].Value?.ToString() ?? "N/A";

                lblCurrentDate.Text = $"Current Schedule: {dateStr} at {timeStr}";

                cmbStatus.Text = row.Cells["Status"].Value.ToString();
                txtRemarks.Text = row.Cells["Remarks"].Value.ToString();
                dtpReschedule.Value = Convert.ToDateTime(row.Cells["AppointmentDate"].Value);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedID))
            {
                MessageBox.Show("Please select an appointment from the list first.");
                return;
            }

            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = "UPDATE Appointments SET Status = ?, Remarks = ?, AppointmentDate = ? WHERE AppointmentID = ?";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);

                    cmd.Parameters.AddWithValue("?", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("?", txtRemarks.Text);
                    cmd.Parameters.AddWithValue("?", dtpReschedule.Value.ToShortDateString());
                    cmd.Parameters.AddWithValue("?", selectedID);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Appointment status updated successfully!", "Liloan Nutrition System");
                    LoadAppointments();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error updating appointment: " + ex.Message); }
        }

        private void btnCancelAppt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedID)) return;

            DialogResult res = MessageBox.Show("Are you sure you want to cancel this appointment?", "Confirm", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                cmbStatus.Text = "Cancelled";
                btnUpdate_Click(sender, e);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            selectedID = "";
            lblResidentName.Text = "Resident:";
            lblServiceType.Text = "Service:";
            lblCurrentDate.Text = "Current Date:";
            txtRemarks.Clear();
            cmbStatus.SelectedIndex = -1;
            dtpReschedule.Value = DateTime.Now;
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
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(1, 1, r, r, 180, 90);
            path.AddArc(pnl.Width - r - 1, 1, r, r, 270, 90);
            path.AddArc(pnl.Width - r - 1, pnl.Height - r - 1, r, r, 0, 90);
            path.AddArc(1, pnl.Height - r - 1, r, r, 90, 90);
            path.CloseFigure();
            pnl.Region = new Region(path);
            pnl.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(Color.DarkGray, 2f)) { e.Graphics.DrawPath(pen, path); }
            };
        }
        private void dgvAppointments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
