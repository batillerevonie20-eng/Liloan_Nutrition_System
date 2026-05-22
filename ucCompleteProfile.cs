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
    public partial class ucCompleteProfile : UserControl
    {
        public ucCompleteProfile()
        {
            InitializeComponent();
            this.Load += ucCompleteProfile_Load;
            this.dtpBirthDate.ValueChanged += new EventHandler(dtpBirthDate_ValueChanged);
        }
        private void ucCompleteProfile_Load(object sender, EventArgs e)
        {
            txtFullName.Text = UserSession.FullName;
            txtFullName.ReadOnly = true;

            LoadExistingProfile();

            RoundPanel(btnSave, 18);
            RoundPanel(btnUpdate, 18);
            SetRoundedTextBox(panel2);
            SetRoundedTextBox(panel4);
        }
        private void LoadExistingProfile()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = "SELECT Age, Gender, BirthDate, [Classification] FROM Residents WHERE FullName = ? AND Barangay = ?";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", UserSession.FullName);
                    cmd.Parameters.AddWithValue("?", UserSession.Barangay);

                    conn.Open();
                    OleDbDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        if (reader["Age"] != DBNull.Value) txtAge.Text = reader["Age"].ToString();
                        if (reader["Gender"] != DBNull.Value) cmbGender.Text = reader["Gender"].ToString();
                        if (reader["Classification"] != DBNull.Value) cmbResidentType.Text = reader["Classification"].ToString();
                        if (reader["BirthDate"] != DBNull.Value) dtpBirthDate.Value = Convert.ToDateTime(reader["BirthDate"]);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading profile: " + ex.Message); }
        }

        private void dtpBirthDate_ValueChanged(object sender, EventArgs e)
        {
            DateTime birthDate = dtpBirthDate.Value;
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;

            txtAge.Text = age.ToString();

            if (age <= 12) cmbResidentType.Text = "Child";
            else if (age >= 60) cmbResidentType.Text = "Senior Citizen";
            else cmbResidentType.Text = "Regular";
        }
        private void ExecuteProfileUpdate(string successMessage)
        {
            if (cmbGender.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtAge.Text))
            {
                MessageBox.Show("Please ensure Birthdate and Gender are filled.", "Validation");
                return;
            }

            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = @"UPDATE Residents SET Age=?, Gender=?, BirthDate=?, [Classification]=? 
                                   WHERE FullName=? AND Barangay=?";

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", int.Parse(txtAge.Text));
                    cmd.Parameters.AddWithValue("?", cmbGender.Text);
                    cmd.Parameters.AddWithValue("?", dtpBirthDate.Value.ToShortDateString());
                    cmd.Parameters.AddWithValue("?", cmbResidentType.Text);

                    cmd.Parameters.AddWithValue("?", UserSession.FullName);
                    cmd.Parameters.AddWithValue("?", UserSession.Barangay);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show(successMessage, "Liloan Nutrition System");
                }
            }
            catch (Exception ex) { MessageBox.Show("Database Error: " + ex.Message); }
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ExecuteProfileUpdate("Profile successfully saved!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ExecuteProfileUpdate("Profile successfully updated!");
        }

        private void panelForm_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
