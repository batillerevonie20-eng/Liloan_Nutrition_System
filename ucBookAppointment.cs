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
    public partial class ucBookAppointment : UserControl
    {
        public ucBookAppointment()
        {
            InitializeComponent();
            this.Load += ucBookAppointment_Load;
            this.dtpDate.ValueChanged += dtpDate_ValueChanged;
        }

        private void ucBookAppointment_Load(object sender, EventArgs e)
        {
            RoundPanel(btnBook, 18);
            PopulateServices();
            LoadMyAppointments();
            RefreshAvailableTimeSlots();
        }

        private void PopulateServices()
        {
            cmbService.Items.Clear();
            cmbService.Items.Add("Medical Check-up");
            cmbService.Items.Add("Dental Consultation");
            cmbService.Items.Add("Nutritional Counseling");
            cmbService.Items.Add("General Inquiry");
            cmbService.SelectedIndex = 0;
        }

        private void RefreshAvailableTimeSlots()
        {
            cmbTime.Items.Clear();
            DayOfWeek selectedDay = dtpDate.Value.DayOfWeek;

            if (selectedDay == DayOfWeek.Sunday)
            {
                btnBook.Enabled = false;
                MessageBox.Show("The health center is closed on Sundays. Please select a weekday or Saturday morning.", "Closed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<string> allSlots;
            if (selectedDay == DayOfWeek.Saturday)
            {
                allSlots = new List<string> { "08:00 AM", "09:00 AM", "10:00 AM", "11:00 AM" };
            }
            else
            {
                allSlots = new List<string> {
            "08:00 AM", "09:00 AM", "10:00 AM", "11:00 AM",
            "01:00 PM", "02:00 PM", "03:00 PM", "04:00 PM"
        };
            }

            List<string> bookedSlots = new List<string>();

            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = "SELECT AppointmentTime FROM Appointments WHERE AppointmentDate = ? AND Status <> 'Cancelled'";

                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("?", dtpDate.Value.ToShortDateString());
                        conn.Open();

                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookedSlots.Add(reader["AppointmentTime"].ToString());
                            }
                        }
                    }
                }
                foreach (string slot in allSlots)
                {
                    if (bookedSlots.Contains(slot))
                    {
                        cmbTime.Items.Add($"{slot} (Booked)");
                    }
                    else
                    {
                        cmbTime.Items.Add(slot);
                    }
                }

                if (cmbTime.Items.Count > 0)
                {
                    cmbTime.SelectedIndex = 0;
                    btnBook.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking availability: " + ex.Message);
            }
        }

        private void LoadMyAppointments()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = @"SELECT ServiceType, AppointmentDate, AppointmentTime, Status, Remarks 
                                   FROM Appointments WHERE ResidentName = ? 
                                   ORDER BY AppointmentDate DESC, AppointmentTime DESC";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", UserSession.FullName);

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvMyStatus.DataSource = dt;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading history: " + ex.Message); }
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (cmbService.SelectedItem == null || cmbTime.SelectedItem == null)
            {
                MessageBox.Show("Please select both a service and a time slot.", "Validation Error");
                return;
            }

            DayOfWeek selectedDay = dtpDate.Value.DayOfWeek;
            string selectedTime = cmbTime.SelectedItem.ToString();

            if (selectedDay == DayOfWeek.Sunday)
            {
                MessageBox.Show("Cannot book appointments on a Sunday.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedDay == DayOfWeek.Saturday && selectedTime.Contains("PM"))
            {
                MessageBox.Show("On Saturdays, bookings are only allowed up to 11:00 AM.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedTime.Contains("(Booked)"))
            {
                MessageBox.Show("This time slot is already taken. Please choose an available time slot.", "Time Slot Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = @"INSERT INTO Appointments (ResidentName, Barangay, AppointmentDate, AppointmentTime, Status, ServiceType) 
                           VALUES (?, ?, ?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("?", UserSession.FullName);
                        cmd.Parameters.AddWithValue("?", UserSession.Barangay);
                        cmd.Parameters.AddWithValue("?", dtpDate.Value.ToShortDateString());
                        cmd.Parameters.AddWithValue("?", selectedTime.Replace(" (Booked)", "").Trim());
                        cmd.Parameters.AddWithValue("?", "Pending");
                        cmd.Parameters.AddWithValue("?", cmbService.SelectedItem.ToString());

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Appointment successfully booked for {dtpDate.Value.ToShortDateString()} at {selectedTime}!", "Liloan Nutrition System");

                        LoadMyAppointments();
                        RefreshAvailableTimeSlots();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Booking failed: " + ex.Message);
            }
        }
        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            RefreshAvailableTimeSlots();
        }

        private void dgvMyStatus_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvMyStatus.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                switch (status)
                {
                    case "Pending": e.CellStyle.BackColor = Color.Khaki; break;
                    case "Approved": e.CellStyle.BackColor = Color.LightGreen; break;
                    case "Completed": e.CellStyle.BackColor = Color.LightBlue; break;
                    case "Rescheduled": e.CellStyle.BackColor = Color.Orange; break;
                    case "Cancelled": e.CellStyle.BackColor = Color.LightCoral; break;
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
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
