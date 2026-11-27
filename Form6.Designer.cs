
namespace LoginApp
{
    partial class Form6
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.sidebar = new System.Windows.Forms.Panel();
            this.lblSystemName = new System.Windows.Forms.Label();
            this.lblSidebarSubtitle = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnStudents = new System.Windows.Forms.Button();
            this.btnStaff = new System.Windows.Forms.Button();
            this.btnEquipment = new System.Windows.Forms.Button();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.grpRecords = new System.Windows.Forms.GroupBox();
            this.lblSearchRecords = new System.Windows.Forms.Label();
            this.txtSearchRecords = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvBorrowRecords = new System.Windows.Forms.DataGridView();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabBorrow = new System.Windows.Forms.TabPage();
            this.grpBorrowDetails = new System.Windows.Forms.GroupBox();
            this.lblBorrowID = new System.Windows.Forms.Label();
            this.txtBorrowID = new System.Windows.Forms.TextBox();
            this.lblStudentID = new System.Windows.Forms.Label();
            this.txtStudentID = new System.Windows.Forms.TextBox();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.lblEquipmentID = new System.Windows.Forms.Label();
            this.txtEquipmentID = new System.Windows.Forms.TextBox();
            this.lblEquipmentName = new System.Windows.Forms.Label();
            this.txtEquipmentName = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblBorrowDate = new System.Windows.Forms.Label();
            this.dtpBorrowDate = new System.Windows.Forms.DateTimePicker();
            this.lblReturnDate = new System.Windows.Forms.Label();
            this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
            this.btnBorrowEquipment = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.tabReturn = new System.Windows.Forms.TabPage();
            this.grpReturnDetails = new System.Windows.Forms.GroupBox();
            this.lblReturnBorrowID = new System.Windows.Forms.Label();
            this.txtReturnBorrowID = new System.Windows.Forms.TextBox();
            this.lblReturnStudent = new System.Windows.Forms.Label();
            this.txtReturnStudent = new System.Windows.Forms.TextBox();
            this.lblReturnEquipment = new System.Windows.Forms.Label();
            this.txtReturnEquipment = new System.Windows.Forms.TextBox();
            this.lblBorrowedQuantity = new System.Windows.Forms.Label();
            this.txtBorrowedQuantity = new System.Windows.Forms.TextBox();
            this.lblAlreadyReturned = new System.Windows.Forms.Label();
            this.txtAlreadyReturned = new System.Windows.Forms.TextBox();
            this.lblRemainingQuantity = new System.Windows.Forms.Label();
            this.txtRemainingQuantity = new System.Windows.Forms.TextBox();
            this.lblQuantityReturning = new System.Windows.Forms.Label();
            this.txtQuantityReturning = new System.Windows.Forms.TextBox();
            this.lblCondition = new System.Windows.Forms.Label();
            this.cmbCondition = new System.Windows.Forms.ComboBox();
            this.lblActualReturnDate = new System.Windows.Forms.Label();
            this.dtpActualReturnDate = new System.Windows.Forms.DateTimePicker();
            this.lblReturnRemarks = new System.Windows.Forms.Label();
            this.txtReturnRemarks = new System.Windows.Forms.TextBox();
            this.btnProcessReturn = new System.Windows.Forms.Button();
            this.btnClearReturn = new System.Windows.Forms.Button();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnUserMng = new System.Windows.Forms.Button();
            this.sidebar.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.grpRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrowRecords)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabBorrow.SuspendLayout();
            this.grpBorrowDetails.SuspendLayout();
            this.tabReturn.SuspendLayout();
            this.grpReturnDetails.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(65)))));
            this.sidebar.Controls.Add(this.btnUserMng);
            this.sidebar.Controls.Add(this.lblSystemName);
            this.sidebar.Controls.Add(this.lblSidebarSubtitle);
            this.sidebar.Controls.Add(this.btnDashboard);
            this.sidebar.Controls.Add(this.btnStudents);
            this.sidebar.Controls.Add(this.btnStaff);
            this.sidebar.Controls.Add(this.btnEquipment);
            this.sidebar.Controls.Add(this.btnBorrow);
            this.sidebar.Controls.Add(this.button1);
            this.sidebar.Controls.Add(this.button2);
            this.sidebar.Controls.Add(this.btnLogout);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(225, 800);
            this.sidebar.TabIndex = 1;
            // 
            // lblSystemName
            // 
            this.lblSystemName.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblSystemName.ForeColor = System.Drawing.Color.White;
            this.lblSystemName.Location = new System.Drawing.Point(20, 20);
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.Size = new System.Drawing.Size(180, 45);
            this.lblSystemName.TabIndex = 0;
            this.lblSystemName.Text = "LEBS";
            // 
            // lblSidebarSubtitle
            // 
            this.lblSidebarSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblSidebarSubtitle.ForeColor = System.Drawing.Color.Silver;
            this.lblSidebarSubtitle.Location = new System.Drawing.Point(23, 65);
            this.lblSidebarSubtitle.Name = "lblSidebarSubtitle";
            this.lblSidebarSubtitle.Size = new System.Drawing.Size(190, 25);
            this.lblSidebarSubtitle.TabIndex = 1;
            this.lblSidebarSubtitle.Text = "LABORATORY MANAGEMENT";
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(65)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(10, 125);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(195, 43);
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Text = "▦   Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnStudents
            // 
            this.btnStudents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(65)))));
            this.btnStudents.FlatAppearance.BorderSize = 0;
            this.btnStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStudents.ForeColor = System.Drawing.Color.White;
            this.btnStudents.Location = new System.Drawing.Point(10, 174);
            this.btnStudents.Name = "btnStudents";
            this.btnStudents.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnStudents.Size = new System.Drawing.Size(195, 43);
            this.btnStudents.TabIndex = 3;
            this.btnStudents.Text = "♙   Students";
            this.btnStudents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStudents.UseVisualStyleBackColor = false;
            this.btnStudents.Click += new System.EventHandler(this.btnStudents_Click);
            // 
            // btnStaff
            // 
            this.btnStaff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(65)))));
            this.btnStaff.FlatAppearance.BorderSize = 0;
            this.btnStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStaff.ForeColor = System.Drawing.Color.White;
            this.btnStaff.Location = new System.Drawing.Point(10, 223);
            this.btnStaff.Name = "btnStaff";
            this.btnStaff.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnStaff.Size = new System.Drawing.Size(195, 43);
            this.btnStaff.TabIndex = 4;
            this.btnStaff.Text = "♙   Staff";
            this.btnStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStaff.UseVisualStyleBackColor = false;
            this.btnStaff.Click += new System.EventHandler(this.btnStaff_Click);
            // 
            // btnEquipment
            // 
            this.btnEquipment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(65)))));
            this.btnEquipment.FlatAppearance.BorderSize = 0;
            this.btnEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEquipment.ForeColor = System.Drawing.Color.White;
            this.btnEquipment.Location = new System.Drawing.Point(10, 272);
            this.btnEquipment.Name = "btnEquipment";
            this.btnEquipment.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnEquipment.Size = new System.Drawing.Size(195, 43);
            this.btnEquipment.TabIndex = 5;
            this.btnEquipment.Text = "▣   Equipment";
            this.btnEquipment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEquipment.UseVisualStyleBackColor = false;
            this.btnEquipment.Click += new System.EventHandler(this.btnEquipment_Click);
            // 
            // btnBorrow
            // 
            this.btnBorrow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(67)))), ((int)(((byte)(105)))));
            this.btnBorrow.FlatAppearance.BorderSize = 0;
            this.btnBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrow.ForeColor = System.Drawing.Color.White;
            this.btnBorrow.Location = new System.Drawing.Point(10, 321);
            this.btnBorrow.Name = "btnBorrow";
            this.btnBorrow.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnBorrow.Size = new System.Drawing.Size(195, 43);
            this.btnBorrow.TabIndex = 6;
            this.btnBorrow.Text = "↗   Borrow & Return";
            this.btnBorrow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrow.UseVisualStyleBackColor = false;
            this.btnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(65)))));
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(10, 370);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.button1.Size = new System.Drawing.Size(195, 43);
            this.button1.TabIndex = 7;
            this.button1.Text = "▤   Reports";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(65)))));
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(10, 468);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.button2.Size = new System.Drawing.Size(195, 43);
            this.button2.TabIndex = 8;
            this.button2.Text = "⚙   Settings";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(65)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(10, 710);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(195, 43);
            this.btnLogout.TabIndex = 9;
            this.btnLogout.Text = "⇥   Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.mainPanel.Controls.Add(this.contentPanel);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(225, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1100, 800);
            this.mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            this.contentPanel.AutoScroll = true;
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.contentPanel.Controls.Add(this.grpRecords);
            this.contentPanel.Controls.Add(this.tabControl);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 80);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(20);
            this.contentPanel.Size = new System.Drawing.Size(1100, 720);
            this.contentPanel.TabIndex = 0;
            // 
            // grpRecords
            // 
            this.grpRecords.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpRecords.Controls.Add(this.lblSearchRecords);
            this.grpRecords.Controls.Add(this.txtSearchRecords);
            this.grpRecords.Controls.Add(this.btnRefresh);
            this.grpRecords.Controls.Add(this.dgvBorrowRecords);
            this.grpRecords.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpRecords.Location = new System.Drawing.Point(20, 380);
            this.grpRecords.Name = "grpRecords";
            this.grpRecords.Size = new System.Drawing.Size(1960, 360);
            this.grpRecords.TabIndex = 0;
            this.grpRecords.TabStop = false;
            this.grpRecords.Text = "Borrowing and Return Records";
            // 
            // lblSearchRecords
            // 
            this.lblSearchRecords.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearchRecords.Location = new System.Drawing.Point(20, 30);
            this.lblSearchRecords.Name = "lblSearchRecords";
            this.lblSearchRecords.Size = new System.Drawing.Size(110, 23);
            this.lblSearchRecords.TabIndex = 0;
            this.lblSearchRecords.Text = "Search Records:";
            // 
            // txtSearchRecords
            // 
            this.txtSearchRecords.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchRecords.Location = new System.Drawing.Point(130, 27);
            this.txtSearchRecords.Name = "txtSearchRecords";
            this.txtSearchRecords.Size = new System.Drawing.Size(300, 23);
            this.txtSearchRecords.TabIndex = 1;
            this.txtSearchRecords.TextChanged += new System.EventHandler(this.txtSearchRecords_TextChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(445, 25);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(85, 28);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvBorrowRecords
            // 
            this.dgvBorrowRecords.AllowUserToAddRows = false;
            this.dgvBorrowRecords.AllowUserToDeleteRows = false;
            this.dgvBorrowRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBorrowRecords.BackgroundColor = System.Drawing.Color.White;
            this.dgvBorrowRecords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBorrowRecords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBorrowRecords.ColumnHeadersHeight = 38;
            this.dgvBorrowRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBorrowRecords.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvBorrowRecords.EnableHeadersVisualStyles = false;
            this.dgvBorrowRecords.Location = new System.Drawing.Point(20, 65);
            this.dgvBorrowRecords.MultiSelect = false;
            this.dgvBorrowRecords.Name = "dgvBorrowRecords";
            this.dgvBorrowRecords.ReadOnly = true;
            this.dgvBorrowRecords.RowHeadersVisible = false;
            this.dgvBorrowRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBorrowRecords.Size = new System.Drawing.Size(1020, 270);
            this.dgvBorrowRecords.TabIndex = 3;
            this.dgvBorrowRecords.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBorrowRecords_CellClick);
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabBorrow);
            this.tabControl.Controls.Add(this.tabReturn);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControl.Location = new System.Drawing.Point(20, 20);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1043, 345);
            this.tabControl.TabIndex = 1;
            // 
            // tabBorrow
            // 
            this.tabBorrow.Controls.Add(this.grpBorrowDetails);
            this.tabBorrow.Location = new System.Drawing.Point(4, 24);
            this.tabBorrow.Name = "tabBorrow";
            this.tabBorrow.Padding = new System.Windows.Forms.Padding(12);
            this.tabBorrow.Size = new System.Drawing.Size(1035, 317);
            this.tabBorrow.TabIndex = 0;
            this.tabBorrow.Text = "Borrow Equipment";
            // 
            // grpBorrowDetails
            // 
            this.grpBorrowDetails.Controls.Add(this.lblBorrowID);
            this.grpBorrowDetails.Controls.Add(this.txtBorrowID);
            this.grpBorrowDetails.Controls.Add(this.lblStudentID);
            this.grpBorrowDetails.Controls.Add(this.txtStudentID);
            this.grpBorrowDetails.Controls.Add(this.lblStudentName);
            this.grpBorrowDetails.Controls.Add(this.txtStudentName);
            this.grpBorrowDetails.Controls.Add(this.lblEquipmentID);
            this.grpBorrowDetails.Controls.Add(this.txtEquipmentID);
            this.grpBorrowDetails.Controls.Add(this.lblEquipmentName);
            this.grpBorrowDetails.Controls.Add(this.txtEquipmentName);
            this.grpBorrowDetails.Controls.Add(this.lblQuantity);
            this.grpBorrowDetails.Controls.Add(this.txtQuantity);
            this.grpBorrowDetails.Controls.Add(this.lblBorrowDate);
            this.grpBorrowDetails.Controls.Add(this.dtpBorrowDate);
            this.grpBorrowDetails.Controls.Add(this.lblReturnDate);
            this.grpBorrowDetails.Controls.Add(this.dtpReturnDate);
            this.grpBorrowDetails.Controls.Add(this.btnBorrowEquipment);
            this.grpBorrowDetails.Controls.Add(this.btnUpdate);
            this.grpBorrowDetails.Controls.Add(this.btnCancel);
            this.grpBorrowDetails.Controls.Add(this.btnClear);
            this.grpBorrowDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpBorrowDetails.Location = new System.Drawing.Point(15, 15);
            this.grpBorrowDetails.Name = "grpBorrowDetails";
            this.grpBorrowDetails.Size = new System.Drawing.Size(1000, 265);
            this.grpBorrowDetails.TabIndex = 0;
            this.grpBorrowDetails.TabStop = false;
            this.grpBorrowDetails.Text = "Borrowing Information";
            // 
            // lblBorrowID
            // 
            this.lblBorrowID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBorrowID.Location = new System.Drawing.Point(25, 35);
            this.lblBorrowID.Name = "lblBorrowID";
            this.lblBorrowID.Size = new System.Drawing.Size(130, 20);
            this.lblBorrowID.TabIndex = 0;
            this.lblBorrowID.Text = "Borrow ID";
            // 
            // txtBorrowID
            // 
            this.txtBorrowID.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtBorrowID.Location = new System.Drawing.Point(25, 58);
            this.txtBorrowID.Name = "txtBorrowID";
            this.txtBorrowID.ReadOnly = true;
            this.txtBorrowID.Size = new System.Drawing.Size(200, 25);
            this.txtBorrowID.TabIndex = 1;
            this.txtBorrowID.Text = "Auto-generated";
            // 
            // lblStudentID
            // 
            this.lblStudentID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStudentID.Location = new System.Drawing.Point(260, 35);
            this.lblStudentID.Name = "lblStudentID";
            this.lblStudentID.Size = new System.Drawing.Size(200, 20);
            this.lblStudentID.TabIndex = 2;
            this.lblStudentID.Text = "Student Number";
            // 
            // txtStudentID
            // 
            this.txtStudentID.Location = new System.Drawing.Point(260, 58);
            this.txtStudentID.Name = "txtStudentID";
            this.txtStudentID.Size = new System.Drawing.Size(280, 25);
            this.txtStudentID.TabIndex = 3;
            // 
            // lblStudentName
            // 
            this.lblStudentName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStudentName.Location = new System.Drawing.Point(575, 35);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(200, 20);
            this.lblStudentName.TabIndex = 4;
            this.lblStudentName.Text = "Student Name";
            // 
            // txtStudentName
            // 
            this.txtStudentName.Location = new System.Drawing.Point(575, 58);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(280, 25);
            this.txtStudentName.TabIndex = 5;
            // 
            // lblEquipmentID
            // 
            this.lblEquipmentID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEquipmentID.Location = new System.Drawing.Point(25, 105);
            this.lblEquipmentID.Name = "lblEquipmentID";
            this.lblEquipmentID.Size = new System.Drawing.Size(200, 20);
            this.lblEquipmentID.TabIndex = 6;
            this.lblEquipmentID.Text = "Equipment Code";
            // 
            // txtEquipmentID
            // 
            this.txtEquipmentID.Location = new System.Drawing.Point(25, 128);
            this.txtEquipmentID.Name = "txtEquipmentID";
            this.txtEquipmentID.Size = new System.Drawing.Size(280, 25);
            this.txtEquipmentID.TabIndex = 7;
            // 
            // lblEquipmentName
            // 
            this.lblEquipmentName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEquipmentName.Location = new System.Drawing.Point(340, 105);
            this.lblEquipmentName.Name = "lblEquipmentName";
            this.lblEquipmentName.Size = new System.Drawing.Size(200, 20);
            this.lblEquipmentName.TabIndex = 8;
            this.lblEquipmentName.Text = "Equipment Name";
            // 
            // txtEquipmentName
            // 
            this.txtEquipmentName.Location = new System.Drawing.Point(340, 128);
            this.txtEquipmentName.Name = "txtEquipmentName";
            this.txtEquipmentName.Size = new System.Drawing.Size(280, 25);
            this.txtEquipmentName.TabIndex = 9;
            // 
            // lblQuantity
            // 
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblQuantity.Location = new System.Drawing.Point(655, 105);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(100, 20);
            this.lblQuantity.TabIndex = 10;
            this.lblQuantity.Text = "Quantity";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(655, 128);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(200, 25);
            this.txtQuantity.TabIndex = 11;
            // 
            // lblBorrowDate
            // 
            this.lblBorrowDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBorrowDate.Location = new System.Drawing.Point(25, 175);
            this.lblBorrowDate.Name = "lblBorrowDate";
            this.lblBorrowDate.Size = new System.Drawing.Size(150, 20);
            this.lblBorrowDate.TabIndex = 12;
            this.lblBorrowDate.Text = "Borrow Date";
            // 
            // dtpBorrowDate
            // 
            this.dtpBorrowDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBorrowDate.Location = new System.Drawing.Point(25, 198);
            this.dtpBorrowDate.Name = "dtpBorrowDate";
            this.dtpBorrowDate.Size = new System.Drawing.Size(200, 25);
            this.dtpBorrowDate.TabIndex = 13;
            // 
            // lblReturnDate
            // 
            this.lblReturnDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReturnDate.Location = new System.Drawing.Point(260, 175);
            this.lblReturnDate.Name = "lblReturnDate";
            this.lblReturnDate.Size = new System.Drawing.Size(200, 20);
            this.lblReturnDate.TabIndex = 14;
            this.lblReturnDate.Text = "Expected Return Date";
            // 
            // dtpReturnDate
            // 
            this.dtpReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReturnDate.Location = new System.Drawing.Point(260, 198);
            this.dtpReturnDate.Name = "dtpReturnDate";
            this.dtpReturnDate.Size = new System.Drawing.Size(280, 25);
            this.dtpReturnDate.TabIndex = 15;
            // 
            // btnBorrowEquipment
            // 
            this.btnBorrowEquipment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnBorrowEquipment.FlatAppearance.BorderSize = 0;
            this.btnBorrowEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrowEquipment.ForeColor = System.Drawing.Color.White;
            this.btnBorrowEquipment.Location = new System.Drawing.Point(575, 195);
            this.btnBorrowEquipment.Name = "btnBorrowEquipment";
            this.btnBorrowEquipment.Size = new System.Drawing.Size(135, 32);
            this.btnBorrowEquipment.TabIndex = 16;
            this.btnBorrowEquipment.Text = "Borrow Equipment";
            this.btnBorrowEquipment.UseVisualStyleBackColor = false;
            this.btnBorrowEquipment.Click += new System.EventHandler(this.btnBorrowEquipment_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(720, 195);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(85, 32);
            this.btnUpdate.TabIndex = 17;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(815, 195);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 32);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(900, 195);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 32);
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // tabReturn
            // 
            this.tabReturn.Controls.Add(this.grpReturnDetails);
            this.tabReturn.Location = new System.Drawing.Point(4, 24);
            this.tabReturn.Name = "tabReturn";
            this.tabReturn.Padding = new System.Windows.Forms.Padding(12);
            this.tabReturn.Size = new System.Drawing.Size(1052, 317);
            this.tabReturn.TabIndex = 1;
            this.tabReturn.Text = "Return Equipment";
            // 
            // grpReturnDetails
            // 
            this.grpReturnDetails.Controls.Add(this.lblReturnBorrowID);
            this.grpReturnDetails.Controls.Add(this.txtReturnBorrowID);
            this.grpReturnDetails.Controls.Add(this.lblReturnStudent);
            this.grpReturnDetails.Controls.Add(this.txtReturnStudent);
            this.grpReturnDetails.Controls.Add(this.lblReturnEquipment);
            this.grpReturnDetails.Controls.Add(this.txtReturnEquipment);
            this.grpReturnDetails.Controls.Add(this.lblBorrowedQuantity);
            this.grpReturnDetails.Controls.Add(this.txtBorrowedQuantity);
            this.grpReturnDetails.Controls.Add(this.lblAlreadyReturned);
            this.grpReturnDetails.Controls.Add(this.txtAlreadyReturned);
            this.grpReturnDetails.Controls.Add(this.lblRemainingQuantity);
            this.grpReturnDetails.Controls.Add(this.txtRemainingQuantity);
            this.grpReturnDetails.Controls.Add(this.lblQuantityReturning);
            this.grpReturnDetails.Controls.Add(this.txtQuantityReturning);
            this.grpReturnDetails.Controls.Add(this.lblCondition);
            this.grpReturnDetails.Controls.Add(this.cmbCondition);
            this.grpReturnDetails.Controls.Add(this.lblActualReturnDate);
            this.grpReturnDetails.Controls.Add(this.dtpActualReturnDate);
            this.grpReturnDetails.Controls.Add(this.lblReturnRemarks);
            this.grpReturnDetails.Controls.Add(this.txtReturnRemarks);
            this.grpReturnDetails.Controls.Add(this.btnProcessReturn);
            this.grpReturnDetails.Controls.Add(this.btnClearReturn);
            this.grpReturnDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpReturnDetails.Location = new System.Drawing.Point(15, 15);
            this.grpReturnDetails.Name = "grpReturnDetails";
            this.grpReturnDetails.Size = new System.Drawing.Size(1000, 220);
            this.grpReturnDetails.TabIndex = 0;
            this.grpReturnDetails.TabStop = false;
            this.grpReturnDetails.Text = "Return Information";
            // 
            // lblReturnBorrowID
            // 
            this.lblReturnBorrowID.Location = new System.Drawing.Point(20, 30);
            this.lblReturnBorrowID.Name = "lblReturnBorrowID";
            this.lblReturnBorrowID.Size = new System.Drawing.Size(150, 20);
            this.lblReturnBorrowID.TabIndex = 0;
            this.lblReturnBorrowID.Text = "Borrow ID";
            // 
            // txtReturnBorrowID
            // 
            this.txtReturnBorrowID.Location = new System.Drawing.Point(20, 53);
            this.txtReturnBorrowID.Name = "txtReturnBorrowID";
            this.txtReturnBorrowID.ReadOnly = true;
            this.txtReturnBorrowID.Size = new System.Drawing.Size(140, 25);
            this.txtReturnBorrowID.TabIndex = 1;
            // 
            // lblReturnStudent
            // 
            this.lblReturnStudent.Location = new System.Drawing.Point(180, 30);
            this.lblReturnStudent.Name = "lblReturnStudent";
            this.lblReturnStudent.Size = new System.Drawing.Size(200, 20);
            this.lblReturnStudent.TabIndex = 2;
            this.lblReturnStudent.Text = "Student";
            // 
            // txtReturnStudent
            // 
            this.txtReturnStudent.Location = new System.Drawing.Point(180, 53);
            this.txtReturnStudent.Name = "txtReturnStudent";
            this.txtReturnStudent.ReadOnly = true;
            this.txtReturnStudent.Size = new System.Drawing.Size(240, 25);
            this.txtReturnStudent.TabIndex = 3;
            // 
            // lblReturnEquipment
            // 
            this.lblReturnEquipment.Location = new System.Drawing.Point(440, 30);
            this.lblReturnEquipment.Name = "lblReturnEquipment";
            this.lblReturnEquipment.Size = new System.Drawing.Size(200, 20);
            this.lblReturnEquipment.TabIndex = 4;
            this.lblReturnEquipment.Text = "Equipment";
            // 
            // txtReturnEquipment
            // 
            this.txtReturnEquipment.Location = new System.Drawing.Point(440, 53);
            this.txtReturnEquipment.Name = "txtReturnEquipment";
            this.txtReturnEquipment.ReadOnly = true;
            this.txtReturnEquipment.Size = new System.Drawing.Size(250, 25);
            this.txtReturnEquipment.TabIndex = 5;
            // 
            // lblBorrowedQuantity
            // 
            this.lblBorrowedQuantity.Location = new System.Drawing.Point(710, 30);
            this.lblBorrowedQuantity.Name = "lblBorrowedQuantity";
            this.lblBorrowedQuantity.Size = new System.Drawing.Size(100, 20);
            this.lblBorrowedQuantity.TabIndex = 6;
            this.lblBorrowedQuantity.Text = "Borrowed Qty";
            // 
            // txtBorrowedQuantity
            // 
            this.txtBorrowedQuantity.Location = new System.Drawing.Point(710, 53);
            this.txtBorrowedQuantity.Name = "txtBorrowedQuantity";
            this.txtBorrowedQuantity.ReadOnly = true;
            this.txtBorrowedQuantity.Size = new System.Drawing.Size(100, 25);
            this.txtBorrowedQuantity.TabIndex = 7;
            // 
            // lblAlreadyReturned
            // 
            this.lblAlreadyReturned.Location = new System.Drawing.Point(20, 95);
            this.lblAlreadyReturned.Name = "lblAlreadyReturned";
            this.lblAlreadyReturned.Size = new System.Drawing.Size(140, 20);
            this.lblAlreadyReturned.TabIndex = 8;
            this.lblAlreadyReturned.Text = "Already Returned";
            // 
            // txtAlreadyReturned
            // 
            this.txtAlreadyReturned.Location = new System.Drawing.Point(20, 118);
            this.txtAlreadyReturned.Name = "txtAlreadyReturned";
            this.txtAlreadyReturned.ReadOnly = true;
            this.txtAlreadyReturned.Size = new System.Drawing.Size(140, 25);
            this.txtAlreadyReturned.TabIndex = 9;
            // 
            // lblRemainingQuantity
            // 
            this.lblRemainingQuantity.Location = new System.Drawing.Point(180, 95);
            this.lblRemainingQuantity.Name = "lblRemainingQuantity";
            this.lblRemainingQuantity.Size = new System.Drawing.Size(150, 20);
            this.lblRemainingQuantity.TabIndex = 10;
            this.lblRemainingQuantity.Text = "Remaining Qty";
            // 
            // txtRemainingQuantity
            // 
            this.txtRemainingQuantity.Location = new System.Drawing.Point(180, 118);
            this.txtRemainingQuantity.Name = "txtRemainingQuantity";
            this.txtRemainingQuantity.ReadOnly = true;
            this.txtRemainingQuantity.Size = new System.Drawing.Size(140, 25);
            this.txtRemainingQuantity.TabIndex = 11;
            // 
            // lblQuantityReturning
            // 
            this.lblQuantityReturning.Location = new System.Drawing.Point(340, 95);
            this.lblQuantityReturning.Name = "lblQuantityReturning";
            this.lblQuantityReturning.Size = new System.Drawing.Size(150, 20);
            this.lblQuantityReturning.TabIndex = 12;
            this.lblQuantityReturning.Text = "Quantity Returning";
            // 
            // txtQuantityReturning
            // 
            this.txtQuantityReturning.Location = new System.Drawing.Point(340, 118);
            this.txtQuantityReturning.Name = "txtQuantityReturning";
            this.txtQuantityReturning.Size = new System.Drawing.Size(140, 25);
            this.txtQuantityReturning.TabIndex = 13;
            // 
            // lblCondition
            // 
            this.lblCondition.Location = new System.Drawing.Point(500, 95);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(160, 20);
            this.lblCondition.TabIndex = 14;
            this.lblCondition.Text = "Condition on Return";
            // 
            // cmbCondition
            // 
            this.cmbCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCondition.Items.AddRange(new object[] {
            "Good",
            "Damaged"});
            this.cmbCondition.Location = new System.Drawing.Point(500, 118);
            this.cmbCondition.Name = "cmbCondition";
            this.cmbCondition.Size = new System.Drawing.Size(160, 25);
            this.cmbCondition.TabIndex = 15;
            // 
            // lblActualReturnDate
            // 
            this.lblActualReturnDate.Location = new System.Drawing.Point(680, 95);
            this.lblActualReturnDate.Name = "lblActualReturnDate";
            this.lblActualReturnDate.Size = new System.Drawing.Size(140, 20);
            this.lblActualReturnDate.TabIndex = 16;
            this.lblActualReturnDate.Text = "Return Date";
            // 
            // dtpActualReturnDate
            // 
            this.dtpActualReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpActualReturnDate.Location = new System.Drawing.Point(680, 118);
            this.dtpActualReturnDate.Name = "dtpActualReturnDate";
            this.dtpActualReturnDate.Size = new System.Drawing.Size(140, 25);
            this.dtpActualReturnDate.TabIndex = 17;
            // 
            // lblReturnRemarks
            // 
            this.lblReturnRemarks.Location = new System.Drawing.Point(20, 155);
            this.lblReturnRemarks.Name = "lblReturnRemarks";
            this.lblReturnRemarks.Size = new System.Drawing.Size(100, 20);
            this.lblReturnRemarks.TabIndex = 18;
            this.lblReturnRemarks.Text = "Remarks";
            // 
            // txtReturnRemarks
            // 
            this.txtReturnRemarks.Location = new System.Drawing.Point(20, 178);
            this.txtReturnRemarks.Name = "txtReturnRemarks";
            this.txtReturnRemarks.Size = new System.Drawing.Size(450, 25);
            this.txtReturnRemarks.TabIndex = 19;
            // 
            // btnProcessReturn
            // 
            this.btnProcessReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnProcessReturn.FlatAppearance.BorderSize = 0;
            this.btnProcessReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProcessReturn.ForeColor = System.Drawing.Color.White;
            this.btnProcessReturn.Location = new System.Drawing.Point(680, 172);
            this.btnProcessReturn.Name = "btnProcessReturn";
            this.btnProcessReturn.Size = new System.Drawing.Size(140, 32);
            this.btnProcessReturn.TabIndex = 20;
            this.btnProcessReturn.Text = "Process Return";
            this.btnProcessReturn.UseVisualStyleBackColor = false;
            this.btnProcessReturn.Click += new System.EventHandler(this.btnProcessReturn_Click);
            // 
            // btnClearReturn
            // 
            this.btnClearReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClearReturn.FlatAppearance.BorderSize = 0;
            this.btnClearReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearReturn.ForeColor = System.Drawing.Color.White;
            this.btnClearReturn.Location = new System.Drawing.Point(835, 172);
            this.btnClearReturn.Name = "btnClearReturn";
            this.btnClearReturn.Size = new System.Drawing.Size(85, 32);
            this.btnClearReturn.TabIndex = 21;
            this.btnClearReturn.Text = "Clear";
            this.btnClearReturn.UseVisualStyleBackColor = false;
            this.btnClearReturn.Click += new System.EventHandler(this.btnClearReturn_Click);
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1100, 80);
            this.headerPanel.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTitle.Location = new System.Drawing.Point(25, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(347, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Borrow & Return Management";
            // 
            // btnUserMng
            // 
            this.btnUserMng.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(65)))));
            this.btnUserMng.FlatAppearance.BorderSize = 0;
            this.btnUserMng.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserMng.ForeColor = System.Drawing.Color.White;
            this.btnUserMng.Location = new System.Drawing.Point(10, 419);
            this.btnUserMng.Name = "btnUserMng";
            this.btnUserMng.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnUserMng.Size = new System.Drawing.Size(195, 43);
            this.btnUserMng.TabIndex = 13;
            this.btnUserMng.Text = "♙   Users Management";
            this.btnUserMng.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUserMng.UseVisualStyleBackColor = false;
            this.btnUserMng.Click += new System.EventHandler(this.btnUserMng_Click);
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1325, 800);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.sidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "Form6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LEBS - Borrow & Return";
            this.sidebar.ResumeLayout(false);
            this.mainPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.grpRecords.ResumeLayout(false);
            this.grpRecords.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrowRecords)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabBorrow.ResumeLayout(false);
            this.grpBorrowDetails.ResumeLayout(false);
            this.grpBorrowDetails.PerformLayout();
            this.tabReturn.ResumeLayout(false);
            this.grpReturnDetails.ResumeLayout(false);
            this.grpReturnDetails.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Label lblSystemName;
        private System.Windows.Forms.Label lblSidebarSubtitle;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnStudents;
        private System.Windows.Forms.Button btnStaff;
        private System.Windows.Forms.Button btnEquipment;
        private System.Windows.Forms.Button btnBorrow;
        private System.Windows.Forms.Button btnLogout;

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabBorrow;
        private System.Windows.Forms.TabPage tabReturn;

        private System.Windows.Forms.GroupBox grpBorrowDetails;
        private System.Windows.Forms.Label lblBorrowID;
        private System.Windows.Forms.TextBox txtBorrowID;
        private System.Windows.Forms.Label lblStudentID;
        private System.Windows.Forms.TextBox txtStudentID;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.Label lblEquipmentID;
        private System.Windows.Forms.TextBox txtEquipmentID;
        private System.Windows.Forms.Label lblEquipmentName;
        private System.Windows.Forms.TextBox txtEquipmentName;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblBorrowDate;
        private System.Windows.Forms.DateTimePicker dtpBorrowDate;
        private System.Windows.Forms.Label lblReturnDate;
        private System.Windows.Forms.DateTimePicker dtpReturnDate;
        private System.Windows.Forms.Button btnBorrowEquipment;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.GroupBox grpReturnDetails;
        private System.Windows.Forms.Label lblReturnBorrowID;
        private System.Windows.Forms.TextBox txtReturnBorrowID;
        private System.Windows.Forms.Label lblReturnStudent;
        private System.Windows.Forms.TextBox txtReturnStudent;
        private System.Windows.Forms.Label lblReturnEquipment;
        private System.Windows.Forms.TextBox txtReturnEquipment;
        private System.Windows.Forms.Label lblBorrowedQuantity;
        private System.Windows.Forms.TextBox txtBorrowedQuantity;
        private System.Windows.Forms.Label lblAlreadyReturned;
        private System.Windows.Forms.TextBox txtAlreadyReturned;
        private System.Windows.Forms.Label lblRemainingQuantity;
        private System.Windows.Forms.TextBox txtRemainingQuantity;
        private System.Windows.Forms.Label lblQuantityReturning;
        private System.Windows.Forms.TextBox txtQuantityReturning;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.ComboBox cmbCondition;
        private System.Windows.Forms.Label lblActualReturnDate;
        private System.Windows.Forms.DateTimePicker dtpActualReturnDate;
        private System.Windows.Forms.Label lblReturnRemarks;
        private System.Windows.Forms.TextBox txtReturnRemarks;
        private System.Windows.Forms.Button btnProcessReturn;
        private System.Windows.Forms.Button btnClearReturn;

        private System.Windows.Forms.GroupBox grpRecords;
        private System.Windows.Forms.Label lblSearchRecords;
        private System.Windows.Forms.TextBox txtSearchRecords;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvBorrowRecords;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnUserMng;
    }
}
