namespace myECom
{
    partial class ForecastForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ForecastForm));
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.chartCard = new System.Windows.Forms.Panel();
            this.salesChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.topBar = new System.Windows.Forms.Panel();
            this.lblPageSub = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.sidePanel = new System.Windows.Forms.Panel();
            this.formCard = new System.Windows.Forms.Panel();
            this.forecastdgv = new System.Windows.Forms.DataGridView();
            this.colDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDgvTitle = new System.Windows.Forms.Label();
            this.statuslbl = new System.Windows.Forms.Label();
            this.btnDivider = new System.Windows.Forms.Panel();
            this.clearbtn = new System.Windows.Forms.Button();
            this.generatebtn = new System.Windows.Forms.Button();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.sideHeader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblAppSub = new System.Windows.Forms.Label();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.chartCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.salesChart)).BeginInit();
            this.topBar.SuspendLayout();
            this.sidePanel.SuspendLayout();
            this.formCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.forecastdgv)).BeginInit();
            this.sideHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.Controls.Add(this.contentPanel);
            this.mainPanel.Controls.Add(this.sidePanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1200, 720);
            this.mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.contentPanel.Controls.Add(this.chartCard);
            this.contentPanel.Controls.Add(this.topBar);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(300, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(900, 720);
            this.contentPanel.TabIndex = 1;
            // 
            // chartCard
            // 
            this.chartCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chartCard.BackColor = System.Drawing.Color.White;
            this.chartCard.Controls.Add(this.salesChart);
            this.chartCard.Location = new System.Drawing.Point(24, 96);
            this.chartCard.Name = "chartCard";
            this.chartCard.Padding = new System.Windows.Forms.Padding(16);
            this.chartCard.Size = new System.Drawing.Size(852, 462);
            this.chartCard.TabIndex = 1;
            // 
            // salesChart
            // 
            chartArea2.Name = "MainArea";
            this.salesChart.ChartAreas.Add(chartArea2);
            this.salesChart.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Name = "DefaultLegend";
            this.salesChart.Legends.Add(legend2);
            this.salesChart.Location = new System.Drawing.Point(16, 16);
            this.salesChart.Name = "salesChart";
            series2.ChartArea = "MainArea";
            series2.Legend = "DefaultLegend";
            series2.Name = "Series1";
            this.salesChart.Series.Add(series2);
            this.salesChart.Size = new System.Drawing.Size(820, 430);
            this.salesChart.TabIndex = 0;
            this.salesChart.Text = "salesChart";
            // 
            // topBar
            // 
            this.topBar.BackColor = System.Drawing.Color.White;
            this.topBar.Controls.Add(this.lblPageSub);
            this.topBar.Controls.Add(this.lblPageTitle);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Padding = new System.Windows.Forms.Padding(28, 0, 28, 0);
            this.topBar.Size = new System.Drawing.Size(900, 72);
            this.topBar.TabIndex = 0;
            // 
            // lblPageSub
            // 
            this.lblPageSub.AutoSize = true;
            this.lblPageSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPageSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPageSub.Location = new System.Drawing.Point(30, 40);
            this.lblPageSub.Name = "lblPageSub";
            this.lblPageSub.Size = new System.Drawing.Size(364, 23);
            this.lblPageSub.TabIndex = 1;
            this.lblPageSub.Text = "Predict future revenue using Linear Regression";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageTitle.Location = new System.Drawing.Point(28, 14);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(195, 38);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Sales Forecast";
            // 
            // sidePanel
            // 
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.sidePanel.Controls.Add(this.formCard);
            this.sidePanel.Controls.Add(this.sideHeader);
            this.sidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidePanel.Location = new System.Drawing.Point(0, 0);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new System.Drawing.Size(300, 720);
            this.sidePanel.TabIndex = 0;
            // 
            // formCard
            // 
            this.formCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.formCard.Controls.Add(this.forecastdgv);
            this.formCard.Controls.Add(this.lblDgvTitle);
            this.formCard.Controls.Add(this.statuslbl);
            this.formCard.Controls.Add(this.btnDivider);
            this.formCard.Controls.Add(this.clearbtn);
            this.formCard.Controls.Add(this.generatebtn);
            this.formCard.Controls.Add(this.lblFormTitle);
            this.formCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formCard.Location = new System.Drawing.Point(0, 72);
            this.formCard.Name = "formCard";
            this.formCard.Size = new System.Drawing.Size(300, 648);
            this.formCard.TabIndex = 1;
            // 
            // forecastdgv
            // 
            this.forecastdgv.AllowUserToAddRows = false;
            this.forecastdgv.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.forecastdgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.forecastdgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.forecastdgv.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.forecastdgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.forecastdgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(220)))));
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.forecastdgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.forecastdgv.ColumnHeadersHeight = 35;
            this.forecastdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.forecastdgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDay,
            this.colAmount});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.forecastdgv.DefaultCellStyle = dataGridViewCellStyle6;
            this.forecastdgv.EnableHeadersVisualStyles = false;
            this.forecastdgv.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.forecastdgv.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.forecastdgv.Location = new System.Drawing.Point(20, 223);
            this.forecastdgv.MultiSelect = false;
            this.forecastdgv.Name = "forecastdgv";
            this.forecastdgv.ReadOnly = true;
            this.forecastdgv.RowHeadersVisible = false;
            this.forecastdgv.RowTemplate.Height = 30;
            this.forecastdgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.forecastdgv.Size = new System.Drawing.Size(260, 301);
            this.forecastdgv.TabIndex = 6;
            // 
            // colDay
            // 
            this.colDay.HeaderText = "Timeline";
            this.colDay.Name = "colDay";
            this.colDay.ReadOnly = true;
            // 
            // colAmount
            // 
            this.colAmount.HeaderText = "Revenue";
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            // 
            // lblDgvTitle
            // 
            this.lblDgvTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblDgvTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.lblDgvTitle.Location = new System.Drawing.Point(20, 198);
            this.lblDgvTitle.Name = "lblDgvTitle";
            this.lblDgvTitle.Size = new System.Drawing.Size(260, 20);
            this.lblDgvTitle.TabIndex = 5;
            this.lblDgvTitle.Text = "Tabular Data";
            // 
            // statuslbl
            // 
            this.statuslbl.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.statuslbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.statuslbl.Location = new System.Drawing.Point(20, 165);
            this.statuslbl.Name = "statuslbl";
            this.statuslbl.Size = new System.Drawing.Size(260, 40);
            this.statuslbl.TabIndex = 4;
            this.statuslbl.Text = "Status: Waiting for action...";
            // 
            // btnDivider
            // 
            this.btnDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnDivider.Location = new System.Drawing.Point(20, 155);
            this.btnDivider.Name = "btnDivider";
            this.btnDivider.Size = new System.Drawing.Size(260, 1);
            this.btnDivider.TabIndex = 3;
            // 
            // clearbtn
            // 
            this.clearbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(52)))));
            this.clearbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clearbtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(90)))));
            this.clearbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearbtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.clearbtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(220)))));
            this.clearbtn.Location = new System.Drawing.Point(20, 100);
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.Size = new System.Drawing.Size(260, 40);
            this.clearbtn.TabIndex = 2;
            this.clearbtn.Text = "↻  Reload Data";
            this.clearbtn.UseVisualStyleBackColor = false;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // generatebtn
            // 
            this.generatebtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.generatebtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.generatebtn.FlatAppearance.BorderSize = 0;
            this.generatebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.generatebtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.generatebtn.ForeColor = System.Drawing.Color.White;
            this.generatebtn.Location = new System.Drawing.Point(20, 50);
            this.generatebtn.Name = "generatebtn";
            this.generatebtn.Size = new System.Drawing.Size(260, 40);
            this.generatebtn.TabIndex = 1;
            this.generatebtn.Text = "📈  Generate Forecast";
            this.generatebtn.UseVisualStyleBackColor = false;
            this.generatebtn.Click += new System.EventHandler(this.generatebtn_Click);
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.lblFormTitle.Location = new System.Drawing.Point(20, 16);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(260, 24);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Forecast Controls";
            // 
            // sideHeader
            // 
            this.sideHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.sideHeader.Controls.Add(this.pictureBox1);
            this.sideHeader.Controls.Add(this.lblAppSub);
            this.sideHeader.Controls.Add(this.lblAppTitle);
            this.sideHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.sideHeader.Location = new System.Drawing.Point(0, 0);
            this.sideHeader.Name = "sideHeader";
            this.sideHeader.Size = new System.Drawing.Size(300, 72);
            this.sideHeader.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(75, 75);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(80, 15);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(119, 36);
            this.lblAppTitle.TabIndex = 3;
            this.lblAppTitle.Text = "myECom";
            // 
            // lblAppSub
            // 
            this.lblAppSub.AutoSize = true;
            this.lblAppSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAppSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(160)))));
            this.lblAppSub.Location = new System.Drawing.Point(85, 40);
            this.lblAppSub.Name = "lblAppSub";
            this.lblAppSub.Size = new System.Drawing.Size(68, 21);
            this.lblAppSub.TabIndex = 4;
            this.lblAppSub.Text = "Forecast";
            // 
            // ForecastForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.mainPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "ForecastForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "myECom — Sales Forecast";
            this.Load += new System.EventHandler(this.ForecastForm_Load);
            this.mainPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.chartCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.salesChart)).EndInit();
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.sidePanel.ResumeLayout(false);
            this.formCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.forecastdgv)).EndInit();
            this.sideHeader.ResumeLayout(false);
            this.sideHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion


        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel sidePanel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel sideHeader;
        private System.Windows.Forms.Panel formCard;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Button generatebtn;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.Panel btnDivider;
        private System.Windows.Forms.Label statuslbl;
        private System.Windows.Forms.Label lblDgvTitle;
        private System.Windows.Forms.DataGridView forecastdgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSub;
        private System.Windows.Forms.Panel chartCard;
        private System.Windows.Forms.DataVisualization.Charting.Chart salesChart;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppSub;
    }
}