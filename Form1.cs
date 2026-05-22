using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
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
    public partial class frmLogin : Form
    {
        
        public frmLogin()
        {
            InitializeComponent();
        }
        public void RoundPanel(Panel p)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int r = 25;

            path.AddArc(0, 0, r, r, 180, 90);
            path.AddArc(p.Width - r, 0, r, r, 270, 90);
            path.AddArc(p.Width - r, p.Height - r, r, r, 0, 90);
            path.AddArc(0, p.Height - r, r, r, 90, 90);
            path.CloseFigure();

            p.Region = new Region(path);
        }
        private void frmLogin_Resize(object sender, EventArgs e)
        {
            panelContainer.Left = (this.ClientSize.Width - panelContainer.Width) / 2;
            panelContainer.Top = (this.ClientSize.Height - panelContainer.Height) / 2;
        }
        public void StyleButton(Button btn, int radius)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.Clear(btn.Parent.BackColor);

                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    int d = radius * 2;
                    path.StartFigure();
                    path.AddArc(0, 0, d, d, 180, 90);
                    path.AddArc(btn.Width - d, 0, d, d, 270, 90);
                    path.AddArc(btn.Width - d, btn.Height - d, d, d, 0, 90);
                    path.AddArc(0, btn.Height - d, d, d, 90, 90);
                    path.CloseFigure();

                    btn.Region = new Region(path);

                    using (var brush = new SolidBrush(btn.BackColor))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                }
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle,
                                     btn.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
        }
        private void SetRoundedTextBox(Panel pnl)
        {
            int r = 15;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, r, r, 180, 90);
            path.AddArc(pnl.Width - r, 0, r, r, 270, 90);
            path.AddArc(pnl.Width - r, pnl.Height - r, r, r, 0, 90);
            path.AddArc(0, pnl.Height - r, r, r, 90, 90);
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

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your credentials.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection myConn = DBHelper.GetConnection())
                {
                    string query = "SELECT UserID, [Role], Barangay, FullName FROM Users WHERE Username = ? AND [Password] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, myConn))
                    {
                        cmd.Parameters.AddWithValue("?", username);
                        cmd.Parameters.AddWithValue("?", password);

                        myConn.Open();
                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                UserSession.UserID = reader["UserID"].ToString();
                                UserSession.Role = reader["Role"].ToString();
                                UserSession.Username = username;
                                UserSession.Barangay = reader["Barangay"].ToString();
                                UserSession.FullName = reader["FullName"].ToString();

                                MessageBox.Show($"Welcome, {reader["FullName"]}!", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                frmDashboard dash = new frmDashboard();
                                dash.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid Username or Password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            RoundPanel(panelContainer);
            SetRoundedTextBox(pnlUserContainer);
            SetRoundedTextBox(pnlPasswordContainer);
            StyleButton(btnLogin, 8);
            StyleButton(btnResidentLogin, 8);
            this.AcceptButton = btnLogin;
            this.ActiveControl = txtUsername;
        }

        private void panelContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnResidentLogin_Click(object sender, EventArgs e)
        {
            using (var frm = new frmAccountCreation())
            {
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowDialog(this);
            }
        }
    }
}
