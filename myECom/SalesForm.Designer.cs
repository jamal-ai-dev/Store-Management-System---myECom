namespace myECom
{
    partial class SalesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesForm));
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.gridCard = new System.Windows.Forms.Panel();
            this.cartdgv = new System.Windows.Forms.DataGridView();
            this.colID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridHeader = new System.Windows.Forms.Panel();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.statsPanel = new System.Windows.Forms.Panel();
            this.checkoutbtn = new System.Windows.Forms.Button();
            this.clearcartbtn = new System.Windows.Forms.Button();
            this.cardTotal = new System.Windows.Forms.Panel();
            this.grandtotallbl = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.topBar = new System.Windows.Forms.Panel();
            this.lblPageSub = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.sidePanel = new System.Windows.Forms.Panel();
            this.formCard = new System.Windows.Forms.Panel();
            this.qrbox = new System.Windows.Forms.PictureBox();
            this.lblQRTitle = new System.Windows.Forms.Label();
            this.btnDivider2 = new System.Windows.Forms.Panel();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblScan = new System.Windows.Forms.Label();
            this.btnDivider1 = new System.Windows.Forms.Panel();
            this.cartbtn = new System.Windows.Forms.Button();
            this.qtynud = new System.Windows.Forms.NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.productcb = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.sideHeader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblAppSub = new System.Windows.Forms.Label();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cartdgv)).BeginInit();
            this.gridHeader.SuspendLayout();
            this.statsPanel.SuspendLayout();
            this.cardTotal.SuspendLayout();
            this.topBar.SuspendLayout();
            this.sidePanel.SuspendLayout();
            this.formCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.qrbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qtynud)).BeginInit();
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
            this.contentPanel.Controls.Add(this.gridCard);
            this.contentPanel.Controls.Add(this.statsPanel);
            this.contentPanel.Controls.Add(this.topBar);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(300, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(900, 720);
            this.contentPanel.TabIndex = 1;
            // 
            // gridCard
            // 
            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.Controls.Add(this.cartdgv);
            this.gridCard.Controls.Add(this.gridHeader);
            this.gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCard.Location = new System.Drawing.Point(0, 168);
            this.gridCard.Margin = new System.Windows.Forms.Padding(24, 0, 24, 24);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(900, 552);
            this.gridCard.TabIndex = 2;
            // 
            // cartdgv
            // 
            this.cartdgv.AllowUserToAddRows = false;
            this.cartdgv.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.cartdgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.cartdgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.cartdgv.BackgroundColor = System.Drawing.Color.White;
            this.cartdgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cartdgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.cartdgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.cartdgv.ColumnHeadersHeight = 40;
            this.cartdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.cartdgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colID,
            this.colName,
            this.colPrice,
            this.colQty,
            this.colTotal});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.cartdgv.DefaultCellStyle = dataGridViewCellStyle3;
            this.cartdgv.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cartdgv.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.cartdgv.Location = new System.Drawing.Point(0, 52);
            this.cartdgv.MultiSelect = false;
            this.cartdgv.Name = "cartdgv";
            this.cartdgv.ReadOnly = true;
            this.cartdgv.RowHeadersVisible = false;
            this.cartdgv.RowTemplate.Height = 40;
            this.cartdgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.cartdgv.Size = new System.Drawing.Size(900, 402);
            this.cartdgv.TabIndex = 1;
            this.cartdgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.cartdgv_CellContentClick);
            // 
            // colID
            // 
            this.colID.HeaderText = "Product ID";
            this.colID.Name = "colID";
            this.colID.ReadOnly = true;
            this.colID.Visible = false;
            // 
            // colName
            // 
            this.colName.HeaderText = "Product Name";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            // 
            // colPrice
            // 
            this.colPrice.HeaderText = "Unit Price";
            this.colPrice.Name = "colPrice";
            this.colPrice.ReadOnly = true;
            // 
            // colQty
            // 
            this.colQty.HeaderText = "Quantity";
            this.colQty.Name = "colQty";
            this.colQty.ReadOnly = true;
            // 
            // colTotal
            // 
            this.colTotal.HeaderText = "Line Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // gridHeader
            // 
            this.gridHeader.BackColor = System.Drawing.Color.White;
            this.gridHeader.Controls.Add(this.lblGridTitle);
            this.gridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridHeader.Location = new System.Drawing.Point(0, 0);
            this.gridHeader.Name = "gridHeader";
            this.gridHeader.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.gridHeader.Size = new System.Drawing.Size(900, 52);
            this.gridHeader.TabIndex = 0;
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblGridTitle.Location = new System.Drawing.Point(16, 16);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(96, 19);
            this.lblGridTitle.TabIndex = 0;
            this.lblGridTitle.Text = "Current Order";
            // 
            // statsPanel
            // 
            this.statsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.statsPanel.Controls.Add(this.checkoutbtn);
            this.statsPanel.Controls.Add(this.clearcartbtn);
            this.statsPanel.Controls.Add(this.cardTotal);
            this.statsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.statsPanel.Location = new System.Drawing.Point(0, 72);
            this.statsPanel.Name = "statsPanel";
            this.statsPanel.Padding = new System.Windows.Forms.Padding(24, 16, 24, 0);
            this.statsPanel.Size = new System.Drawing.Size(900, 96);
            this.statsPanel.TabIndex = 1;
            // 
            // checkoutbtn
            // 
            this.checkoutbtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkoutbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.checkoutbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkoutbtn.FlatAppearance.BorderSize = 0;
            this.checkoutbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkoutbtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.checkoutbtn.ForeColor = System.Drawing.Color.White;
            this.checkoutbtn.Location = new System.Drawing.Point(720, 28);
            this.checkoutbtn.Name = "checkoutbtn";
            this.checkoutbtn.Size = new System.Drawing.Size(156, 40);
            this.checkoutbtn.TabIndex = 2;
            this.checkoutbtn.Text = "Generate Checkout";
            this.checkoutbtn.UseVisualStyleBackColor = false;
            this.checkoutbtn.Click += new System.EventHandler(this.checkoutbtn_Click);
            // 
            // clearcartbtn
            // 
            this.clearcartbtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clearcartbtn.BackColor = System.Drawing.Color.White;
            this.clearcartbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clearcartbtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.clearcartbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearcartbtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.clearcartbtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.clearcartbtn.Location = new System.Drawing.Point(580, 28);
            this.clearcartbtn.Name = "clearcartbtn";
            this.clearcartbtn.Size = new System.Drawing.Size(130, 40);
            this.clearcartbtn.TabIndex = 1;
            this.clearcartbtn.Text = "Clear Cart";
            this.clearcartbtn.UseVisualStyleBackColor = false;
            this.clearcartbtn.Click += new System.EventHandler(this.clearcartbtn_Click);
            // 
            // cardTotal
            // 
            this.cardTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.cardTotal.Controls.Add(this.grandtotallbl);
            this.cardTotal.Controls.Add(this.lblTotalTitle);
            this.cardTotal.Location = new System.Drawing.Point(24, 16);
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.Size = new System.Drawing.Size(300, 64);
            this.cardTotal.TabIndex = 0;
            // 
            // grandtotallbl
            // 
            this.grandtotallbl.AutoSize = true;
            this.grandtotallbl.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.grandtotallbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.grandtotallbl.Location = new System.Drawing.Point(16, 8);
            this.grandtotallbl.Name = "grandtotallbl";
            this.grandtotallbl.Size = new System.Drawing.Size(142, 30);
            this.grandtotallbl.TabIndex = 0;
            this.grandtotallbl.Text = "Total Rs: 0.00";
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblTotalTitle.Location = new System.Drawing.Point(17, 38);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(111, 13);
            this.lblTotalTitle.TabIndex = 1;
            this.lblTotalTitle.Text = "TOTAL AMOUNT DUE";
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
            this.topBar.Paint += new System.Windows.Forms.PaintEventHandler(this.topBar_Paint);
            // 
            // lblPageSub
            // 
            this.lblPageSub.AutoSize = true;
            this.lblPageSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPageSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPageSub.Location = new System.Drawing.Point(30, 40);
            this.lblPageSub.Name = "lblPageSub";
            this.lblPageSub.Size = new System.Drawing.Size(282, 15);
            this.lblPageSub.TabIndex = 1;
            this.lblPageSub.Text = "Process customer orders and generate QR payments";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageTitle.Location = new System.Drawing.Point(28, 14);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(140, 25);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Checkout & Cart";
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
            this.formCard.Controls.Add(this.qrbox);
            this.formCard.Controls.Add(this.lblQRTitle);
            this.formCard.Controls.Add(this.btnDivider2);
            this.formCard.Controls.Add(this.txtBarcode);
            this.formCard.Controls.Add(this.lblScan);
            this.formCard.Controls.Add(this.btnDivider1);
            this.formCard.Controls.Add(this.cartbtn);
            this.formCard.Controls.Add(this.qtynud);
            this.formCard.Controls.Add(this.lblQty);
            this.formCard.Controls.Add(this.productcb);
            this.formCard.Controls.Add(this.lblProduct);
            this.formCard.Controls.Add(this.lblFormTitle);
            this.formCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formCard.Location = new System.Drawing.Point(0, 72);
            this.formCard.Name = "formCard";
            this.formCard.Size = new System.Drawing.Size(300, 648);
            this.formCard.TabIndex = 1;
            // 
            // qrbox
            // 
            this.qrbox.BackColor = System.Drawing.Color.White;
            this.qrbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.qrbox.Location = new System.Drawing.Point(50, 350);
            this.qrbox.Name = "qrbox";
            this.qrbox.Size = new System.Drawing.Size(200, 200);
            this.qrbox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.qrbox.TabIndex = 11;
            this.qrbox.TabStop = false;
            // 
            // lblQRTitle
            // 
            this.lblQRTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblQRTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.lblQRTitle.Location = new System.Drawing.Point(20, 325);
            this.lblQRTitle.Name = "lblQRTitle";
            this.lblQRTitle.Size = new System.Drawing.Size(260, 18);
            this.lblQRTitle.TabIndex = 10;
            this.lblQRTitle.Text = "PAYMENT QR CODE";
            this.lblQRTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDivider2
            // 
            this.btnDivider2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnDivider2.Location = new System.Drawing.Point(20, 320);
            this.btnDivider2.Name = "btnDivider2";
            this.btnDivider2.Size = new System.Drawing.Size(260, 1);
            this.btnDivider2.TabIndex = 9;
            // 
            // txtBarcode
            // 
            this.txtBarcode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            this.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBarcode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.txtBarcode.Location = new System.Drawing.Point(20, 271);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(260, 24);
            this.txtBarcode.TabIndex = 8;
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
            // 
            // lblScan
            // 
            this.lblScan.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblScan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.lblScan.Location = new System.Drawing.Point(20, 251);
            this.lblScan.Name = "lblScan";
            this.lblScan.Size = new System.Drawing.Size(260, 18);
            this.lblScan.TabIndex = 7;
            this.lblScan.Text = "SCAN BARCODE (Press Enter)";
            // 
            // btnDivider1
            // 
            this.btnDivider1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnDivider1.Location = new System.Drawing.Point(20, 234);
            this.btnDivider1.Name = "btnDivider1";
            this.btnDivider1.Size = new System.Drawing.Size(260, 1);
            this.btnDivider1.TabIndex = 6;
            // 
            // cartbtn
            // 
            this.cartbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(52)))));
            this.cartbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cartbtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(90)))));
            this.cartbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cartbtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cartbtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(220)))));
            this.cartbtn.Location = new System.Drawing.Point(20, 176);
            this.cartbtn.Name = "cartbtn";
            this.cartbtn.Size = new System.Drawing.Size(260, 36);
            this.cartbtn.TabIndex = 5;
            this.cartbtn.Text = "🛒  Add To Cart";
            this.cartbtn.UseVisualStyleBackColor = false;
            this.cartbtn.Click += new System.EventHandler(this.cartbtn_Click);
            // 
            // qtynud
            // 
            this.qtynud.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            this.qtynud.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.qtynud.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.qtynud.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.qtynud.Location = new System.Drawing.Point(20, 132);
            this.qtynud.Name = "qtynud";
            this.qtynud.Size = new System.Drawing.Size(260, 24);
            this.qtynud.TabIndex = 4;
            this.qtynud.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblQty
            // 
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.lblQty.Location = new System.Drawing.Point(20, 112);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(260, 18);
            this.lblQty.TabIndex = 3;
            this.lblQty.Text = "QUANTITY";
            // 
            // productcb
            // 
            this.productcb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            this.productcb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.productcb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.productcb.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.productcb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.productcb.Location = new System.Drawing.Point(20, 68);
            this.productcb.Name = "productcb";
            this.productcb.Size = new System.Drawing.Size(260, 25);
            this.productcb.TabIndex = 2;
            this.productcb.SelectedIndexChanged += new System.EventHandler(this.productcb_SelectedIndexChanged);
            // 
            // lblProduct
            // 
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.lblProduct.Location = new System.Drawing.Point(20, 48);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(260, 18);
            this.lblProduct.TabIndex = 1;
            this.lblProduct.Text = "SELECT PRODUCT";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.lblFormTitle.Location = new System.Drawing.Point(20, 16);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(260, 24);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Manual Entry";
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
            // lblAppSub
            // 
            this.lblAppSub.AutoSize = true;
            this.lblAppSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAppSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(160)))));
            this.lblAppSub.Location = new System.Drawing.Point(85, 40);
            this.lblAppSub.Name = "lblAppSub";
            this.lblAppSub.Size = new System.Drawing.Size(28, 13);
            this.lblAppSub.TabIndex = 4;
            this.lblAppSub.Text = "POS";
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
            // SalesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.mainPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "SalesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "myECom — Point of Sale";
            this.Load += new System.EventHandler(this.SalesForm_Load);
            this.mainPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cartdgv)).EndInit();
            this.gridHeader.ResumeLayout(false);
            this.gridHeader.PerformLayout();
            this.statsPanel.ResumeLayout(false);
            this.cardTotal.ResumeLayout(false);
            this.cardTotal.PerformLayout();
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.sidePanel.ResumeLayout(false);
            this.formCard.ResumeLayout(false);
            this.formCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.qrbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qtynud)).EndInit();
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
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox productcb;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown qtynud;
        private System.Windows.Forms.Button cartbtn;
        private System.Windows.Forms.Panel btnDivider1;
        private System.Windows.Forms.Label lblScan;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Panel btnDivider2;
        private System.Windows.Forms.Label lblQRTitle;
        private System.Windows.Forms.PictureBox qrbox;
        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSub;
        private System.Windows.Forms.Panel statsPanel;
        private System.Windows.Forms.Panel cardTotal;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label grandtotallbl;
        private System.Windows.Forms.Button clearcartbtn;
        private System.Windows.Forms.Button checkoutbtn;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.Panel gridHeader;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.DataGridView cartdgv;

        // DataGridView Columns
        private System.Windows.Forms.DataGridViewTextBoxColumn colID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppSub;
    }
}