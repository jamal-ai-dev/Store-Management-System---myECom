namespace myECom
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.mainCard = new System.Windows.Forms.Panel();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.statsPanel = new System.Windows.Forms.Panel();
            this.cardRevenue = new System.Windows.Forms.Panel();
            this.revenuelbl = new System.Windows.Forms.Label();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.cardPlaceholder1 = new System.Windows.Forms.Panel();
            this.lblP1Val = new System.Windows.Forms.Label();
            this.lblP1Title = new System.Windows.Forms.Label();
            this.cardPlaceholder2 = new System.Windows.Forms.Panel();
            this.lblP2Val = new System.Windows.Forms.Label();
            this.lblP2Title = new System.Windows.Forms.Label();
            this.topBar = new System.Windows.Forms.Panel();
            this.lblPageSub = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.sidePanel = new System.Windows.Forms.Panel();
            this.navPanel = new System.Windows.Forms.Panel();
            this.salesbtn = new System.Windows.Forms.Button();
            this.inventorybtn = new System.Windows.Forms.Button();
            this.forecastbtn = new System.Windows.Forms.Button();
            this.historybtn = new System.Windows.Forms.Button();
            this.logoutbtn = new System.Windows.Forms.Button();
            this.sideHeader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblAppSub = new System.Windows.Forms.Label();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.mainCard.SuspendLayout();
            this.statsPanel.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.cardPlaceholder1.SuspendLayout();
            this.cardPlaceholder2.SuspendLayout();
            this.topBar.SuspendLayout();
            this.sidePanel.SuspendLayout();
            this.navPanel.SuspendLayout();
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
            this.contentPanel.Controls.Add(this.mainCard);
            this.contentPanel.Controls.Add(this.statsPanel);
            this.contentPanel.Controls.Add(this.topBar);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(280, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(920, 720);
            this.contentPanel.TabIndex = 1;
            // 
            // mainCard
            // 
            this.mainCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mainCard.BackColor = System.Drawing.Color.White;
            this.mainCard.Controls.Add(this.lblInstructions);
            this.mainCard.Controls.Add(this.lblWelcome);
            this.mainCard.Location = new System.Drawing.Point(28, 202);
            this.mainCard.Name = "mainCard";
            this.mainCard.Padding = new System.Windows.Forms.Padding(30);
            this.mainCard.Size = new System.Drawing.Size(864, 429);
            this.mainCard.TabIndex = 2;
            this.mainCard.Paint += new System.Windows.Forms.PaintEventHandler(this.mainCard_Paint);
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInstructions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblInstructions.Location = new System.Drawing.Point(31, 70);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(356, 19);
            this.lblInstructions.TabIndex = 1;
            this.lblInstructions.Text = "Select an option from the sidebar to manage the system.";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblWelcome.Location = new System.Drawing.Point(30, 30);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(164, 30);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome back!";
            // 
            // statsPanel
            // 
            this.statsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.statsPanel.Controls.Add(this.cardRevenue);
            this.statsPanel.Controls.Add(this.cardPlaceholder1);
            this.statsPanel.Controls.Add(this.cardPlaceholder2);
            this.statsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.statsPanel.Location = new System.Drawing.Point(0, 72);
            this.statsPanel.Name = "statsPanel";
            this.statsPanel.Padding = new System.Windows.Forms.Padding(28, 20, 28, 0);
            this.statsPanel.Size = new System.Drawing.Size(920, 110);
            this.statsPanel.TabIndex = 1;
            // 
            // cardRevenue
            // 
            this.cardRevenue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.cardRevenue.Controls.Add(this.revenuelbl);
            this.cardRevenue.Controls.Add(this.lblRevenueTitle);
            this.cardRevenue.Location = new System.Drawing.Point(28, 20);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Size = new System.Drawing.Size(260, 75);
            this.cardRevenue.TabIndex = 0;
            // 
            // revenuelbl
            // 
            this.revenuelbl.AutoSize = true;
            this.revenuelbl.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.revenuelbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.revenuelbl.Location = new System.Drawing.Point(14, 10);
            this.revenuelbl.Name = "revenuelbl";
            this.revenuelbl.Size = new System.Drawing.Size(98, 32);
            this.revenuelbl.TabIndex = 0;
            this.revenuelbl.Text = "Rs. 0.00";
            // 
            // lblRevenueTitle
            // 
            this.lblRevenueTitle.AutoSize = true;
            this.lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblRevenueTitle.Location = new System.Drawing.Point(18, 44);
            this.lblRevenueTitle.Name = "lblRevenueTitle";
            this.lblRevenueTitle.Size = new System.Drawing.Size(128, 15);
            this.lblRevenueTitle.TabIndex = 1;
            this.lblRevenueTitle.Text = "TOTAL SALES REVENUE";
            // 
            // cardPlaceholder1
            // 
            this.cardPlaceholder1.BackColor = System.Drawing.Color.White;
            this.cardPlaceholder1.Controls.Add(this.lblP1Val);
            this.cardPlaceholder1.Controls.Add(this.lblP1Title);
            this.cardPlaceholder1.Location = new System.Drawing.Point(310, 20);
            this.cardPlaceholder1.Name = "cardPlaceholder1";
            this.cardPlaceholder1.Size = new System.Drawing.Size(260, 75);
            this.cardPlaceholder1.TabIndex = 1;
            // 
            // lblP1Val
            // 
            this.lblP1Val.AutoSize = true;
            this.lblP1Val.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblP1Val.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblP1Val.Location = new System.Drawing.Point(14, 10);
            this.lblP1Val.Name = "lblP1Val";
            this.lblP1Val.Size = new System.Drawing.Size(39, 32);
            this.lblP1Val.TabIndex = 0;
            this.lblP1Val.Text = "—";
            // 
            // lblP1Title
            // 
            this.lblP1Title.AutoSize = true;
            this.lblP1Title.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblP1Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblP1Title.Location = new System.Drawing.Point(18, 44);
            this.lblP1Title.Name = "lblP1Title";
            this.lblP1Title.Size = new System.Drawing.Size(109, 15);
            this.lblP1Title.TabIndex = 1;
            this.lblP1Title.Text = "ACTIVE PRODUCTS";
            // 
            // cardPlaceholder2
            // 
            this.cardPlaceholder2.BackColor = System.Drawing.Color.White;
            this.cardPlaceholder2.Controls.Add(this.lblP2Val);
            this.cardPlaceholder2.Controls.Add(this.lblP2Title);
            this.cardPlaceholder2.Location = new System.Drawing.Point(592, 20);
            this.cardPlaceholder2.Name = "cardPlaceholder2";
            this.cardPlaceholder2.Size = new System.Drawing.Size(260, 75);
            this.cardPlaceholder2.TabIndex = 2;
            // 
            // lblP2Val
            // 
            this.lblP2Val.AutoSize = true;
            this.lblP2Val.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblP2Val.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblP2Val.Location = new System.Drawing.Point(14, 10);
            this.lblP2Val.Name = "lblP2Val";
            this.lblP2Val.Size = new System.Drawing.Size(39, 32);
            this.lblP2Val.TabIndex = 0;
            this.lblP2Val.Text = "—";
            // 
            // lblP2Title
            // 
            this.lblP2Title.AutoSize = true;
            this.lblP2Title.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblP2Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblP2Title.Location = new System.Drawing.Point(18, 44);
            this.lblP2Title.Name = "lblP2Title";
            this.lblP2Title.Size = new System.Drawing.Size(116, 15);
            this.lblP2Title.TabIndex = 1;
            this.lblP2Title.Text = "ORDERS PROCESSED";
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
            this.topBar.Size = new System.Drawing.Size(920, 72);
            this.topBar.TabIndex = 0;
            // 
            // lblPageSub
            // 
            this.lblPageSub.AutoSize = true;
            this.lblPageSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPageSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPageSub.Location = new System.Drawing.Point(30, 40);
            this.lblPageSub.Name = "lblPageSub";
            this.lblPageSub.Size = new System.Drawing.Size(201, 15);
            this.lblPageSub.TabIndex = 1;
            this.lblPageSub.Text = "System metrics and quick navigation";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageTitle.Location = new System.Drawing.Point(28, 14);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(93, 25);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Overview";
            // 
            // sidePanel
            // 
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.sidePanel.Controls.Add(this.navPanel);
            this.sidePanel.Controls.Add(this.sideHeader);
            this.sidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidePanel.Location = new System.Drawing.Point(0, 0);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new System.Drawing.Size(280, 720);
            this.sidePanel.TabIndex = 0;
            // 
            // navPanel
            // 
            this.navPanel.Controls.Add(this.salesbtn);
            this.navPanel.Controls.Add(this.inventorybtn);
            this.navPanel.Controls.Add(this.forecastbtn);
            this.navPanel.Controls.Add(this.historybtn);
            this.navPanel.Controls.Add(this.logoutbtn);
            this.navPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.navPanel.Location = new System.Drawing.Point(0, 72);
            this.navPanel.Name = "navPanel";
            this.navPanel.Padding = new System.Windows.Forms.Padding(20, 30, 20, 30);
            this.navPanel.Size = new System.Drawing.Size(280, 648);
            this.navPanel.TabIndex = 1;
            // 
            // salesbtn
            // 
            this.salesbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(52)))));
            this.salesbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.salesbtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(90)))));
            this.salesbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.salesbtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.salesbtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.salesbtn.Location = new System.Drawing.Point(20, 30);
            this.salesbtn.Name = "salesbtn";
            this.salesbtn.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.salesbtn.Size = new System.Drawing.Size(240, 45);
            this.salesbtn.TabIndex = 0;
            this.salesbtn.Text = "🛒  Point of Sale";
            this.salesbtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.salesbtn.UseVisualStyleBackColor = false;
            this.salesbtn.Click += new System.EventHandler(this.salesbtn_Click);
            // 
            // inventorybtn
            // 
            this.inventorybtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.inventorybtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.inventorybtn.FlatAppearance.BorderSize = 0;
            this.inventorybtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.inventorybtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.inventorybtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(220)))));
            this.inventorybtn.Location = new System.Drawing.Point(20, 85);
            this.inventorybtn.Name = "inventorybtn";
            this.inventorybtn.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.inventorybtn.Size = new System.Drawing.Size(240, 45);
            this.inventorybtn.TabIndex = 1;
            this.inventorybtn.Text = "📦  Inventory Management";
            this.inventorybtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.inventorybtn.UseVisualStyleBackColor = false;
            this.inventorybtn.Click += new System.EventHandler(this.inventorybtn_Click);
            // 
            // forecastbtn
            // 
            this.forecastbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.forecastbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.forecastbtn.FlatAppearance.BorderSize = 0;
            this.forecastbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.forecastbtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.forecastbtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(220)))));
            this.forecastbtn.Location = new System.Drawing.Point(20, 140);
            this.forecastbtn.Name = "forecastbtn";
            this.forecastbtn.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.forecastbtn.Size = new System.Drawing.Size(240, 45);
            this.forecastbtn.TabIndex = 2;
            this.forecastbtn.Text = "📈  Sales Forecast";
            this.forecastbtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.forecastbtn.UseVisualStyleBackColor = false;
            this.forecastbtn.Click += new System.EventHandler(this.forecastbtn_Click);
            // 
            // historybtn
            // 
            this.historybtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.historybtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.historybtn.FlatAppearance.BorderSize = 0;
            this.historybtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.historybtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.historybtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(220)))));
            this.historybtn.Location = new System.Drawing.Point(20, 195);
            this.historybtn.Name = "historybtn";
            this.historybtn.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.historybtn.Size = new System.Drawing.Size(240, 45);
            this.historybtn.TabIndex = 3;
            this.historybtn.Text = "📋  Sales History";
            this.historybtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.historybtn.UseVisualStyleBackColor = false;
            this.historybtn.Click += new System.EventHandler(this.historybtn_Click);
            // 
            // logoutbtn
            // 
            this.logoutbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.logoutbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.logoutbtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.logoutbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutbtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.logoutbtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.logoutbtn.Location = new System.Drawing.Point(20, 492);
            this.logoutbtn.Name = "logoutbtn";
            this.logoutbtn.Size = new System.Drawing.Size(240, 45);
            this.logoutbtn.TabIndex = 4;
            this.logoutbtn.Text = "🚪  Secure Logout";
            this.logoutbtn.UseVisualStyleBackColor = false;
            this.logoutbtn.Click += new System.EventHandler(this.logoutbtn_Click);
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
            this.sideHeader.Size = new System.Drawing.Size(280, 72);
            this.sideHeader.TabIndex = 0;
            this.sideHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.sideHeader_Paint);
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
            // lblAppSub
            // 
            this.lblAppSub.AutoSize = true;
            this.lblAppSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAppSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(160)))));
            this.lblAppSub.Location = new System.Drawing.Point(85, 40);
            this.lblAppSub.Name = "lblAppSub";
            this.lblAppSub.Size = new System.Drawing.Size(64, 13);
            this.lblAppSub.TabIndex = 4;
            this.lblAppSub.Text = "Dashboard";
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(80, 15);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(84, 25);
            this.lblAppTitle.TabIndex = 3;
            this.lblAppTitle.Text = "myECom";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.mainPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "myECom — Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.mainPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.mainCard.ResumeLayout(false);
            this.mainCard.PerformLayout();
            this.statsPanel.ResumeLayout(false);
            this.cardRevenue.ResumeLayout(false);
            this.cardRevenue.PerformLayout();
            this.cardPlaceholder1.ResumeLayout(false);
            this.cardPlaceholder1.PerformLayout();
            this.cardPlaceholder2.ResumeLayout(false);
            this.cardPlaceholder2.PerformLayout();
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.sidePanel.ResumeLayout(false);
            this.navPanel.ResumeLayout(false);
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
        private System.Windows.Forms.Panel navPanel;
        private System.Windows.Forms.Button salesbtn;
        private System.Windows.Forms.Button inventorybtn;
        private System.Windows.Forms.Button forecastbtn;
        private System.Windows.Forms.Button historybtn;
        private System.Windows.Forms.Button logoutbtn;
        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSub;
        private System.Windows.Forms.Panel statsPanel;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label revenuelbl;
        private System.Windows.Forms.Panel cardPlaceholder1;
        private System.Windows.Forms.Label lblP1Title;
        private System.Windows.Forms.Label lblP1Val;
        private System.Windows.Forms.Panel cardPlaceholder2;
        private System.Windows.Forms.Label lblP2Title;
        private System.Windows.Forms.Label lblP2Val;
        private System.Windows.Forms.Panel mainCard;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppSub;
    }
}