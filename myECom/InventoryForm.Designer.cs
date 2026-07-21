namespace myECom
{
    partial class InventoryForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InventoryForm));
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.gridCard = new System.Windows.Forms.Panel();
            this.productsdgv = new System.Windows.Forms.DataGridView();
            this.gridHeader = new System.Windows.Forms.Panel();
            this.searchlbl = new System.Windows.Forms.Label();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.statsPanel = new System.Windows.Forms.Panel();
            this.cardValue = new System.Windows.Forms.Panel();
            this.lblValueNum = new System.Windows.Forms.Label();
            this.lblValueLbl = new System.Windows.Forms.Label();
            this.cardLow = new System.Windows.Forms.Panel();
            this.lblLowNum = new System.Windows.Forms.Label();
            this.lblLowLbl = new System.Windows.Forms.Label();
            this.cardTotal = new System.Windows.Forms.Panel();
            this.lblTotalNum = new System.Windows.Forms.Label();
            this.lblTotalLbl = new System.Windows.Forms.Label();
            this.topBar = new System.Windows.Forms.Panel();
            this.lblPageSub = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.sidePanel = new System.Windows.Forms.Panel();
            this.formCard = new System.Windows.Forms.Panel();
            this.deletebtn = new System.Windows.Forms.Button();
            this.updatebtn = new System.Windows.Forms.Button();
            this.addbtn = new System.Windows.Forms.Button();
            this.btnDivider = new System.Windows.Forms.Panel();
            this.suppidcb = new System.Windows.Forms.ComboBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.stocktxt = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.pricetxt = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.categorycb = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.pnametxt = new System.Windows.Forms.TextBox();
            this.lblPName = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.sideHeader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblAppSub = new System.Windows.Forms.Label();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.productsdgv)).BeginInit();
            this.gridHeader.SuspendLayout();
            this.statsPanel.SuspendLayout();
            this.cardValue.SuspendLayout();
            this.cardLow.SuspendLayout();
            this.cardTotal.SuspendLayout();
            this.topBar.SuspendLayout();
            this.sidePanel.SuspendLayout();
            this.formCard.SuspendLayout();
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
            this.mainPanel.Size = new System.Drawing.Size(1200, 749);
            this.mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.contentPanel.Controls.Add(this.gridCard);
            this.contentPanel.Controls.Add(this.statsPanel);
            this.contentPanel.Controls.Add(this.topBar);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(280, 0);
            this.contentPanel.Margin = new System.Windows.Forms.Padding(0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(920, 749);
            this.contentPanel.TabIndex = 1;
            // 
            // gridCard
            // 
            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.Controls.Add(this.productsdgv);
            this.gridCard.Controls.Add(this.gridHeader);
            this.gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCard.Location = new System.Drawing.Point(0, 168);
            this.gridCard.Margin = new System.Windows.Forms.Padding(24, 0, 24, 24);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(920, 581);
            this.gridCard.TabIndex = 2;
            // 
            // productsdgv
            // 
            this.productsdgv.AllowUserToAddRows = false;
            this.productsdgv.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.productsdgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.productsdgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.productsdgv.BackgroundColor = System.Drawing.Color.White;
            this.productsdgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.productsdgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.productsdgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.productsdgv.ColumnHeadersHeight = 40;
            this.productsdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.productsdgv.DefaultCellStyle = dataGridViewCellStyle3;
            this.productsdgv.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.productsdgv.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.productsdgv.Location = new System.Drawing.Point(0, 52);
            this.productsdgv.MultiSelect = false;
            this.productsdgv.Name = "productsdgv";
            this.productsdgv.ReadOnly = true;
            this.productsdgv.RowHeadersVisible = false;
            this.productsdgv.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.productsdgv.RowTemplate.Height = 40;
            this.productsdgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.productsdgv.Size = new System.Drawing.Size(920, 394);
            this.productsdgv.TabIndex = 1;
            this.productsdgv.DataSourceChanged += new System.EventHandler(this.productsdgv_DataSourceChanged);
            this.productsdgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.productsdgv_CellContentClick);
            this.productsdgv.SelectionChanged += new System.EventHandler(this.productsdgv_SelectionChanged);
            // 
            // gridHeader
            // 
            this.gridHeader.BackColor = System.Drawing.Color.White;
            this.gridHeader.Controls.Add(this.searchlbl);
            this.gridHeader.Controls.Add(this.searchBox);
            this.gridHeader.Controls.Add(this.lblGridTitle);
            this.gridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridHeader.Location = new System.Drawing.Point(0, 0);
            this.gridHeader.Name = "gridHeader";
            this.gridHeader.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.gridHeader.Size = new System.Drawing.Size(920, 52);
            this.gridHeader.TabIndex = 0;
            // 
            // searchlbl
            // 
            this.searchlbl.BackColor = System.Drawing.Color.Transparent;
            this.searchlbl.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchlbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.searchlbl.Location = new System.Drawing.Point(551, 16);
            this.searchlbl.Name = "searchlbl";
            this.searchlbl.Size = new System.Drawing.Size(139, 18);
            this.searchlbl.TabIndex = 2;
            this.searchlbl.Text = "SEARCH PRODUCT";
            // 
            // searchBox
            // 
            this.searchBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.searchBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.searchBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.searchBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.searchBox.Location = new System.Drawing.Point(696, 12);
            this.searchBox.Name = "searchBox";
            this.searchBox.Size = new System.Drawing.Size(200, 23);
            this.searchBox.TabIndex = 1;
            this.searchBox.TextChanged += new System.EventHandler(this.searchBox_TextChanged);
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblGridTitle.Location = new System.Drawing.Point(16, 16);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(85, 19);
            this.lblGridTitle.TabIndex = 0;
            this.lblGridTitle.Text = "All Products";
            // 
            // statsPanel
            // 
            this.statsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.statsPanel.Controls.Add(this.cardValue);
            this.statsPanel.Controls.Add(this.cardLow);
            this.statsPanel.Controls.Add(this.cardTotal);
            this.statsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.statsPanel.Location = new System.Drawing.Point(0, 72);
            this.statsPanel.Name = "statsPanel";
            this.statsPanel.Padding = new System.Windows.Forms.Padding(24, 16, 24, 0);
            this.statsPanel.Size = new System.Drawing.Size(920, 96);
            this.statsPanel.TabIndex = 1;
            // 
            // cardValue
            // 
            this.cardValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.cardValue.Controls.Add(this.lblValueNum);
            this.cardValue.Controls.Add(this.lblValueLbl);
            this.cardValue.Location = new System.Drawing.Point(392, 16);
            this.cardValue.Name = "cardValue";
            this.cardValue.Size = new System.Drawing.Size(180, 64);
            this.cardValue.TabIndex = 2;
            // 
            // lblValueNum
            // 
            this.lblValueNum.AutoSize = true;
            this.lblValueNum.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblValueNum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblValueNum.Location = new System.Drawing.Point(16, 8);
            this.lblValueNum.Name = "lblValueNum";
            this.lblValueNum.Size = new System.Drawing.Size(35, 30);
            this.lblValueNum.TabIndex = 0;
            this.lblValueNum.Text = "—";
            // 
            // lblValueLbl
            // 
            this.lblValueLbl.AutoSize = true;
            this.lblValueLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblValueLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblValueLbl.Location = new System.Drawing.Point(17, 38);
            this.lblValueLbl.Name = "lblValueLbl";
            this.lblValueLbl.Size = new System.Drawing.Size(86, 13);
            this.lblValueLbl.TabIndex = 1;
            this.lblValueLbl.Text = "Inventory Value";
            // 
            // cardLow
            // 
            this.cardLow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.cardLow.Controls.Add(this.lblLowNum);
            this.cardLow.Controls.Add(this.lblLowLbl);
            this.cardLow.Location = new System.Drawing.Point(196, 16);
            this.cardLow.Name = "cardLow";
            this.cardLow.Size = new System.Drawing.Size(180, 64);
            this.cardLow.TabIndex = 1;
            // 
            // lblLowNum
            // 
            this.lblLowNum.AutoSize = true;
            this.lblLowNum.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblLowNum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblLowNum.Location = new System.Drawing.Point(16, 8);
            this.lblLowNum.Name = "lblLowNum";
            this.lblLowNum.Size = new System.Drawing.Size(35, 30);
            this.lblLowNum.TabIndex = 0;
            this.lblLowNum.Text = "—";
            // 
            // lblLowLbl
            // 
            this.lblLowLbl.AutoSize = true;
            this.lblLowLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblLowLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblLowLbl.Location = new System.Drawing.Point(17, 38);
            this.lblLowLbl.Name = "lblLowLbl";
            this.lblLowLbl.Size = new System.Drawing.Size(94, 13);
            this.lblLowLbl.TabIndex = 1;
            this.lblLowLbl.Text = "Low Stock  (< 10)";
            // 
            // cardTotal
            // 
            this.cardTotal.BackColor = System.Drawing.Color.White;
            this.cardTotal.Controls.Add(this.lblTotalNum);
            this.cardTotal.Controls.Add(this.lblTotalLbl);
            this.cardTotal.Location = new System.Drawing.Point(0, 16);
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.Size = new System.Drawing.Size(180, 64);
            this.cardTotal.TabIndex = 0;
            // 
            // lblTotalNum
            // 
            this.lblTotalNum.AutoSize = true;
            this.lblTotalNum.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalNum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTotalNum.Location = new System.Drawing.Point(16, 8);
            this.lblTotalNum.Name = "lblTotalNum";
            this.lblTotalNum.Size = new System.Drawing.Size(35, 30);
            this.lblTotalNum.TabIndex = 0;
            this.lblTotalNum.Text = "—";
            // 
            // lblTotalLbl
            // 
            this.lblTotalLbl.AutoSize = true;
            this.lblTotalLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTotalLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTotalLbl.Location = new System.Drawing.Point(17, 38);
            this.lblTotalLbl.Name = "lblTotalLbl";
            this.lblTotalLbl.Size = new System.Drawing.Size(79, 13);
            this.lblTotalLbl.TabIndex = 1;
            this.lblTotalLbl.Text = "Total Products";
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
            this.lblPageSub.Size = new System.Drawing.Size(232, 15);
            this.lblPageSub.TabIndex = 1;
            this.lblPageSub.Text = "Manage products, pricing, and stock levels";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageTitle.Location = new System.Drawing.Point(28, 14);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(96, 25);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Inventory";
            // 
            // sidePanel
            // 
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.sidePanel.Controls.Add(this.formCard);
            this.sidePanel.Controls.Add(this.sideHeader);
            this.sidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidePanel.Location = new System.Drawing.Point(0, 0);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new System.Drawing.Size(280, 749);
            this.sidePanel.TabIndex = 0;
            // 
            // formCard
            // 
            this.formCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.formCard.Controls.Add(this.deletebtn);
            this.formCard.Controls.Add(this.updatebtn);
            this.formCard.Controls.Add(this.addbtn);
            this.formCard.Controls.Add(this.btnDivider);
            this.formCard.Controls.Add(this.suppidcb);
            this.formCard.Controls.Add(this.lblSupplier);
            this.formCard.Controls.Add(this.stocktxt);
            this.formCard.Controls.Add(this.lblStock);
            this.formCard.Controls.Add(this.pricetxt);
            this.formCard.Controls.Add(this.lblPrice);
            this.formCard.Controls.Add(this.categorycb);
            this.formCard.Controls.Add(this.lblCategory);
            this.formCard.Controls.Add(this.pnametxt);
            this.formCard.Controls.Add(this.lblPName);
            this.formCard.Controls.Add(this.lblFormTitle);
            this.formCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formCard.Location = new System.Drawing.Point(0, 72);
            this.formCard.Name = "formCard";
            this.formCard.Padding = new System.Windows.Forms.Padding(20, 16, 20, 20);
            this.formCard.Size = new System.Drawing.Size(280, 677);
            this.formCard.TabIndex = 1;
            // 
            // deletebtn
            // 
            this.deletebtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.deletebtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deletebtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.deletebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deletebtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.deletebtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.deletebtn.Location = new System.Drawing.Point(20, 479);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(240, 36);
            this.deletebtn.TabIndex = 14;
            this.deletebtn.Text = "🗑  Delete Selected";
            this.deletebtn.UseVisualStyleBackColor = false;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // updatebtn
            // 
            this.updatebtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(52)))));
            this.updatebtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.updatebtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(90)))));
            this.updatebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updatebtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.updatebtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(220)))));
            this.updatebtn.Location = new System.Drawing.Point(20, 435);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(240, 36);
            this.updatebtn.TabIndex = 13;
            this.updatebtn.Text = "↻  Update Selected";
            this.updatebtn.UseVisualStyleBackColor = false;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // addbtn
            // 
            this.addbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.addbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addbtn.FlatAppearance.BorderSize = 0;
            this.addbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addbtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.addbtn.ForeColor = System.Drawing.Color.White;
            this.addbtn.Location = new System.Drawing.Point(20, 389);
            this.addbtn.Name = "addbtn";
            this.addbtn.Size = new System.Drawing.Size(240, 38);
            this.addbtn.TabIndex = 12;
            this.addbtn.Text = "+ Add Product";
            this.addbtn.UseVisualStyleBackColor = false;
            this.addbtn.Click += new System.EventHandler(this.addbtn_Click);
            // 
            // btnDivider
            // 
            this.btnDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnDivider.Location = new System.Drawing.Point(20, 378);
            this.btnDivider.Name = "btnDivider";
            this.btnDivider.Size = new System.Drawing.Size(240, 1);
            this.btnDivider.TabIndex = 11;
            // 
            // suppidcb
            // 
            this.suppidcb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            this.suppidcb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.suppidcb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.suppidcb.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.suppidcb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.suppidcb.FormattingEnabled = true;
            this.suppidcb.Location = new System.Drawing.Point(20, 324);
            this.suppidcb.Name = "suppidcb";
            this.suppidcb.Size = new System.Drawing.Size(240, 25);
            this.suppidcb.TabIndex = 10;
            // 
            // lblSupplier
            // 
            this.lblSupplier.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.lblSupplier.Location = new System.Drawing.Point(20, 304);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(240, 18);
            this.lblSupplier.TabIndex = 9;
            this.lblSupplier.Text = "SUPPLIER ID";
            // 
            // stocktxt
            // 
            this.stocktxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            this.stocktxt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.stocktxt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.stocktxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.stocktxt.Location = new System.Drawing.Point(20, 260);
            this.stocktxt.Name = "stocktxt";
            this.stocktxt.Size = new System.Drawing.Size(240, 24);
            this.stocktxt.TabIndex = 8;
            // 
            // lblStock
            // 
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.lblStock.Location = new System.Drawing.Point(20, 240);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(240, 18);
            this.lblStock.TabIndex = 7;
            this.lblStock.Text = "STOCK QUANTITY";
            // 
            // pricetxt
            // 
            this.pricetxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            this.pricetxt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pricetxt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.pricetxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.pricetxt.Location = new System.Drawing.Point(20, 196);
            this.pricetxt.Name = "pricetxt";
            this.pricetxt.Size = new System.Drawing.Size(240, 24);
            this.pricetxt.TabIndex = 6;
            // 
            // lblPrice
            // 
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.lblPrice.Location = new System.Drawing.Point(20, 176);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(240, 18);
            this.lblPrice.TabIndex = 5;
            this.lblPrice.Text = "PRICE (PKR)";
            // 
            // categorycb
            // 
            this.categorycb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            this.categorycb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.categorycb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.categorycb.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.categorycb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.categorycb.FormattingEnabled = true;
            this.categorycb.Location = new System.Drawing.Point(20, 132);
            this.categorycb.Name = "categorycb";
            this.categorycb.Size = new System.Drawing.Size(240, 25);
            this.categorycb.TabIndex = 4;
            // 
            // lblCategory
            // 
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.lblCategory.Location = new System.Drawing.Point(20, 112);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(240, 18);
            this.lblCategory.TabIndex = 3;
            this.lblCategory.Text = "CATEGORY ID";
            // 
            // pnametxt
            // 
            this.pnametxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            this.pnametxt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnametxt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.pnametxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.pnametxt.Location = new System.Drawing.Point(20, 68);
            this.pnametxt.Name = "pnametxt";
            this.pnametxt.Size = new System.Drawing.Size(240, 24);
            this.pnametxt.TabIndex = 2;
            // 
            // lblPName
            // 
            this.lblPName.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.lblPName.Location = new System.Drawing.Point(20, 48);
            this.lblPName.Name = "lblPName";
            this.lblPName.Size = new System.Drawing.Size(240, 18);
            this.lblPName.TabIndex = 1;
            this.lblPName.Text = "PRODUCT NAME";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.lblFormTitle.Location = new System.Drawing.Point(20, 16);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(240, 24);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Product Details";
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
            this.sideHeader.Padding = new System.Windows.Forms.Padding(20, 16, 20, 0);
            this.sideHeader.Size = new System.Drawing.Size(280, 72);
            this.sideHeader.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(75, 75);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // lblAppSub
            // 
            this.lblAppSub.AutoSize = true;
            this.lblAppSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAppSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(160)))));
            this.lblAppSub.Location = new System.Drawing.Point(85, 40);
            this.lblAppSub.Name = "lblAppSub";
            this.lblAppSub.Size = new System.Drawing.Size(55, 13);
            this.lblAppSub.TabIndex = 7;
            this.lblAppSub.Text = "Inventory";
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(80, 15);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(84, 25);
            this.lblAppTitle.TabIndex = 6;
            this.lblAppTitle.Text = "myECom";
            // 
            // InventoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1200, 749);
            this.Controls.Add(this.mainPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "InventoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "myECom — Inventory";
            this.Load += new System.EventHandler(this.InventoryForm_Load);
            this.mainPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.productsdgv)).EndInit();
            this.gridHeader.ResumeLayout(false);
            this.gridHeader.PerformLayout();
            this.statsPanel.ResumeLayout(false);
            this.cardValue.ResumeLayout(false);
            this.cardValue.PerformLayout();
            this.cardLow.ResumeLayout(false);
            this.cardLow.PerformLayout();
            this.cardTotal.ResumeLayout(false);
            this.cardTotal.PerformLayout();
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.sidePanel.ResumeLayout(false);
            this.formCard.ResumeLayout(false);
            this.formCard.PerformLayout();
            this.sideHeader.ResumeLayout(false);
            this.sideHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion


        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel sidePanel;
        private System.Windows.Forms.Panel sideHeader;
        private System.Windows.Forms.Panel formCard;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblPName;
        private System.Windows.Forms.TextBox pnametxt;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox categorycb;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox pricetxt;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox stocktxt;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox suppidcb;
        private System.Windows.Forms.Panel btnDivider;
        private System.Windows.Forms.Button addbtn;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSub;
        private System.Windows.Forms.Panel statsPanel;
        private System.Windows.Forms.Panel cardTotal;
        private System.Windows.Forms.Label lblTotalNum;
        private System.Windows.Forms.Label lblTotalLbl;
        private System.Windows.Forms.Panel cardLow;
        private System.Windows.Forms.Label lblLowNum;
        private System.Windows.Forms.Label lblLowLbl;
        private System.Windows.Forms.Panel cardValue;
        private System.Windows.Forms.Label lblValueNum;
        private System.Windows.Forms.Label lblValueLbl;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.Panel gridHeader;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.DataGridView productsdgv;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label searchlbl;
        private System.Windows.Forms.Label lblAppSub;
    }
}