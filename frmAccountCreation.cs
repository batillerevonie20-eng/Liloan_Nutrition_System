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
    public partial class frmAccountCreation : Form
    {
        public frmAccountCreation()
        {
            InitializeComponent();
            this.Load += frmAccountCreation_Load;
        }
        private void frmAccountCreation_Load(object sender, EventArgs e)
        {

            RoundPanel(panelContainer);
            SetRoundedTextBox(panel1);
            SetRoundedTextBox(panel2);
            SetRoundedTextBox(panel3);
            StyleButton(btnRegister, 8);
            StyleButton(btnBack, 8);

            cmbBarangay.Items.Clear();
            cmbBarangay.Items.AddRange(new string[] {
                "Cabadiangan", "Calero", "Catarman", "Cotcot", "Jubay",
                "Lataban", "Mambaling", "Poblacion", "San Roque",
                "San Vicente", "Santa Cruz", "Tabla", "Tayud", "Yati"
            });
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                cmbBarangay.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill out all fields to create your account.", "Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    using (OleDbTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            string sqlRes = "INSERT INTO Residents (FullName, Barangay, DateRegistered) VALUES (?, ?, ?)";
                            using (OleDbCommand cmdRes = new OleDbCommand(sqlRes, conn, trans))
                            {
                                cmdRes.Parameters.AddWithValue("?", txtFullName.Text.Trim());
                                cmdRes.Parameters.AddWithValue("?", cmbBarangay.Text);
                                cmdRes.Parameters.AddWithValue("?", DateTime.Now.ToShortDateString());
                                cmdRes.ExecuteNonQuery();
                            }

                            string sqlUser = "INSERT INTO Users (Username, [Password], FullName, [Role], Barangay) VALUES (?, ?, ?, ?, ?)";
                            using (OleDbCommand cmdUser = new OleDbCommand(sqlUser, conn, trans))
                            {
                                cmdUser.Parameters.AddWithValue("?", txtUsername.Text.Trim());
                                cmdUser.Parameters.AddWithValue("?", txtPassword.Text.Trim());
                                cmdUser.Parameters.AddWithValue("?", txtFullName.Text.Trim());
                                cmdUser.Parameters.AddWithValue("?", "Resident");
                                cmdUser.Parameters.AddWithValue("?", cmbBarangay.Text);
                                cmdUser.ExecuteNonQuery();
                            }

                            trans.Commit();
                            MessageBox.Show("Account successfully created! You can now log in to complete your profile.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            MessageBox.Show("Registration failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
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
        private void frmAccountCreation_Load_1(object sender, EventArgs e)
        {

        }
    }
}
