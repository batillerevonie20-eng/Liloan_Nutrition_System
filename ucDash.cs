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
using System.Windows.Forms.DataVisualization.Charting;
using Liloan_Nutrition_System.Helpers;

namespace Liloan_Nutrition_System
{
    public partial class ucDash : UserControl
    {
        public ucDash()
        {
            InitializeComponent();
            this.Load += UcDash_Load;

        }
        private void UcDash_Load(object sender, EventArgs e)
        {
            LoadProgramAnalyticsChart();
            LoadMayorDashboardData();

            RoundPanel(panelTotalChildren, 18);
            RoundPanel(panelUnderweight, 18);
            RoundPanel(panelNormal, 18);
            RoundPanel(panelOverweight, 18);

            SetRoundedTextBox(panelSearch);
            LoadDemographicsChart();
            int selectedYear = dtpParticipantsYear?.Value.Year ?? DateTime.Now.Year;
            LoadParticipantsChart(selectedYear);
            LoadMayorDashboardData();

            using (OleDbConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

            }
        }

        private void LoadMayorDashboardData(string filter = "")
        {
            using (OleDbConnection conn = DBHelper.GetConnection())
            {
                try
                {
                    conn.Open();

                    lblTotalChildren.Text = GetResidentCount(conn, "Child", filter);
                    lblTotalSeniors.Text = GetResidentCount(conn, "Senior Citizen", filter);
                    lblTotalPregnant.Text = GetResidentCount(conn, "Pregnant", filter);
                    lblTotalPopulation.Text = GetResidentCount(conn, "All", filter);

                    string reqSql = "SELECT Barangay, ItemService, Quantity, Purpose FROM Requests WHERE Status = 'Pending'";
                    if (!string.IsNullOrEmpty(filter))
                    {
                        reqSql += " AND Barangay LIKE @brgy";
                    }

                    using (OleDbCommand cmdReq = new OleDbCommand(reqSql, conn))
                    {
                        if (!string.IsNullOrEmpty(filter))
                            cmdReq.Parameters.AddWithValue("@brgy", "%" + filter + "%");

                        OleDbDataAdapter daReq = new OleDbDataAdapter(cmdReq);
                        DataTable dtReq = new DataTable();
                        daReq.Fill(dtReq);
                        dgvPendingApprovals.DataSource = dtReq;
                    }

                    string invSql = "SELECT Barangay, ItemName, Quantity, Unit FROM Inventory WHERE Quantity <= MinThreshold";
                    if (!string.IsNullOrEmpty(filter))
                    {
                        invSql += " AND Barangay LIKE @brgy";
                    }

                    using (OleDbCommand cmdInv = new OleDbCommand(invSql, conn))
                    {
                        if (!string.IsNullOrEmpty(filter))
                            cmdInv.Parameters.AddWithValue("@brgy", "%" + filter + "%");

                        OleDbDataAdapter daInv = new OleDbDataAdapter(cmdInv);
                        DataTable dtInv = new DataTable();
                        daInv.Fill(dtInv);
                        dgvCriticalInventory.DataSource = dtInv;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dashboard Load Error: " + ex.Message);
                }
            }
        }
        private void LoadProgramAnalyticsChart()
        {
            try
            {
                using (OleDbConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    string sql = "SELECT * FROM Programs";
                    DataTable dt = new DataTable();
                    new OleDbDataAdapter(sql, conn).Fill(dt);

                    bool hasBarangay = dt.Columns.Cast<DataColumn>()
                                         .Any(c => string.Equals(c.ColumnName, "Barangay", StringComparison.OrdinalIgnoreCase));

                   
                    chartProgramAnalytics.Series.Clear();
                    chartProgramAnalytics.ChartAreas.Clear();
                    chartProgramAnalytics.Legends.Clear();

                    var mainArea = chartProgramAnalytics.ChartAreas.Add("MainArea");
                    mainArea.AxisX.MajorGrid.Enabled = false;
                    mainArea.AxisY.MajorGrid.LineColor = Color.LightGray;
                    mainArea.AxisX.LabelStyle.Angle = -30;
                    mainArea.AxisY.LabelStyle.Format = "0";
                    mainArea.AxisX.Interval = 1;

                    var series = new Series
                    {
                        Name = hasBarangay ? "Programs by Barangay" : "Program Count",
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true
                    };
                    series["PointWidth"] = "0.7";

                    chartProgramAnalytics.Palette = ChartColorPalette.None;
                    chartProgramAnalytics.PaletteCustomColors = new Color[] {
                Color.FromArgb(52, 152, 219),
                Color.FromArgb(46, 204, 113),
                Color.FromArgb(230, 126, 34),
                Color.FromArgb(155, 89, 182),
                Color.FromArgb(231, 76, 60),
                Color.FromArgb(241, 196, 15)
            };

                    chartProgramAnalytics.Series.Add(series);

                    if (hasBarangay)
                    {
                        var barangayCounts = dt.AsEnumerable()
                            .Select(r => (r.Field<string>("Barangay") ?? string.Empty).Trim())
                            .Where(s => s.Length > 0)
                            .GroupBy(s => s)
                            .Select(g => new { Barangay = g.Key, Count = g.Count() })
                            .OrderBy(x => x.Barangay)
                            .ToList();

                        if (barangayCounts.Count == 0) return;

                        for (int i = 0; i < barangayCounts.Count; i++)
                        {
                            var b = barangayCounts[i];
                            int pointIndex = series.Points.AddXY(b.Barangay, b.Count);
                            series.Points[pointIndex].Color = chartProgramAnalytics.PaletteCustomColors[i % chartProgramAnalytics.PaletteCustomColors.Length];
                        }

                        mainArea.AxisX.Title = "Barangay";
                        mainArea.AxisY.Title = "Number of Programs";
                    }
                    else
                    {
                        string dateCol = dt.Columns.Cast<DataColumn>()
                            .Select(c => c.ColumnName)
                            .FirstOrDefault(c => string.Equals(c, "TargetDate", StringComparison.OrdinalIgnoreCase))
                            ?? dt.Columns.Cast<DataColumn>()
                            .Select(c => c.ColumnName)
                            .FirstOrDefault(c => string.Equals(c, "EndDate", StringComparison.OrdinalIgnoreCase));

                        if (dateCol == null) return;

                        var yearCounts = dt.AsEnumerable()
                            .Select(r => r[dateCol])
                            .Where(o => o != DBNull.Value)
                            .Select(o =>
                            {
                                DateTime d;
                                return DateTime.TryParse(o.ToString(), out d) ? (HasDate: true, Year: d.Year) : (HasDate: false, Year: 0);
                            })
                            .Where(x => x.HasDate)
                            .GroupBy(x => x.Year)
                            .Select(g => new { Year = g.Key, TotalCount = g.Count() })
                            .OrderBy(x => x.Year)
                            .ToList();

                        if (yearCounts.Count == 0) return;

                        for (int i = 0; i < yearCounts.Count; i++)
                        {
                            var yg = yearCounts[i];
                            int pointIndex = series.Points.AddXY(yg.Year, yg.TotalCount);
                            series.Points[pointIndex].Color = chartProgramAnalytics.PaletteCustomColors[i % chartProgramAnalytics.PaletteCustomColors.Length];
                        }

                        mainArea.AxisX.Title = "Year";
                        mainArea.AxisY.Title = "Number of Programs";
                    }

                    chartProgramAnalytics.Invalidate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Analytics Chart Error: " + ex.Message);
            }
        }
        private void StyleChart()
        {
            var area = chartProgramAnalytics.ChartAreas[0];

            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;

            area.AxisX.Title = "Year";
            area.AxisY.Title = "Number of Programs";

            chartProgramAnalytics.Series[0]["PointWidth"] = "0.6";
        }
        private string GetResidentCount(OleDbConnection conn, string type, string brgy)
        {
            string sql;
            if (type == "All")
            {
                sql = "SELECT COUNT(*) FROM Residents";
                if (!string.IsNullOrEmpty(brgy))
                    sql += " WHERE Barangay LIKE @brgy";
            }
            else
            {
                sql = "SELECT COUNT(*) FROM Residents WHERE [Classification] = @type";
                if (!string.IsNullOrEmpty(brgy))
                    sql += " AND Barangay LIKE @brgy";
            }

            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                if (type != "All")
                    cmd.Parameters.AddWithValue("@type", type);
                if (!string.IsNullOrEmpty(brgy))
                    cmd.Parameters.AddWithValue("@brgy", "%" + brgy + "%");

                return cmd.ExecuteScalar()?.ToString() ?? "0";
            }
        }


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string filter = txtSearch.Text.Trim();
            LoadMayorDashboardData(filter);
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

        private void LoadDemographicsChart()
        {
            using (OleDbConnection conn = DBHelper.GetConnection())
            {
                string sql = "SELECT * FROM qryResidentDemographics";
                OleDbDataAdapter da = new OleDbDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                var barangays = dt.AsEnumerable()
                          .Select(r => (r.Field<string>("Barangay") ?? string.Empty).Trim())
                          .Where(s => s.Length > 0)
                          .Distinct()
                          .OrderBy(s => s)
                          .ToList();

                var classifications = dt.AsEnumerable()
                                .Select(r => r.Field<string>("Classification"))
                                .Where(s => !string.IsNullOrWhiteSpace(s))                                 
                                .Select(s => s.Trim())
                                .Where(s => !string.Equals(s, "[Unspecified]", StringComparison.OrdinalIgnoreCase)) 
                                .Distinct()
                                .ToList();

                chartDemographics.Series.Clear();
                chartDemographics.ChartAreas.Clear();
                chartDemographics.Legends.Clear();

                if (barangays.Count == 0 || classifications.Count == 0)
                    return;

                var area = chartDemographics.ChartAreas.Add("MainArea");

                area.AxisX.Interval = 1;
                area.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
                area.AxisX.MajorGrid.Enabled = false;
                area.AxisX.LabelStyle.Angle = -30;
                area.AxisX.IsLabelAutoFit = false;
                area.AxisX.LabelStyle.IsEndLabelVisible = true;
                area.AxisX.IsMarginVisible = true;
                area.AxisX.MajorTickMark.Enabled = true;
                area.AxisX.MajorTickMark.Interval = 1;

                area.AxisY.MajorGrid.LineColor = Color.LightGray;
                area.AxisY.LabelStyle.Format = "0";
                area.AxisY.Title = "Count";
                area.AxisX.Title = "Barangay";

                area.InnerPlotPosition = new ElementPosition(8, 5, 84, 88);
                area.Position = new ElementPosition(5, 5, 90, 90);

                var legend = chartDemographics.Legends.Add("Legend");
                legend.Docking = Docking.Right;
                legend.Alignment = StringAlignment.Near;

                var palette = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Child"] = Color.FromArgb(52, 152, 219),
                    ["Regular"] = Color.FromArgb(243, 156, 18),
                    ["Senior Citizen"] = Color.FromArgb(231, 76, 60),
                    ["Pregnant"] = Color.FromArgb(149, 165, 166)
                };

                foreach (var cls in classifications)
                {
                    var seriesName = string.IsNullOrWhiteSpace(cls) ? cls : cls;
                    var series = chartDemographics.Series.Add(seriesName);

                    series.ChartType = SeriesChartType.Column;
                    series.IsValueShownAsLabel = false;
                    series["PointWidth"] = "0.6";
                    series["DrawingStyle"] = "Default";
                    series.Legend = "Legend";
                    series.Color = palette.ContainsKey(seriesName) ? palette[seriesName] : Color.Gray;

                    series.IsXValueIndexed = true;

                    foreach (var brgy in barangays)
                    {
                        var matching = dt.AsEnumerable()
                                         .Where(r => string.Equals((r.Field<string>("Barangay") ?? string.Empty).Trim(), brgy, StringComparison.OrdinalIgnoreCase)
                                                  && string.Equals((r.Field<string>("Classification") ?? string.Empty).Trim(), seriesName, StringComparison.OrdinalIgnoreCase));

                        double value = 0;
                        if (matching.Any())
                        {
                            value = matching.Sum(r =>
                            {
                                var v = r["CountOfResidentID"];
                                return v == null || v == DBNull.Value ? 0.0 : Convert.ToDouble(v);
                            });
                        }

                        int ptIndex = series.Points.AddXY(brgy, value);
                        var dp = series.Points[ptIndex];

                        if (value > 0)
                        {
                            if (value >= 2)
                            {
                                dp.Label = ((long)Math.Round(value)).ToString();
                                dp.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
                                var c = series.Color;
                                double luminance = (0.299 * c.R) + (0.587 * c.G) + (0.114 * c.B);
                                dp.LabelForeColor = luminance > 150 ? Color.Black : Color.White;
                            }
                        }
                    }
                }

                int seriesCount = classifications.Count;
                if (seriesCount > 4)
                {
                    foreach (Series s in chartDemographics.Series)
                        s["PointWidth"] = (seriesCount > 8) ? "0.38" : "0.5";
                }

                chartDemographics.Invalidate();
            }
        }

