using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Liloan_Nutrition_System.Helpers;

namespace Liloan_Nutrition_System
{
    public partial class ucBrowsePrograms : UserControl
    {
        public ucBrowsePrograms()
        {
            InitializeComponent();
            this.Load += ucBrowsePrograms_Load;
        }

        private void ucBrowsePrograms_Load(object sender, EventArgs e)
        {
            SetRoundedTextBox(panelSearch);
            LoadPrograms();
        }

        private void LoadPrograms(string searchFilter = "")
        {
            try
            {
                flpProgramsContainer.Controls.Clear();

                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = @"SELECT p.ProgramID, p.ProgramName, p.Description, p.TargetDate, p.EndDate, a.Status 
                                   FROM Programs p 
                                   LEFT JOIN (
                                       SELECT ProgramID, Status 
                                       FROM ProgramApplications 
                                       WHERE ResidentName = ?
                                   ) a ON p.ProgramID = a.ProgramID 
                                   WHERE p.Status = 'Active'";

                    if (!string.IsNullOrEmpty(searchFilter))
                    {
                        sql += " AND p.ProgramName LIKE ?";
                    }

                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", UserSession.FullName);
                    if (!string.IsNullOrEmpty(searchFilter))
                    {
                        cmd.Parameters.AddWithValue("?", "%" + searchFilter + "%");
                    }

                    conn.Open();
                    OleDbDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        CreateProgramCard(
                            reader["ProgramID"].ToString(),
                            reader["ProgramName"].ToString(),
                            reader["Description"].ToString(),
                            $"{Convert.ToDateTime(reader["TargetDate"]):MMM dd} - {Convert.ToDateTime(reader["EndDate"]):MMM dd, yyyy}",
                            reader["Status"]?.ToString() 
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading programs: " + ex.Message);
            }
        }

        private void CreateProgramCard(string id, string name, string desc, string schedule, string appStatus)
        {
            // Main Card Panel
            Panel card = new Panel();
            card.Size = new Size(300, 200);
            card.BackColor = Color.White;
            card.Margin = new Padding(15);
            card.Padding = new Padding(15);

            // Program Title
            Label lblTitle = new Label();
            lblTitle.Text = name.ToUpper();
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 48);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 35;

            // Schedule Label
            Label lblSchedule = new Label();
            lblSchedule.Text = "📅 " + schedule;
            lblSchedule.Font = new Font("Segoe UI", 8, FontStyle.Regular);
            lblSchedule.ForeColor = Color.Gray;
            lblSchedule.Dock = DockStyle.Top;
            lblSchedule.Height = 20;

            // Status Badge (Visual indicator if applied)
            Label lblBadge = new Label();
            lblBadge.AutoSize = false;
            lblBadge.Size = new Size(100, 22);
            lblBadge.Location = new Point(15, 160);
            lblBadge.TextAlign = ContentAlignment.MiddleCenter;
            lblBadge.Font = new Font("Segoe UI", 8, FontStyle.Bold);

            if (string.IsNullOrEmpty(appStatus))
            {
                lblBadge.Text = "NOT APPLIED";
                lblBadge.BackColor = Color.FromArgb(240, 240, 240);
                lblBadge.ForeColor = Color.Gray;
            }
            else
            {
                lblBadge.Text = appStatus.ToUpper();
                lblBadge.BackColor = appStatus == "Approved" ? Color.LightGreen : (appStatus == "Pending" ? Color.Khaki : Color.LightCoral);
                lblBadge.ForeColor = Color.Black;
            }

            // Description (Centered)
            Label lblDesc = new Label();
            lblDesc.Text = desc;
            lblDesc.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblDesc.ForeColor = Color.FromArgb(64, 64, 64);
            lblDesc.Location = new Point(15, 65);
            lblDesc.Size = new Size(270, 80);

            // Apply Button
            Button btnAction = new Button();
            btnAction.Size = new Size(90, 35);
            btnAction.Location = new Point(195, 150);
            btnAction.FlatStyle = FlatStyle.Flat;
            btnAction.Cursor = Cursors.Hand;
            btnAction.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            if (string.IsNullOrEmpty(appStatus))
            {
                btnAction.Text = "APPLY";
                btnAction.BackColor = Color.FromArgb(31, 30, 68);
                btnAction.ForeColor = Color.White;
                btnAction.Click += (s, e) => { ExecuteApplication(id, name); };
            }
            else
            {
                btnAction.Text = "VIEW";
                btnAction.BackColor = Color.FromArgb(240, 240, 240); 
                btnAction.ForeColor = Color.FromArgb(31, 30, 68);
                btnAction.FlatAppearance.BorderSize = 0;

                btnAction.Click += (s, e) => { ShowApplicationDetails(id, name); };
            }

            card.Controls.Add(btnAction);
            card.Controls.Add(lblBadge);
            card.Controls.Add(lblDesc);
            card.Controls.Add(lblSchedule);
            card.Controls.Add(lblTitle);

            flpProgramsContainer.Controls.Add(card);

            RoundPanel(card, 15);
            RoundPanel(btnAction, 10);
            RoundPanel(lblBadge, 8);
        }

        private void ExecuteApplication(string progID, string progName)
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string insertSql = "INSERT INTO ProgramApplications (ProgramID, ResidentName, Barangay, ApplicationDate, Status) VALUES (?, ?, ?, ?, ?)";
                    using (OleDbCommand insertCmd = new OleDbCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("?", progID);
                        insertCmd.Parameters.AddWithValue("?", UserSession.FullName);
                        insertCmd.Parameters.AddWithValue("?", UserSession.Barangay);
                        insertCmd.Parameters.AddWithValue("?", DateTime.Now.ToShortDateString());
                        insertCmd.Parameters.AddWithValue("?", "Pending");

                        conn.Open();
                        insertCmd.ExecuteNonQuery();
                        MessageBox.Show("Successfully applied for " + progName + "!", "Liloan Nutrition System");
                        LoadPrograms();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Application failed: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadPrograms(txtSearch.Text.Trim());
        }
        private void ShowApplicationDetails(string progID, string progName)
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    string sql = "SELECT Status, ApplicationDate FROM ProgramApplications WHERE ProgramID = ? AND ResidentName = ?";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", progID);
                    cmd.Parameters.AddWithValue("?", UserSession.FullName);

                    conn.Open();
                    OleDbDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string status = reader["Status"].ToString();
                        string date = Convert.ToDateTime(reader["ApplicationDate"]).ToShortDateString();

                        MessageBox.Show($"Program: {progName}\nApplied On: {date}\nCurrent Status: {status}",
                                        "Application Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving details: " + ex.Message);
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
                using (Pen pen = new Pen(Color.DarkGray, 2f)) { e.Graphics.DrawPath(pen, path); }
            };
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}