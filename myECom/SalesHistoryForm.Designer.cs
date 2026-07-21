namespace myECom
{
    partial class SalesHistoryForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesHistoryForm));
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.contentWrapper = new System.Windows.Forms.Panel();
            this.detailsCard = new System.Windows.Forms.Panel();
            this.dgvdetails = new System.Windows.Forms.DataGridView();
            this.detailsHeader = new System.Windows.Forms.Panel();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.historyCard = new System.Windows.Forms.Panel();
            this.historyHeader = new System.Windows.Forms.Panel();
            this.lblHistoryTitle = new System.Windows.Forms.Label();
            this.dgvsaleshistory = new System.Windows.Forms.DataGridView();
            this.topBar = new System.Windows.Forms.Panel();
            this.lblPageSub = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.sidePanel = new System.Windows.Forms.Panel();
            this.formCard = new System.Windows.Forms.Panel();
            this.refreshbtn = new System.Windows.Forms.Button();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.sideHeader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblAppSub = new System.Windows.Forms.Label();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.contentWrapper.SuspendLayout();
            this.detailsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdetails)).BeginInit();
            this.detailsHeader.SuspendLayout();
            this.historyCard.SuspendLayout();
            this.historyHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsaleshistory)).BeginInit();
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
            this.mainPanel.Size = new System.Drawing.Size(1200, 720);
            this.mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.contentPanel.Controls.Add(this.contentWrapper);
            this.contentPanel.Controls.Add(this.topBar);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(280, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(920, 720);
            this.contentPanel.TabIndex = 1;
            // 
            // contentWrapper
            // 
            this.contentWrapper.Controls.Add(this.detailsCard);
            this.contentWrapper.Controls.Add(this.historyCard);
            this.contentWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentWrapper.Location = new System.Drawing.Point(0, 72);
            this.contentWrapper.Name = "contentWrapper";
            this.contentWrapper.Padding = new System.Windows.Forms.Padding(24);
            this.contentWrapper.Size = new System.Drawing.Size(920, 648);
            this.contentWrapper.TabIndex = 1;
            // 
            // detailsCard
            // 
            this.detailsCard.BackColor = System.Drawing.Color.White;
            this.detailsCard.Controls.Add(this.dgvdetails);
            this.detailsCard.Controls.Add(this.detailsHeader);
            this.detailsCard.Location = new System.Drawing.Point(24, 302);
            this.detailsCard.Name = "detailsCard";
            this.detailsCard.Size = new System.Drawing.Size(872, 246);
            this.detailsCard.TabIndex = 2;
            // 
            // dgvdetails
            // 
            this.dgvdetails.AllowUserToAddRows = false;
            this.dgvdetails.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvdetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvdetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvdetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvdetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvdetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvdetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvdetails.ColumnHeadersHeight = 40;
            this.dgvdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvdetails.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvdetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvdetails.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.dgvdetails.Location = new System.Drawing.Point(0, 52);
            this.dgvdetails.MultiSelect = false;
            this.dgvdetails.Name = "dgvdetails";
            this.dgvdetails.ReadOnly = true;
            this.dgvdetails.RowHeadersVisible = false;
            this.dgvdetails.RowTemplate.Height = 40;
            this.dgvdetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvdetails.Size = new System.Drawing.Size(872, 194);
            this.dgvdetails.TabIndex = 1;
            // 
            // detailsHeader
            // 
            this.detailsHeader.BackColor = System.Drawing.Color.White;
            this.detailsHeader.Controls.Add(this.lblDetailsTitle);
            this.detailsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.detailsHeader.Location = new System.Drawing.Point(0, 0);
            this.detailsHeader.Name = "detailsHeader";
            this.detailsHeader.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.detailsHeader.Size = new System.Drawing.Size(872, 52);
            this.detailsHeader.TabIndex = 0;
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblDetailsTitle.Location = new System.Drawing.Point(16, 16);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(128, 19);
            this.lblDetailsTitle.TabIndex = 0;
            this.lblDetailsTitle.Text = "Transaction Details";
            // 
            // historyCard
            // 
            this.historyCard.BackColor = System.Drawing.Color.White;
            this.historyCard.Controls.Add(this.historyHeader);
            this.historyCard.Controls.Add(this.dgvsaleshistory);
            this.historyCard.Location = new System.Drawing.Point(24, 18);
            this.historyCard.Name = "historyCard";
            this.historyCard.Size = new System.Drawing.Size(872, 265);
            this.historyCard.TabIndex = 0;
            // 
            // historyHeader
            // 
            this.historyHeader.BackColor = System.Drawing.Color.White;
            this.historyHeader.Controls.Add(this.lblHistoryTitle);
            this.historyHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.historyHeader.Location = new System.Drawing.Point(0, 0);
            this.historyHeader.Name = "historyHeader";
            this.historyHeader.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.historyHeader.Size = new System.Drawing.Size(872, 52);
            this.historyHeader.TabIndex = 0;
            // 
            // lblHistoryTitle
            // 
            this.lblHistoryTitle.AutoSize = true;
            this.lblHistoryTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblHistoryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblHistoryTitle.Location = new System.Drawing.Point(16, 16);
            this.lblHistoryTitle.Name = "lblHistoryTitle";
            this.lblHistoryTitle.Size = new System.Drawing.Size(134, 19);
            this.lblHistoryTitle.TabIndex = 0;
            this.lblHistoryTitle.Text = "Recent Transactions";
            // 
            // dgvsaleshistory
            // 
            this.dgvsaleshistory.AllowUserToAddRows = false;
            this.dgvsaleshistory.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvsaleshistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvsaleshistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvsaleshistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvsaleshistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvsaleshistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvsaleshistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvsaleshistory.ColumnHeadersHeight = 40;
            this.dgvsaleshistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvsaleshistory.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvsaleshistory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.dgvsaleshistory.Location = new System.Drawing.Point(-2, 54);
            this.dgvsaleshistory.MultiSelect = false;
            this.dgvsaleshistory.Name = "dgvsaleshistory";
            this.dgvsaleshistory.ReadOnly = true;
            this.dgvsaleshistory.RowHeadersVisible = false;
            this.dgvsaleshistory.RowTemplate.Height = 40;
            this.dgvsaleshistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvsaleshistory.Size = new System.Drawing.Size(872, 213);
            this.dgvsaleshistory.TabIndex = 1;
            this.dgvsaleshistory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvsaleshistory_CellClick);
            this.dgvsaleshistory.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvsaleshistory_CellContentClick);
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
            this.lblPageSub.Size = new System.Drawing.Size(255, 15);
            this.lblPageSub.TabIndex = 1;
            this.lblPageSub.Text = "View past transactions and detailed order items";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageTitle.Location = new System.Drawing.Point(28, 14);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(127, 25);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Sales Records";
            // 
            // sidePanel
            // 
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.sidePanel.Controls.Add(this.formCard);
            this.sidePanel.Controls.Add(this.sideHeader);
            this.sidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidePanel.Location = new System.Drawing.Point(0, 0);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new System.Drawing.Size(280, 720);
            this.sidePanel.TabIndex = 0;
            // 
            // formCard
            // 
            this.formCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.formCard.Controls.Add(this.refreshbtn);
            this.formCard.Controls.Add(this.lblInstructions);
            this.formCard.Controls.Add(this.lblFormTitle);
            this.formCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formCard.Location = new System.Drawing.Point(0, 72);
            this.formCard.Name = "formCard";
            this.formCard.Size = new System.Drawing.Size(280, 648);
            this.formCard.TabIndex = 1;
            // 
            // refreshbtn
            // 
            this.refreshbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.refreshbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.refreshbtn.FlatAppearance.BorderSize = 0;
            this.refreshbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refreshbtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.refreshbtn.ForeColor = System.Drawing.Color.White;
            this.refreshbtn.Location = new System.Drawing.Point(20, 105);
            this.refreshbtn.Name = "refreshbtn";
            this.refreshbtn.Size = new System.Drawing.Size(240, 40);
            this.refreshbtn.TabIndex = 2;
            this.refreshbtn.Text = "↻  Refresh Data";
            this.refreshbtn.UseVisualStyleBackColor = false;
            this.refreshbtn.Click += new System.EventHandler(this.refreshbtn_Click);
            // 
            // lblInstructions
            // 
            this.lblInstructions.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInstructions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.lblInstructions.Location = new System.Drawing.Point(20, 50);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(240, 45);
            this.lblInstructions.TabIndex = 1;
            this.lblInstructions.Text = "Select a transaction from the top list to view its purchased items below.";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.lblFormTitle.Location = new System.Drawing.Point(20, 20);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(240, 24);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Actions";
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
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(75, 75);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // lblAppSub
            // 
            this.lblAppSub.AutoSize = true;
            this.lblAppSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAppSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(160)))));
            this.lblAppSub.Location = new System.Drawing.Point(85, 40);
            this.lblAppSub.Name = "lblAppSub";
            this.lblAppSub.Size = new System.Drawing.Size(72, 13);
            this.lblAppSub.TabIndex = 1;
            this.lblAppSub.Text = "Sales History";
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(80, 15);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(84, 25);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "myECom";
            // 
            // SalesHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.mainPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "SalesHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "myECom — Sales History";
            this.Load += new System.EventHandler(this.SalesHistoryForm_Load);
            this.mainPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.contentWrapper.ResumeLayout(false);
            this.detailsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvdetails)).EndInit();
            this.detailsHeader.ResumeLayout(false);
            this.detailsHeader.PerformLayout();
            this.historyCard.ResumeLayout(false);
            this.historyHeader.ResumeLayout(false);
            this.historyHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsaleshistory)).EndInit();
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.sidePanel.ResumeLayout(false);
            this.formCard.ResumeLayout(false);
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
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.Button refreshbtn;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSub;
        private System.Windows.Forms.Panel contentWrapper;
        private System.Windows.Forms.Panel historyCard;
        private System.Windows.Forms.Panel historyHeader;
        private System.Windows.Forms.Label lblHistoryTitle;
        private System.Windows.Forms.DataGridView dgvsaleshistory;
        private System.Windows.Forms.Panel detailsCard;
        private System.Windows.Forms.Panel detailsHeader;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.DataGridView dgvdetails;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppSub;
    }
}