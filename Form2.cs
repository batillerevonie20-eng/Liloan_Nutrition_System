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

namespace Liloan_Nutrition_System
{
    public partial class frmDashboard : Form
    {
        private OleDbConnection? myConn;
        public frmDashboard()
        {
            InitializeComponent();

            this.Shown += frmDashboard_Shown;
            this.Resize += frmDashboard_Resize;

        }

        private void GenerateSidebar(string role)
        {
            navPanel.Controls.Clear();

            switch (role)
            {
                case "Admin":
                    AddNavButton("Dashboard");
                    AddNavButton("Manage Captains");
                    AddNavButton("Manage Programs");
                    AddNavButton("Mayor's Approvals");
                    AddNavButton("All Inventory");
                    AddNavButton("Reports");
                    break;
                case "Barangay Captain":
                    AddNavButton("Captain's Dashboard");
                    AddNavButton("Manage LGU Staff");
                    AddNavButton("Captain Inventory");
                    AddNavButton("Request Form");
                    AddNavButton("View Programs");
                    break;
                case "LGU Staff":
                    AddNavButton("LGU's Dashboard");
                    AddNavButton("Resident Registration");
                    AddNavButton("Manage Appointments");
                    AddNavButton("Program Applications");
                    AddNavButton("Staff Inventory");
                    AddNavButton("Request Form");
                    break;
                case "Resident":
                    AddNavButton("Complete Profile");
                    AddNavButton("Browse Programs");
                    AddNavButton("Book Appointment");
                    break;
            }
        }
        private void AddNavButton(string text)
        {
            Button btn = new Button();
            btn.Text = text;

            btn.Size = new Size(navPanel.Width - 20, 50);
            btn.Margin = new Padding(10, 5, 10, 5);

            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;

            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;

            RoundControl(btn, 10);
            ApplyHoverEffect(btn);

            btn.Click += Navigation_Click;
            navPanel.Controls.Add(btn);
        }
        private void Navigation_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string target = btn.Text.Trim();

            panelMain.Controls.Clear();
            UserControl uc = null;

            switch (target)
            {
                case "Dashboard":
                    uc = new ucDash();
                    break;
                case "Barangays":
                    uc = new ucBarangays();
                    break;
                case "Manage Captains":
                    uc = new ucUserManagement();
                    break;
                case "Manage Programs":
                    uc = new ucManagePrograms();
                    break;
                case "All Inventory":
                    uc = new ucAllInventory();
                    break;
                case "Manage LGU Staff":
                    uc = new ManageLGUStaff();
                    break;
                case "Captain Inventory":
                    uc = new ucCaptainInventory();
                    break;
                case "Request Form":
                    uc = new ucRequestForm();
                    break;
                case "Mayor's Approvals":
                    uc = new ucMayorApprovals();
                    break;
                case "View Programs":
                    uc = new ucViewPrograms();
                    break;
                case "Resident Registration":
                    uc = new ucWalkInRegistration();
                    break;
                case "Manage Appointments":
                    uc = new ucManageAppointments();
                    break;
                case "Program Applications":
                    uc = new ucProgramApplications();
                    break;
                case "Staff Inventory":
                    uc = new ucCaptainInventory();
                    break;
                case "Complete Profile":
                    uc = new ucCompleteProfile();
                    break;
                case "Browse Programs":
                    uc = new ucBrowsePrograms();
                    break;
                case "Book Appointment":
                    uc = new ucBookAppointment();
                    break;
                case "Reports":
                    uc = new ucMayorReport();
                    break;
                case "Captain's Dashboard":
                    uc = new ucCaptainDash();
                    break;
                case "LGU's Dashboard":
                    uc = new ucCaptainDash();
                    break;
                case "Logout":
                    btnLogout_Click(this, new EventArgs());
                    return;
            }

            if (uc != null)
            {
                uc.Dock = DockStyle.Fill;
                panelMain.Controls.Add(uc);
            }
        }
        private void frmDashboard_Resize(object sender, EventArgs e)
        {
            panelMain.Invalidate();
            panelMain.Refresh();
        }
        private void LoadPage(UserControl page)
        {
            panelMain.SuspendLayout();
            panelMain.Controls.Clear();
            page.Dock = DockStyle.Fill;
            panelMain.Controls.Add(page);
            panelMain.ResumeLayout();
        }
        private void RoundControl(Control control, int radius)
        {
            Rectangle bounds = new Rectangle(0, 0, control.Width, control.Height);
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            path.StartFigure();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            control.Region = new Region(path);
        }

        private void frmDashboard_Shown(object sender, EventArgs e)
        {
            if (UserSession.Role == "Admin")
            {
                LoadPage(new ucDash());
            }
            else if (UserSession.Role == "Barangay Captain")
            {
                LoadPage(new ucCaptainDash());
            }
            else if (UserSession.Role == "LGU Staff")
            {
                LoadPage(new ucCaptainDash());
            }
            else
            {
                LoadPage(new ucBrowsePrograms());
            }

            GenerateSidebar(UserSession.Role);
            AdjustUIBasedOnRole();
        }

        private void ApplyHoverEffect(Button button)
        {
            Color defaultColor = Color.FromArgb(139, 0, 0);
            Color hoverColor = Color.FromArgb(165, 15, 15);
            Color activeColor = Color.FromArgb(180, 20, 20);

            button.MouseEnter += (s, e) =>
            {
                if (button.BackColor != activeColor)
                    button.BackColor = hoverColor;
            };

            button.MouseLeave += (s, e) =>
            {
                if (button.BackColor != activeColor)
                    button.BackColor = defaultColor;
            };
        }
        private void AdjustUIBasedOnRole()
        {
            btnLogout.Visible = true;

            if (UserSession.Role == "Admin")
            {
                lblWelcome.Text = $"Welcome, Mayor \n{UserSession.FullName}!";
            }
            else if (UserSession.Role == "Barangay Captain")
            {
                lblWelcome.Text = $"Welcome, Brgy. Capt.\n{UserSession.FullName} ({UserSession.Barangay})";
            }
            else if (UserSession.Role == "LGU Staff")
            {
                lblWelcome.Text = $"Welcome, {UserSession.FullName}\nLGU Staff ({UserSession.Barangay})";
            }
            else if (UserSession.Role == "Resident")
            {
                lblWelcome.Text = $"Welcome, {UserSession.FullName}! ({UserSession.Barangay})";
            }

            lblWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnChild_Click(object sender, EventArgs e)
        {
            if (UserSession.Role == "Admin" || UserSession.Role == "LGU Staff")
            {
                LoadPage(new ucChildRecords());
            }
            else
            {
                MessageBox.Show("You do not have permission to view or edit child records.");
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?",
                                            "Confirm Logout",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                UserSession.ClearSession();
                this.Hide();

                frmLogin loginForm = new frmLogin();
                loginForm.Show();
            }
        }
       

        private void panelSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}