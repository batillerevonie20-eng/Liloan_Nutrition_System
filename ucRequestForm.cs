using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Liloan_Nutrition_System.Helpers;

namespace Liloan_Nutrition_System
{
    public partial class ucRequestForm : UserControl
    {
        private string selectedRequestID = "";

        public ucRequestForm()
        {
            InitializeComponent();
            this.Load += ucRequestForm_Load;
        }

        private void ucRequestForm_Load(object? sender, EventArgs e)
        {
            RoundPanel(btnAdd, 18);
            RoundPanel(btnUpdate, 18);
            RoundPanel(btnDelete, 18);
            RoundPanel(btnClear, 18);
            SetRoundedTextBox(panel2);
            SetRoundedTextBox(panel4);
            SetRoundedTextBox(panel5);
            SetupComboBoxes();
            LoadRequests();

            dgvRequests.CellClick += dgvRequests_CellClick;
            dgvRequests.RowHeaderMouseClick += dgvRequests_RowHeaderMouseClick;
            dgvRequests.DataBindingComplete += dgvRequests_DataBindingComplete;

            ClearFields();
        }

        private void SetupComboBoxes()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new string[]
            {
                "Food Supplies",
                "Medical/Supplies",
                "Equipment",
                "Hygiene Kits",
                "Other"
            });

