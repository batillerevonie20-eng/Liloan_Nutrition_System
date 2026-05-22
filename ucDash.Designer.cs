using Liloan_Nutrition_System;


// (Replace your existing ucDash.Designer.cs with this updated version)
namespace Liloan_Nutrition_System
{
    partial class ucDash
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            panelMain = new Panel();
            labelAnalytics = new Label();
            panel4 = new Panel();
            flowChartsPanel = new FlowLayoutPanel();
            lblProgramAnalyticsTitle = new Label();
            chartProgramAnalytics = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblDemographicsTitle = new Label();
            chartDemographics = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblParticipantsTitle = new Label();
            panelParticipantsHeader = new Panel();
            lblParticipantsYear = new Label();
            dtpParticipantsYear = new DateTimePicker();
            chartParticipants = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel2 = new Panel();
            panel3 = new Panel();
            panelFeedingPrograms = new Panel();
            panel5 = new Panel();
            dgvCriticalInventory = new DataGridView();
            label11 = new Label();
            panelRecentHealth = new Panel();
            dgvPendingApprovals = new DataGridView();
            label10 = new Label();
            panel1 = new Panel();
            panelStats = new Panel();
            btnSearch = new Button();
            panelOverweight = new Panel();
            lblTotalPopulation = new Label();
            label9 = new Label();
            panelNormal = new Panel();
            lblTotalPregnant = new Label();
            label7 = new Label();
            panelUnderweight = new Panel();
            lblTotalSeniors = new Label();
            labe = new Label();
            panelTotalChildren = new Panel();
            lblTotalChildren = new Label();
            label2 = new Label();
            panelSearch = new Panel();
            label12 = new Label();
            txtSearch = new TextBox();
            panelHeader = new Panel();
            label1 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            panelMain.SuspendLayout();
            panel4.SuspendLayout();
            flowChartsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartProgramAnalytics).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartDemographics).BeginInit();
            panelParticipantsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartParticipants).BeginInit();
            panel2.SuspendLayout();
            panelFeedingPrograms.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCriticalInventory).BeginInit();
            panelRecentHealth.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPendingApprovals).BeginInit();
            panelStats.SuspendLayout();
            panelOverweight.SuspendLayout();
            panelNormal.SuspendLayout();
            panelUnderweight.SuspendLayout();
            panelTotalChildren.SuspendLayout();
            panelSearch.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.WhiteSmoke;
            panelMain.Controls.Add(labelAnalytics);
            panelMain.Controls.Add(panel4);
            panelMain.Controls.Add(panel2);
            panelMain.Controls.Add(panel1);
            panelMain.Controls.Add(panelStats);
            panelMain.Controls.Add(panelHeader);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1499, 1015);
            panelMain.TabIndex = 0;
            // 
            // labelAnalytics
            // 
            labelAnalytics.Dock = DockStyle.Top;
            labelAnalytics.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            labelAnalytics.ForeColor = Color.FromArgb(25, 25, 25);
            labelAnalytics.Location = new Point(0, 509);
            labelAnalytics.Margin = new Padding(10);
            labelAnalytics.Name = "labelAnalytics";
            labelAnalytics.Size = new Size(1499, 48);
            labelAnalytics.TabIndex = 99;
            labelAnalytics.Text = " Analytics";
            labelAnalytics.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel4
            // 
            panel4.Controls.Add(flowChartsPanel);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(0, 509);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(10);
            panel4.Size = new Size(1499, 506);
            panel4.TabIndex = 7;
            // 
            // flowChartsPanel
            // 
            flowChartsPanel.AutoScroll = true;
            flowChartsPanel.Controls.Add(lblProgramAnalyticsTitle);
            flowChartsPanel.Controls.Add(chartProgramAnalytics);
            flowChartsPanel.Controls.Add(lblDemographicsTitle);
            flowChartsPanel.Controls.Add(chartDemographics);
            flowChartsPanel.Controls.Add(lblParticipantsTitle);
            flowChartsPanel.Controls.Add(panelParticipantsHeader);
            flowChartsPanel.Controls.Add(chartParticipants);
            flowChartsPanel.Dock = DockStyle.Fill;
            flowChartsPanel.FlowDirection = FlowDirection.TopDown;
            flowChartsPanel.Location = new Point(10, 10);
            flowChartsPanel.Name = "flowChartsPanel";
            flowChartsPanel.Padding = new Padding(0, 48, 0, 0);
            flowChartsPanel.Size = new Size(1479, 486);
            flowChartsPanel.TabIndex = 14;
            flowChartsPanel.WrapContents = false;
            // 
            // lblProgramAnalyticsTitle
            // 
            lblProgramAnalyticsTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblProgramAnalyticsTitle.ForeColor = Color.FromArgb(25, 25, 25);
            lblProgramAnalyticsTitle.Location = new Point(10, 58);
            lblProgramAnalyticsTitle.Margin = new Padding(10, 10, 10, 6);
            lblProgramAnalyticsTitle.Name = "lblProgramAnalyticsTitle";
            lblProgramAnalyticsTitle.Size = new Size(1380, 28);
            lblProgramAnalyticsTitle.TabIndex = 100;
            lblProgramAnalyticsTitle.Text = "Program Analytics";
            lblProgramAnalyticsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chartProgramAnalytics
            // 
            chartArea1.Name = "ChartArea1";
            chartProgramAnalytics.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartProgramAnalytics.Legends.Add(legend1);
            chartProgramAnalytics.Location = new Point(10, 102);
            chartProgramAnalytics.Margin = new Padding(10);
            chartProgramAnalytics.Name = "chartProgramAnalytics";
            chartProgramAnalytics.Size = new Size(1640, 640);
            chartProgramAnalytics.TabIndex = 13;
            chartProgramAnalytics.Text = "chartProgramAnalytics";
            // 
            // lblDemographicsTitle
            // 
            lblDemographicsTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblDemographicsTitle.ForeColor = Color.FromArgb(25, 25, 25);
            lblDemographicsTitle.Location = new Point(10, 762);
            lblDemographicsTitle.Margin = new Padding(10, 10, 10, 6);
            lblDemographicsTitle.Name = "lblDemographicsTitle";
            lblDemographicsTitle.Size = new Size(1380, 28);
            lblDemographicsTitle.TabIndex = 101;
            lblDemographicsTitle.Text = "Demographics";
            lblDemographicsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chartDemographics
            // 
            chartArea2.Name = "ChartArea1";
            chartDemographics.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartDemographics.Legends.Add(legend2);
            chartDemographics.Location = new Point(10, 806);
            chartDemographics.Margin = new Padding(10);
            chartDemographics.Name = "chartDemographics";
            chartDemographics.Size = new Size(1640, 740);
            chartDemographics.TabIndex = 15;
            chartDemographics.Text = "chartDemographics";
            chartDemographics.Click += chart1_Click;
            // 
            // lblParticipantsTitle
            // 
            lblParticipantsTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblParticipantsTitle.ForeColor = Color.FromArgb(25, 25, 25);
            lblParticipantsTitle.Location = new Point(10, 1566);
            lblParticipantsTitle.Margin = new Padding(10, 10, 10, 6);
            lblParticipantsTitle.Name = "lblParticipantsTitle";
            lblParticipantsTitle.Size = new Size(1380, 28);
            lblParticipantsTitle.TabIndex = 102;
            lblParticipantsTitle.Text = "Program Participants (by Barangay)";
            lblParticipantsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelParticipantsHeader
            // 
            panelParticipantsHeader.BackColor = Color.Transparent;
            panelParticipantsHeader.Controls.Add(lblParticipantsYear);
            panelParticipantsHeader.Controls.Add(dtpParticipantsYear);
            panelParticipantsHeader.Location = new Point(0, 1600);
            panelParticipantsHeader.Margin = new Padding(0, 0, 0, 6);
            panelParticipantsHeader.Name = "panelParticipantsHeader";
            panelParticipantsHeader.Size = new Size(1380, 36);
            panelParticipantsHeader.TabIndex = 0;
            // 
            // lblParticipantsYear
            // 
            lblParticipantsYear.AutoSize = true;
            lblParticipantsYear.Font = new Font("Segoe UI", 9F);
            lblParticipantsYear.Location = new Point(6, 9);
            lblParticipantsYear.Name = "lblParticipantsYear";
            lblParticipantsYear.Size = new Size(40, 20);
            lblParticipantsYear.TabIndex = 0;
            lblParticipantsYear.Text = "Year:";
            // 
            // dtpParticipantsYear
            // 
            dtpParticipantsYear.CustomFormat = "yyyy";
            dtpParticipantsYear.Format = DateTimePickerFormat.Custom;
            dtpParticipantsYear.Location = new Point(50, 4);
            dtpParticipantsYear.Margin = new Padding(6, 3, 3, 3);
            dtpParticipantsYear.Name = "dtpParticipantsYear";
            dtpParticipantsYear.ShowUpDown = true;
            dtpParticipantsYear.Size = new Size(100, 27);
            dtpParticipantsYear.TabIndex = 1;
            dtpParticipantsYear.Value = new DateTime(2026, 5, 15, 23, 54, 43, 122);
            dtpParticipantsYear.ValueChanged += dtpParticipantsYear_ValueChanged;
            // 
            // chartParticipants
            // 
            chartArea3.Name = "ChartArea1";
            chartParticipants.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            chartParticipants.Legends.Add(legend3);
            chartParticipants.Location = new Point(10, 1652);
            chartParticipants.Margin = new Padding(10);
            chartParticipants.Name = "chartParticipants";
            chartParticipants.Size = new Size(1840, 630);
            chartParticipants.TabIndex = 16;
            chartParticipants.Text = "chartParticipants";
            // 
            // panel2
            // 
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(panelFeedingPrograms);
            panel2.Controls.Add(panelRecentHealth);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 259);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(1499, 250);
            panel2.TabIndex = 6;
            // 
            // panel3
            // 
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(740, 10);
            panel3.Name = "panel3";
            panel3.Size = new Size(10, 230);
            panel3.TabIndex = 6;
            // 
            // panelFeedingPrograms
            // 
            panelFeedingPrograms.BackColor = Color.White;
            panelFeedingPrograms.Controls.Add(panel5);
            panelFeedingPrograms.Controls.Add(label11);
            panelFeedingPrograms.Dock = DockStyle.Fill;
            panelFeedingPrograms.Location = new Point(740, 10);
            panelFeedingPrograms.Name = "panelFeedingPrograms";
            panelFeedingPrograms.Size = new Size(749, 230);
            panelFeedingPrograms.TabIndex = 5;
            // 
            // panel5
            // 
            panel5.Controls.Add(dgvCriticalInventory);
            panel5.Dock = DockStyle.Bottom;
            panel5.Location = new Point(0, 42);
            panel5.Name = "panel5";
            panel5.Size = new Size(749, 188);
            panel5.TabIndex = 5;
            // 
            // dgvCriticalInventory
            // 
            dgvCriticalInventory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCriticalInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCriticalInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCriticalInventory.Location = new Point(9, 0);
            dgvCriticalInventory.Name = "dgvCriticalInventory";
            dgvCriticalInventory.RowHeadersWidth = 51;
            dgvCriticalInventory.Size = new Size(740, 188);
            dgvCriticalInventory.TabIndex = 4;
            dgvCriticalInventory.CellContentClick += dgvCriticalInventory_CellContentClick;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(25, 25, 25);
            label11.Location = new Point(20, 9);
            label11.Name = "label11";
            label11.RightToLeft = RightToLeft.No;
            label11.Size = new Size(96, 31);
            label11.TabIndex = 3;
            label11.Text = "Criticals";
            // 
            // panelRecentHealth
            // 
            panelRecentHealth.BackColor = Color.White;
            panelRecentHealth.Controls.Add(dgvPendingApprovals);
            panelRecentHealth.Controls.Add(label10);
            panelRecentHealth.Dock = DockStyle.Left;
            panelRecentHealth.Location = new Point(10, 10);
            panelRecentHealth.Name = "panelRecentHealth";
            panelRecentHealth.Size = new Size(730, 230);
            panelRecentHealth.TabIndex = 4;
            // 
            // dgvPendingApprovals
            // 
            dgvPendingApprovals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPendingApprovals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPendingApprovals.Dock = DockStyle.Bottom;
            dgvPendingApprovals.Location = new Point(0, 42);
            dgvPendingApprovals.Name = "dgvPendingApprovals";
            dgvPendingApprovals.RowHeadersWidth = 51;
            dgvPendingApprovals.Size = new Size(730, 188);
            dgvPendingApprovals.TabIndex = 3;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(25, 25, 25);
            label10.Location = new Point(19, 9);
            label10.Name = "label10";
            label10.Size = new Size(210, 31);
            label10.TabIndex = 2;
            label10.Text = "Pending Approvals";
            // 
            // panel1
            // 
            panel1.BackColor = Color.IndianRed;
            panel1.Location = new Point(35, 265);
            panel1.Name = "panel1";
            panel1.Size = new Size(0, 0);
            panel1.TabIndex = 3;
            // 
            // panelStats
            // 
            panelStats.BackColor = Color.White;
            panelStats.Controls.Add(btnSearch);
            panelStats.Controls.Add(panelOverweight);
            panelStats.Controls.Add(panelNormal);
            panelStats.Controls.Add(panelUnderweight);
            panelStats.Controls.Add(panelTotalChildren);
            panelStats.Controls.Add(panelSearch);
            panelStats.Dock = DockStyle.Top;
            panelStats.Location = new Point(0, 72);
            panelStats.Name = "panelStats";
            panelStats.Padding = new Padding(20, 10, 20, 10);
            panelStats.Size = new Size(1499, 187);
            panelStats.TabIndex = 2;
            panelStats.Paint += panelStats_Paint;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Silver;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Location = new Point(715, 17);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // panelOverweight
            // 
            panelOverweight.BackColor = Color.FromArgb(245, 190, 0);
            panelOverweight.Controls.Add(lblTotalPopulation);
            panelOverweight.Controls.Add(label9);
            panelOverweight.Location = new Point(1079, 56);
            panelOverweight.Name = "panelOverweight";
            panelOverweight.Size = new Size(320, 112);
            panelOverweight.TabIndex = 3;
            // 
            // lblTotalPopulation
            // 
            lblTotalPopulation.AutoSize = true;
            lblTotalPopulation.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPopulation.ForeColor = Color.White;
            lblTotalPopulation.Location = new Point(19, 37);
            lblTotalPopulation.Name = "lblTotalPopulation";
            lblTotalPopulation.Size = new Size(43, 50);
            lblTotalPopulation.TabIndex = 1;
            lblTotalPopulation.Text = "0";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(19, 12);
            label9.Name = "label9";
            label9.Size = new Size(129, 25);
            label9.TabIndex = 0;
            label9.Text = "Total Residents";
            // 
            // panelNormal
            // 
            panelNormal.BackColor = Color.FromArgb(40, 167, 69);
            panelNormal.Controls.Add(lblTotalPregnant);
            panelNormal.Controls.Add(label7);
            panelNormal.Location = new Point(730, 56);
            panelNormal.Name = "panelNormal";
            panelNormal.Size = new Size(320, 112);
            panelNormal.TabIndex = 3;
            // 
            // lblTotalPregnant
            // 
            lblTotalPregnant.AutoSize = true;
            lblTotalPregnant.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPregnant.ForeColor = Color.White;
            lblTotalPregnant.Location = new Point(19, 37);
            lblTotalPregnant.Name = "lblTotalPregnant";
            lblTotalPregnant.Size = new Size(43, 50);
            lblTotalPregnant.TabIndex = 1;
            lblTotalPregnant.Text = "0";
            lblTotalPregnant.Click += lblNormal_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(19, 12);
            label7.Name = "label7";
            label7.Size = new Size(125, 25);
            label7.TabIndex = 0;
            label7.Text = "Total Pregnant";
            // 
            // panelUnderweight
            // 
            panelUnderweight.BackColor = Color.FromArgb(230, 46, 77);
            panelUnderweight.Controls.Add(lblTotalSeniors);
            panelUnderweight.Controls.Add(labe);
            panelUnderweight.Location = new Point(380, 56);
            panelUnderweight.Name = "panelUnderweight";
            panelUnderweight.Size = new Size(320, 112);
            panelUnderweight.TabIndex = 2;
            // 
            // lblTotalSeniors
            // 
            lblTotalSeniors.AutoSize = true;
            lblTotalSeniors.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalSeniors.ForeColor = Color.White;
            lblTotalSeniors.Location = new Point(19, 37);
            lblTotalSeniors.Name = "lblTotalSeniors";
            lblTotalSeniors.Size = new Size(43, 50);
            lblTotalSeniors.TabIndex = 1;
            lblTotalSeniors.Text = "0";
            // 
            // labe
            // 
            labe.AutoSize = true;
            labe.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labe.ForeColor = Color.White;
            labe.Location = new Point(19, 12);
            labe.Name = "labe";
            labe.Size = new Size(161, 25);
            labe.TabIndex = 0;
            labe.Text = "Total Senior Citizen";
            // 
            // panelTotalChildren
            // 
            panelTotalChildren.BackColor = Color.FromArgb(24, 119, 242);
            panelTotalChildren.Controls.Add(lblTotalChildren);
            panelTotalChildren.Controls.Add(label2);
            panelTotalChildren.Location = new Point(35, 56);
            panelTotalChildren.Name = "panelTotalChildren";
            panelTotalChildren.Size = new Size(320, 112);
            panelTotalChildren.TabIndex = 1;
            // 
            // lblTotalChildren
            // 
            lblTotalChildren.AutoSize = true;
            lblTotalChildren.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalChildren.ForeColor = Color.White;
            lblTotalChildren.Location = new Point(19, 37);
            lblTotalChildren.Name = "lblTotalChildren";
            lblTotalChildren.Size = new Size(43, 50);
            lblTotalChildren.TabIndex = 1;
            lblTotalChildren.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(19, 12);
            label2.Name = "label2";
            label2.Size = new Size(119, 25);
            label2.TabIndex = 0;
            label2.Text = "Total Children";
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.White;
            panelSearch.Controls.Add(label12);
            panelSearch.Controls.Add(txtSearch);
            panelSearch.Location = new Point(35, 13);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(665, 37);
            panelSearch.TabIndex = 0;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(5, 8);
            label12.Name = "label12";
            label12.Size = new Size(30, 20);
            label12.TabIndex = 1;
            label12.Text = "🔍︎";
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Location = new Point(39, 8);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(604, 20);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = SystemColors.ControlLight;
            panelHeader.Controls.Add(label1);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1499, 72);
            panelHeader.TabIndex = 1;
            panelHeader.Paint += panelHeader_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(25, 25, 25);
            label1.Location = new Point(35, 9);
            label1.Name = "label1";
            label1.Size = new Size(263, 54);
            label1.TabIndex = 0;
            label1.Text = "DASHBOARD";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick_1;
            // 
            // ucDash
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelMain);
            Name = "ucDash";
            Size = new Size(1499, 1015);
            panelMain.ResumeLayout(false);
            panel4.ResumeLayout(false);
            flowChartsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartProgramAnalytics).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartDemographics).EndInit();
            panelParticipantsHeader.ResumeLayout(false);
            panelParticipantsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartParticipants).EndInit();
            panel2.ResumeLayout(false);
            panelFeedingPrograms.ResumeLayout(false);
            panelFeedingPrograms.PerformLayout();
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCriticalInventory).EndInit();
            panelRecentHealth.ResumeLayout(false);
            panelRecentHealth.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPendingApprovals).EndInit();
            panelStats.ResumeLayout(false);
            panelOverweight.ResumeLayout(false);
            panelOverweight.PerformLayout();
            panelNormal.ResumeLayout(false);
            panelNormal.PerformLayout();
            panelUnderweight.ResumeLayout(false);
            panelUnderweight.PerformLayout();
            panelTotalChildren.ResumeLayout(false);
            panelTotalChildren.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Label label1;
        private Panel panelStats;
        private TextBox txtSearch;
        private Panel panelSearch;
        private Panel panelHeader;
        private Panel panelTotalChildren;
        private Panel panelOverweight;
        private Label lblTotalPopulation;
        private Label label9;
        private Panel panelNormal;
        private Label lblTotalPregnant;
        private Label label7;
        private Panel panelUnderweight;
        private Label lblTotalSeniors;
        private Label labe;
        private Label lblTotalChildren;
        private Label label2;
        private Panel panelFeedingPrograms;
        private Panel panelRecentHealth;
        private Panel panel1;
        private Label label11;
        private Label label10;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Label label12;
        private System.Windows.Forms.Timer timer1;
        private DataGridView dgvCriticalInventory;
        private DataGridView dgvPendingApprovals;
        private Panel panel5;
        private Button btnSearch;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartProgramAnalytics;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDemographics;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartParticipants;
        private FlowLayoutPanel flowChartsPanel;

        // new controls for participants year filter
        private Panel panelParticipantsHeader;
        private Label lblParticipantsYear;
        private DateTimePicker dtpParticipantsYear;

        // added title labels
        private Label labelAnalytics;
        private Label lblProgramAnalyticsTitle;
        private Label lblDemographicsTitle;
        private Label lblParticipantsTitle;
    }
}