        private void LoadParticipantsChart(int year = 0)
        {
            using (OleDbConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT * FROM qry_ChartData";
                OleDbDataAdapter da = new OleDbDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (year == 0) year = DateTime.Now.Year;

                var rows = dt.AsEnumerable()
                             .Where(r =>
                             {
                                 var dateObj = r["ApplicationDate"];
                                 if (dateObj == null || dateObj == DBNull.Value) return false;
                                 if (!DateTime.TryParse(dateObj.ToString(), out var d)) return false;
                                 return d.Year == year;
                             })
                             .ToList();

                var barangays = rows
                    .Select(r => (r.Field<string>("Barangay") ?? string.Empty).Trim())
                    .Where(s => s.Length > 0)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(s => s)
                    .ToList();

                var programs = rows
                    .Select(r => (r.Field<string>("ProgramName") ?? string.Empty).Trim())
                    .Where(s => s.Length > 0)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                chartParticipants.Series.Clear();
                chartParticipants.ChartAreas.Clear();
                chartParticipants.Legends.Clear();

                if (barangays.Count == 0 || programs.Count == 0)
                    return;

                var area = chartParticipants.ChartAreas.Add("MainArea");
                area.AxisX.Interval = 1;
                area.AxisX.LabelStyle.Angle = -30;
                area.AxisX.IsLabelAutoFit = false;
                area.AxisY.MajorGrid.LineColor = Color.LightGray;
                area.AxisY.Title = "Participants";
                area.AxisX.Title = "Barangay";

                var legend = chartParticipants.Legends.Add("Legend");
                legend.Docking = Docking.Right;
                legend.Alignment = StringAlignment.Near;

                var palette = new Color[] {
            Color.FromArgb(52, 152, 219),
            Color.FromArgb(46, 204, 113),
            Color.FromArgb(230, 126, 34),
            Color.FromArgb(155, 89, 182),
            Color.FromArgb(231, 76, 60),
            Color.FromArgb(241, 196, 15),
            Color.FromArgb(52,73,94),
            Color.FromArgb(241, 148, 138),
            Color.FromArgb(127,140,141)
        };
                chartParticipants.Palette = ChartColorPalette.None;
                chartParticipants.PaletteCustomColors = palette;

                for (int pi = 0; pi < programs.Count; pi++)
                {
                    var programName = programs[pi];
                    var series = chartParticipants.Series.Add(programName);
                    series.ChartType = SeriesChartType.Column;
                    series.IsXValueIndexed = true; 
                    series["PointWidth"] = "0.6";
                    series.Legend = "Legend";
                    series.Color = palette[pi % palette.Length];

                    foreach (var brgy in barangays)
                    {
                        var count = rows.Count(r =>
                            string.Equals((r.Field<string>("ProgramName") ?? string.Empty).Trim(), programName, StringComparison.OrdinalIgnoreCase)
                            && string.Equals((r.Field<string>("Barangay") ?? string.Empty).Trim(), brgy, StringComparison.OrdinalIgnoreCase));

                        int idx = series.Points.AddXY(brgy, count);
                        var dp = series.Points[idx];

                        if (count > 0)
                        {
                            if (count >= 1)
                            {
                                dp.Label = count.ToString();
                                dp.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
                                var c = series.Color;
                                double luminance = (0.299 * c.R) + (0.587 * c.G) + (0.114 * c.B);
                                dp.LabelForeColor = luminance > 150 ? Color.Black : Color.White;
                            }
                        }
                    }
                }

                int seriesCount = programs.Count;
                if (seriesCount > 5)
                {
                    foreach (Series s in chartParticipants.Series)
                        s["PointWidth"] = (seriesCount > 10) ? "0.35" : "0.5";
                }

                chartParticipants.Invalidate();
            }
        }

        private void dtpParticipantsYear_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (dtpParticipantsYear != null)
                {
                    LoadParticipantsChart(dtpParticipantsYear.Value.Year);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Participants chart load error: " + ex.Message);
            }
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadMayorDashboardData(txtSearch.Text.Trim());
        }

        private void lblNormal_Click(object sender, EventArgs e)
        {

        }

        private void panelStats_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvCriticalInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