            cmbCategory.SelectedIndex = -1;
        }

        private void LoadRequests()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                using (OleDbCommand cmd = conn.CreateCommand())
                {
                    string selectCols = "[RequestID], [Barangay], [ItemService], [Quantity], [Category], [Purpose], [Status], [RequestedBy], [RequestDate], [AdminRemarks]";

                    if (!string.IsNullOrWhiteSpace(UserSession.Barangay))
                    {
                        cmd.CommandText = $"SELECT {selectCols} FROM [Requests] WHERE [Barangay] = ? ORDER BY [RequestDate] DESC";
                        cmd.Parameters.AddWithValue("?", UserSession.Barangay);
                    }
                    else
                    {
                        cmd.CommandText = $"SELECT {selectCols} FROM [Requests] ORDER BY [RequestDate] DESC";
                    }

                    OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvRequests.DataSource = dt;

                    if (dgvRequests.Columns.Contains("RequestID"))
                        dgvRequests.Columns["RequestID"].Visible = false;

                    StyleGrid();
                    dgvRequests.ClearSelection();
                    try { dgvRequests.CurrentCell = null; } catch { }
                }
            }
            catch (OleDbException ex)
            {
                MessageBox.Show("Error loading requests: " + ex.Message + "\n\nCheck SQL and column names.", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error loading requests: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExecuteRequestQuery(string sql, string action)
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.Clear();

                    if (action == "Added")
                    {
                        var barangayValue = !string.IsNullOrWhiteSpace(UserSession.Barangay) ? UserSession.Barangay : "";
                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarChar) { Value = barangayValue });
                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarChar) { Value = txtResourceName.Text.Trim() });

                        int qtyAdd = int.TryParse(txtQuantity.Text.Trim(), out int qAdd) ? qAdd : 0;
                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Integer) { Value = qtyAdd });

                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarChar) { Value = cmbCategory.Text });
                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.LongVarChar) { Value = txtPurpose.Text.Trim() });
                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarChar) { Value = "Pending" });

                        var reqBy = !string.IsNullOrWhiteSpace(UserSession.FullName) ? UserSession.FullName : "System";
                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarChar) { Value = reqBy });

                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Date) { Value = DateTime.Now });
                    }
                    else if (action == "Updated")
                    {
                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarChar) { Value = txtResourceName.Text.Trim() });

                        int qtyUpd = int.TryParse(txtQuantity.Text.Trim(), out int qUpd) ? qUpd : 0;
                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Integer) { Value = qtyUpd });

                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarChar) { Value = cmbCategory.Text });
                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.LongVarChar) { Value = txtPurpose.Text.Trim() });

                        if (!int.TryParse(selectedRequestID, out int idUpd))
                            throw new InvalidOperationException("Invalid RequestID selected for update.");

                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Integer) { Value = idUpd });
                    }
                    else if (action == "Deleted")
                    {
                        if (!int.TryParse(selectedRequestID, out int idDel))
                            throw new InvalidOperationException("Invalid RequestID selected for delete.");

                        cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Integer) { Value = idDel });
                    }

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    LoadRequests();
                    ClearFields();

                    MessageBox.Show($"Request {action.ToLower()} successfully.", "Request", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (OleDbException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message + "\n\nCheck field types in Access and the parameter values/types you are supplying.",
                "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvRequests_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            FillFieldsFromRow(dgvRequests.Rows[e.RowIndex]);
        }

        private void dgvRequests_RowHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            FillFieldsFromRow(dgvRequests.Rows[e.RowIndex]);
        }

        private void FillFieldsFromRow(DataGridViewRow row)
        {
            selectedRequestID = row.Cells["RequestID"].Value?.ToString() ?? "";
            txtResourceName.Text = row.Cells["ItemService"].Value?.ToString() ?? "";
            txtQuantity.Text = row.Cells["Quantity"].Value?.ToString() ?? "";
            cmbCategory.Text = row.Cells["Category"].Value?.ToString() ?? "";
            txtPurpose.Text = row.Cells["Purpose"].Value?.ToString() ?? "";

            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;

            txtQuantity.Focus();
        }

        private void ClearFields()
        {
            txtResourceName.Clear();
            txtQuantity.Clear();
            cmbCategory.SelectedIndex = -1;
            txtPurpose.Clear();

            selectedRequestID = "";

            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            txtResourceName.Focus();
        }

        private void dgvRequests_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dgvRequests.Rows)
                {
                    if (row.IsNewRow) continue;
                    string status = row.Cells["Status"]?.Value?.ToString() ?? "";
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                    if (status.Equals("Denied", StringComparison.OrdinalIgnoreCase))
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(220, 53, 69);
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                    else if (status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(40, 167, 69);
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                }

                dgvRequests.ClearSelection();
                try { dgvRequests.CurrentCell = null; } catch { }

                selectedRequestID = "";
                btnAdd.Enabled = true;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
            catch { }
        }

        private bool IsInputValid()
        {
            if (string.IsNullOrWhiteSpace(txtResourceName.Text))
            {
                MessageBox.Show("Please enter a resource name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out int q) || q <= 0)
            {
                MessageBox.Show("Please enter a valid quantity (positive number).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void StyleGrid()
        {
            if (dgvRequests.Columns.Contains("RequestID"))
                dgvRequests.Columns["RequestID"].Visible = false;

            if (dgvRequests.Columns.Contains("RequestDate"))
            {
                dgvRequests.Columns["RequestDate"].DefaultCellStyle.Format = "MMM dd, yyyy";
                dgvRequests.Columns["RequestDate"].HeaderText = "Date Requested";
            }

            dgvRequests.RowHeadersVisible = true;
            dgvRequests.RowHeadersWidth = 30;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.ReadOnly = true;
            dgvRequests.MultiSelect = false;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!IsInputValid()) return;

            string sql = "INSERT INTO Requests ([Barangay], [ItemService], [Quantity], [Category], [Purpose], [Status], [RequestedBy], [RequestDate]) " +
            "VALUES (?, ?, ?, ?, ?, ?, ?, ?)";

            ExecuteRequestQuery(sql, "Added");
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedRequestID))
            {
                MessageBox.Show("Please select a request to update.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!IsInputValid()) return;

            string sql = "UPDATE Requests SET [ItemService] = ?, [Quantity] = ?, [Category] = ?, [Purpose] = ? WHERE [RequestID] = ?";

            ExecuteRequestQuery(sql, "Updated");
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedRequestID))
            {
                MessageBox.Show("Please select a request to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this request?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                string sql = "DELETE FROM Requests WHERE [RequestID] = ?";

                ExecuteRequestQuery(sql, "Deleted");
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

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void panel1_Paint(object? sender, PaintEventArgs e)
        {
            
        }

        private void dgvRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}