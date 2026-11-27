
namespace LoginApp
{
    partial class Form9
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
            this.sidebar = new System.Windows.Forms.Panel();
            this.btnUserMng = new System.Windows.Forms.Button();
            this.lblSystemName = new System.Windows.Forms.Label();
            this.lblSidebarSubtitle = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnStudents = new System.Windows.Forms.Button();
            this.btnStaff = new System.Windows.Forms.Button();
            this.btnEquipment = new System.Windows.Forms.Button();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.accountPanel = new System.Windows.Forms.Panel();
            this.lblAccountSection = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.txtRole = new System.Windows.Forms.TextBox();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.systemPanel = new System.Windows.Forms.Panel();
            this.lblSystemSection = new System.Windows.Forms.Label();
            this.lblSystem = new System.Windows.Forms.Label();
            this.txtSystemName = new System.Windows.Forms.TextBox();
            this.lblLaboratory = new System.Windows.Forms.Label();
            this.txtLaboratoryName = new System.Windows.Forms.TextBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLaboratoryLocation = new System.Windows.Forms.TextBox();
            this.lblSystemContact = new System.Windows.Forms.Label();
            this.txtSystemContact = new System.Windows.Forms.TextBox();
            this.lblSystemEmail = new System.Windows.Forms.Label();
            this.txtSystemEmail = new System.Windows.Forms.TextBox();
            this.borrowingPanel = new System.Windows.Forms.Panel();
            this.lblBorrowingSection = new System.Windows.Forms.Label();
            this.lblMaxQuantity = new System.Windows.Forms.Label();
            this.nudMaxQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblBorrowPeriod = new System.Windows.Forms.Label();
            this.nudBorrowPeriod = new System.Windows.Forms.NumericUpDown();
            this.chkMultipleBorrow = new System.Windows.Forms.CheckBox();
            this.chkStaffApproval = new System.Windows.Forms.CheckBox();
            this.notificationPanel = new System.Windows.Forms.Panel();
            this.lblNotificationSection = new System.Windows.Forms.Label();
            this.chkOverdueNotification = new System.Windows.Forms.CheckBox();
            this.chkReturnedNotification = new System.Windows.Forms.CheckBox();
            this.chkDamagedNotification = new System.Windows.Forms.CheckBox();
            this.chkLowStockNotification = new System.Windows.Forms.CheckBox();
            this.dataPanel = new System.Windows.Forms.Panel();
            this.lblDataSection = new System.Windows.Forms.Label();
            this.lblDataDescription = new System.Windows.Forms.Label();
            this.btnBackup = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.sidebar.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.accountPanel.SuspendLayout();
            this.systemPanel.SuspendLayout();
            this.borrowingPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBorrowPeriod)).BeginInit();
            this.notificationPanel.SuspendLayout();
            this.dataPanel.SuspendLayout();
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
            this.sidebar.Controls.Add(this.btnReports);
            this.sidebar.Controls.Add(this.btnSettings);
            this.sidebar.Controls.Add(this.btnLogout);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(225, 800);
            this.sidebar.TabIndex = 0;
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
            this.btnUserMng.TabIndex = 11;
            this.btnUserMng.Text = "♙   Users Management";
            this.btnUserMng.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUserMng.UseVisualStyleBackColor = false;
            this.btnUserMng.Click += new System.EventHandler(this.button1_Click);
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
            this.btnBorrow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(65)))));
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
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(65)))));
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(10, 370);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(195, 43);
            this.btnReports.TabIndex = 8;
            this.btnReports.Text = "▤   Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(67)))), ((int)(((byte)(105)))));
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Location = new System.Drawing.Point(10, 468);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnSettings.Size = new System.Drawing.Size(195, 43);
            this.btnSettings.TabIndex = 9;
            this.btnSettings.Text = "⚙   Settings";
            this.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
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
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "⇥   Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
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
            this.mainPanel.TabIndex = 1;
            // 
            // contentPanel
            // 
            this.contentPanel.AutoScroll = true;
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.contentPanel.Controls.Add(this.accountPanel);
            this.contentPanel.Controls.Add(this.systemPanel);
            this.contentPanel.Controls.Add(this.borrowingPanel);
            this.contentPanel.Controls.Add(this.notificationPanel);
            this.contentPanel.Controls.Add(this.dataPanel);
            this.contentPanel.Controls.Add(this.btnReset);
            this.contentPanel.Controls.Add(this.btnSave);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 80);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1100, 720);
            this.contentPanel.TabIndex = 1;
            // 
            // accountPanel
            // 
            this.accountPanel.BackColor = System.Drawing.Color.White;
            this.accountPanel.Controls.Add(this.lblAccountSection);
            this.accountPanel.Controls.Add(this.lblUsername);
            this.accountPanel.Controls.Add(this.txtUsername);
            this.accountPanel.Controls.Add(this.lblFullName);
            this.accountPanel.Controls.Add(this.txtFullName);
            this.accountPanel.Controls.Add(this.lblEmail);
            this.accountPanel.Controls.Add(this.txtEmail);
            this.accountPanel.Controls.Add(this.lblContact);
            this.accountPanel.Controls.Add(this.txtContact);
            this.accountPanel.Controls.Add(this.lblRole);
            this.accountPanel.Controls.Add(this.txtRole);
            this.accountPanel.Controls.Add(this.btnChangePassword);
            this.accountPanel.Location = new System.Drawing.Point(25, 20);
            this.accountPanel.Name = "accountPanel";
            this.accountPanel.Size = new System.Drawing.Size(1045, 180);
            this.accountPanel.TabIndex = 0;
            // 
            // lblAccountSection
            // 
            this.lblAccountSection.AutoSize = true;
            this.lblAccountSection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAccountSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblAccountSection.Location = new System.Drawing.Point(20, 12);
            this.lblAccountSection.Name = "lblAccountSection";
            this.lblAccountSection.Size = new System.Drawing.Size(169, 21);
            this.lblAccountSection.TabIndex = 0;
            this.lblAccountSection.Text = "Account Information";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsername.Location = new System.Drawing.Point(20, 48);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(64, 15);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUsername.Location = new System.Drawing.Point(20, 70);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(180, 23);
            this.txtUsername.TabIndex = 2;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFullName.Location = new System.Drawing.Point(220, 48);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(62, 15);
            this.lblFullName.TabIndex = 3;
            this.lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFullName.Location = new System.Drawing.Point(220, 70);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(180, 23);
            this.txtFullName.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(420, 48);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(83, 15);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "Email Address";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.Location = new System.Drawing.Point(420, 70);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(180, 23);
            this.txtEmail.TabIndex = 6;
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContact.Location = new System.Drawing.Point(620, 48);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(99, 15);
            this.lblContact.TabIndex = 7;
            this.lblContact.Text = "Contact Number";
            // 
            // txtContact
            // 
            this.txtContact.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtContact.Location = new System.Drawing.Point(620, 70);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(180, 23);
            this.txtContact.TabIndex = 8;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRole.Location = new System.Drawing.Point(820, 48);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(32, 15);
            this.lblRole.TabIndex = 9;
            this.lblRole.Text = "Role";
            // 
            // txtRole
            // 
            this.txtRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRole.Location = new System.Drawing.Point(820, 70);
            this.txtRole.Name = "txtRole";
            this.txtRole.ReadOnly = true;
            this.txtRole.Size = new System.Drawing.Size(180, 23);
            this.txtRole.TabIndex = 10;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnChangePassword.FlatAppearance.BorderSize = 0;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(20, 120);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(150, 35);
            this.btnChangePassword.TabIndex = 11;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            // 
            // systemPanel
            // 
            this.systemPanel.BackColor = System.Drawing.Color.White;
            this.systemPanel.Controls.Add(this.lblSystemSection);
            this.systemPanel.Controls.Add(this.lblSystem);
            this.systemPanel.Controls.Add(this.txtSystemName);
            this.systemPanel.Controls.Add(this.lblLaboratory);
            this.systemPanel.Controls.Add(this.txtLaboratoryName);
            this.systemPanel.Controls.Add(this.lblLocation);
            this.systemPanel.Controls.Add(this.txtLaboratoryLocation);
            this.systemPanel.Controls.Add(this.lblSystemContact);
            this.systemPanel.Controls.Add(this.txtSystemContact);
            this.systemPanel.Controls.Add(this.lblSystemEmail);
            this.systemPanel.Controls.Add(this.txtSystemEmail);
            this.systemPanel.Location = new System.Drawing.Point(25, 215);
            this.systemPanel.Name = "systemPanel";
            this.systemPanel.Size = new System.Drawing.Size(1045, 155);
            this.systemPanel.TabIndex = 1;
            // 
            // lblSystemSection
            // 
            this.lblSystemSection.AutoSize = true;
            this.lblSystemSection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSystemSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSystemSection.Location = new System.Drawing.Point(20, 12);
            this.lblSystemSection.Name = "lblSystemSection";
            this.lblSystemSection.Size = new System.Drawing.Size(131, 21);
            this.lblSystemSection.TabIndex = 0;
            this.lblSystemSection.Text = "System Settings";
            // 
            // lblSystem
            // 
            this.lblSystem.AutoSize = true;
            this.lblSystem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSystem.Location = new System.Drawing.Point(20, 48);
            this.lblSystem.Name = "lblSystem";
            this.lblSystem.Size = new System.Drawing.Size(84, 15);
            this.lblSystem.TabIndex = 1;
            this.lblSystem.Text = "System Name";
            // 
            // txtSystemName
            // 
            this.txtSystemName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSystemName.Location = new System.Drawing.Point(20, 70);
            this.txtSystemName.Name = "txtSystemName";
            this.txtSystemName.Size = new System.Drawing.Size(180, 23);
            this.txtSystemName.TabIndex = 2;
            this.txtSystemName.Text = "LEBS";
            // 
            // lblLaboratory
            // 
            this.lblLaboratory.AutoSize = true;
            this.lblLaboratory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLaboratory.Location = new System.Drawing.Point(220, 48);
            this.lblLaboratory.Name = "lblLaboratory";
            this.lblLaboratory.Size = new System.Drawing.Size(103, 15);
            this.lblLaboratory.TabIndex = 3;
            this.lblLaboratory.Text = "Laboratory Name";
            // 
            // txtLaboratoryName
            // 
            this.txtLaboratoryName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLaboratoryName.Location = new System.Drawing.Point(220, 70);
            this.txtLaboratoryName.Name = "txtLaboratoryName";
            this.txtLaboratoryName.Size = new System.Drawing.Size(180, 23);
            this.txtLaboratoryName.TabIndex = 4;
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLocation.Location = new System.Drawing.Point(420, 48);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(54, 15);
            this.lblLocation.TabIndex = 5;
            this.lblLocation.Text = "Location";
            // 
            // txtLaboratoryLocation
            // 
            this.txtLaboratoryLocation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLaboratoryLocation.Location = new System.Drawing.Point(420, 70);
            this.txtLaboratoryLocation.Name = "txtLaboratoryLocation";
            this.txtLaboratoryLocation.Size = new System.Drawing.Size(180, 23);
            this.txtLaboratoryLocation.TabIndex = 6;
            // 
            // lblSystemContact
            // 
            this.lblSystemContact.AutoSize = true;
            this.lblSystemContact.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSystemContact.Location = new System.Drawing.Point(620, 48);
            this.lblSystemContact.Name = "lblSystemContact";
            this.lblSystemContact.Size = new System.Drawing.Size(99, 15);
            this.lblSystemContact.TabIndex = 7;
            this.lblSystemContact.Text = "Contact Number";
            // 
            // txtSystemContact
            // 
            this.txtSystemContact.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSystemContact.Location = new System.Drawing.Point(620, 70);
            this.txtSystemContact.Name = "txtSystemContact";
            this.txtSystemContact.Size = new System.Drawing.Size(180, 23);
            this.txtSystemContact.TabIndex = 8;
            // 
            // lblSystemEmail
            // 
            this.lblSystemEmail.AutoSize = true;
            this.lblSystemEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSystemEmail.Location = new System.Drawing.Point(820, 48);
            this.lblSystemEmail.Name = "lblSystemEmail";
            this.lblSystemEmail.Size = new System.Drawing.Size(83, 15);
            this.lblSystemEmail.TabIndex = 9;
            this.lblSystemEmail.Text = "Email Address";
            // 
            // txtSystemEmail
            // 
            this.txtSystemEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSystemEmail.Location = new System.Drawing.Point(820, 70);
            this.txtSystemEmail.Name = "txtSystemEmail";
            this.txtSystemEmail.Size = new System.Drawing.Size(180, 23);
            this.txtSystemEmail.TabIndex = 10;
            // 
            // borrowingPanel
            // 
            this.borrowingPanel.BackColor = System.Drawing.Color.White;
            this.borrowingPanel.Controls.Add(this.lblBorrowingSection);
            this.borrowingPanel.Controls.Add(this.lblMaxQuantity);
            this.borrowingPanel.Controls.Add(this.nudMaxQuantity);
            this.borrowingPanel.Controls.Add(this.lblBorrowPeriod);
            this.borrowingPanel.Controls.Add(this.nudBorrowPeriod);
            this.borrowingPanel.Controls.Add(this.chkMultipleBorrow);
            this.borrowingPanel.Controls.Add(this.chkStaffApproval);
            this.borrowingPanel.Location = new System.Drawing.Point(25, 385);
            this.borrowingPanel.Name = "borrowingPanel";
            this.borrowingPanel.Size = new System.Drawing.Size(1045, 130);
            this.borrowingPanel.TabIndex = 2;
            // 
            // lblBorrowingSection
            // 
            this.lblBorrowingSection.AutoSize = true;
            this.lblBorrowingSection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBorrowingSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblBorrowingSection.Location = new System.Drawing.Point(20, 12);
            this.lblBorrowingSection.Name = "lblBorrowingSection";
            this.lblBorrowingSection.Size = new System.Drawing.Size(156, 21);
            this.lblBorrowingSection.TabIndex = 0;
            this.lblBorrowingSection.Text = "Borrowing Settings";
            // 
            // lblMaxQuantity
            // 
            this.lblMaxQuantity.AutoSize = true;
            this.lblMaxQuantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMaxQuantity.Location = new System.Drawing.Point(20, 48);
            this.lblMaxQuantity.Name = "lblMaxQuantity";
            this.lblMaxQuantity.Size = new System.Drawing.Size(159, 15);
            this.lblMaxQuantity.TabIndex = 1;
            this.lblMaxQuantity.Text = "Maximum Borrow Quantity";
            // 
            // nudMaxQuantity
            // 
            this.nudMaxQuantity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudMaxQuantity.Location = new System.Drawing.Point(20, 70);
            this.nudMaxQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMaxQuantity.Name = "nudMaxQuantity";
            this.nudMaxQuantity.Size = new System.Drawing.Size(180, 23);
            this.nudMaxQuantity.TabIndex = 2;
            this.nudMaxQuantity.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblBorrowPeriod
            // 
            this.lblBorrowPeriod.AutoSize = true;
            this.lblBorrowPeriod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBorrowPeriod.Location = new System.Drawing.Point(220, 48);
            this.lblBorrowPeriod.Name = "lblBorrowPeriod";
            this.lblBorrowPeriod.Size = new System.Drawing.Size(142, 15);
            this.lblBorrowPeriod.TabIndex = 3;
            this.lblBorrowPeriod.Text = "Borrowing Period (Days)";
            // 
            // nudBorrowPeriod
            // 
            this.nudBorrowPeriod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudBorrowPeriod.Location = new System.Drawing.Point(220, 70);
            this.nudBorrowPeriod.Maximum = new decimal(new int[] {
            90,
            0,
            0,
            0});
            this.nudBorrowPeriod.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudBorrowPeriod.Name = "nudBorrowPeriod";
            this.nudBorrowPeriod.Size = new System.Drawing.Size(180, 23);
            this.nudBorrowPeriod.TabIndex = 4;
            this.nudBorrowPeriod.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            // 
            // chkMultipleBorrow
            // 
            this.chkMultipleBorrow.AutoSize = true;
            this.chkMultipleBorrow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkMultipleBorrow.Location = new System.Drawing.Point(450, 58);
            this.chkMultipleBorrow.Name = "chkMultipleBorrow";
            this.chkMultipleBorrow.Size = new System.Drawing.Size(222, 19);
            this.chkMultipleBorrow.TabIndex = 5;
            this.chkMultipleBorrow.Text = "Allow Multiple Equipment Borrowing";
            this.chkMultipleBorrow.UseVisualStyleBackColor = true;
            // 
            // chkStaffApproval
            // 
            this.chkStaffApproval.AutoSize = true;
            this.chkStaffApproval.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkStaffApproval.Location = new System.Drawing.Point(700, 58);
            this.chkStaffApproval.Name = "chkStaffApproval";
            this.chkStaffApproval.Size = new System.Drawing.Size(144, 19);
            this.chkStaffApproval.TabIndex = 6;
            this.chkStaffApproval.Text = "Require Staff Approval";
            this.chkStaffApproval.UseVisualStyleBackColor = true;
            // 
            // notificationPanel
            // 
            this.notificationPanel.BackColor = System.Drawing.Color.White;
            this.notificationPanel.Controls.Add(this.lblNotificationSection);
            this.notificationPanel.Controls.Add(this.chkOverdueNotification);
            this.notificationPanel.Controls.Add(this.chkReturnedNotification);
            this.notificationPanel.Controls.Add(this.chkDamagedNotification);
            this.notificationPanel.Controls.Add(this.chkLowStockNotification);
            this.notificationPanel.Location = new System.Drawing.Point(25, 530);
            this.notificationPanel.Name = "notificationPanel";
            this.notificationPanel.Size = new System.Drawing.Size(1045, 105);
            this.notificationPanel.TabIndex = 3;
            // 
            // lblNotificationSection
            // 
            this.lblNotificationSection.AutoSize = true;
            this.lblNotificationSection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNotificationSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblNotificationSection.Location = new System.Drawing.Point(20, 12);
            this.lblNotificationSection.Name = "lblNotificationSection";
            this.lblNotificationSection.Size = new System.Drawing.Size(169, 21);
            this.lblNotificationSection.TabIndex = 0;
            this.lblNotificationSection.Text = "Notification Settings";
            // 
            // chkOverdueNotification
            // 
            this.chkOverdueNotification.AutoSize = true;
            this.chkOverdueNotification.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkOverdueNotification.Location = new System.Drawing.Point(20, 58);
            this.chkOverdueNotification.Name = "chkOverdueNotification";
            this.chkOverdueNotification.Size = new System.Drawing.Size(209, 19);
            this.chkOverdueNotification.TabIndex = 1;
            this.chkOverdueNotification.Text = "Notify when equipment is overdue";
            this.chkOverdueNotification.UseVisualStyleBackColor = true;
            // 
            // chkReturnedNotification
            // 
            this.chkReturnedNotification.AutoSize = true;
            this.chkReturnedNotification.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkReturnedNotification.Location = new System.Drawing.Point(280, 58);
            this.chkReturnedNotification.Name = "chkReturnedNotification";
            this.chkReturnedNotification.Size = new System.Drawing.Size(211, 19);
            this.chkReturnedNotification.TabIndex = 2;
            this.chkReturnedNotification.Text = "Notify when equipment is returned";
            this.chkReturnedNotification.UseVisualStyleBackColor = true;
            // 
            // chkDamagedNotification
            // 
            this.chkDamagedNotification.AutoSize = true;
            this.chkDamagedNotification.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkDamagedNotification.Location = new System.Drawing.Point(550, 58);
            this.chkDamagedNotification.Name = "chkDamagedNotification";
            this.chkDamagedNotification.Size = new System.Drawing.Size(216, 19);
            this.chkDamagedNotification.TabIndex = 3;
            this.chkDamagedNotification.Text = "Notify when equipment is damaged";
            this.chkDamagedNotification.UseVisualStyleBackColor = true;
            // 
            // chkLowStockNotification
            // 
            this.chkLowStockNotification.AutoSize = true;
            this.chkLowStockNotification.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkLowStockNotification.Location = new System.Drawing.Point(810, 58);
            this.chkLowStockNotification.Name = "chkLowStockNotification";
            this.chkLowStockNotification.Size = new System.Drawing.Size(155, 19);
            this.chkLowStockNotification.TabIndex = 4;
            this.chkLowStockNotification.Text = "Notify when stock is low";
            this.chkLowStockNotification.UseVisualStyleBackColor = true;
            // 
            // dataPanel
            // 
            this.dataPanel.BackColor = System.Drawing.Color.White;
            this.dataPanel.Controls.Add(this.lblDataSection);
            this.dataPanel.Controls.Add(this.lblDataDescription);
            this.dataPanel.Controls.Add(this.btnBackup);
            this.dataPanel.Controls.Add(this.btnRestore);
            this.dataPanel.Location = new System.Drawing.Point(25, 650);
            this.dataPanel.Name = "dataPanel";
            this.dataPanel.Size = new System.Drawing.Size(1045, 100);
            this.dataPanel.TabIndex = 4;
            // 
            // lblDataSection
            // 
            this.lblDataSection.AutoSize = true;
            this.lblDataSection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDataSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblDataSection.Location = new System.Drawing.Point(20, 12);
            this.lblDataSection.Name = "lblDataSection";
            this.lblDataSection.Size = new System.Drawing.Size(152, 21);
            this.lblDataSection.TabIndex = 0;
            this.lblDataSection.Text = "Data Management";
            // 
            // lblDataDescription
            // 
            this.lblDataDescription.AutoSize = true;
            this.lblDataDescription.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDataDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDataDescription.Location = new System.Drawing.Point(20, 48);
            this.lblDataDescription.Name = "lblDataDescription";
            this.lblDataDescription.Size = new System.Drawing.Size(241, 15);
            this.lblDataDescription.TabIndex = 1;
            this.lblDataDescription.Text = "Create a backup or restore your system data.";
            // 
            // btnBackup
            // 
            this.btnBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnBackup.FlatAppearance.BorderSize = 0;
            this.btnBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackup.ForeColor = System.Drawing.Color.White;
            this.btnBackup.Location = new System.Drawing.Point(600, 30);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(150, 38);
            this.btnBackup.TabIndex = 2;
            this.btnBackup.Text = "Backup Database";
            this.btnBackup.UseVisualStyleBackColor = false;
            // 
            // btnRestore
            // 
            this.btnRestore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRestore.FlatAppearance.BorderSize = 0;
            this.btnRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestore.ForeColor = System.Drawing.Color.White;
            this.btnRestore.Location = new System.Drawing.Point(770, 30);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(150, 38);
            this.btnRestore.TabIndex = 3;
            this.btnRestore.Text = "Restore Database";
            this.btnRestore.UseVisualStyleBackColor = false;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(800, 770);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(110, 38);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(930, 770);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Save Changes";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1100, 80);
            this.headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTitle.Location = new System.Drawing.Point(25, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(106, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Settings";
            // 
            // Form9
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1325, 800);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.sidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "Form9";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LEBS - Settings";
            this.sidebar.ResumeLayout(false);
            this.mainPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.accountPanel.ResumeLayout(false);
            this.accountPanel.PerformLayout();
            this.systemPanel.ResumeLayout(false);
            this.systemPanel.PerformLayout();
            this.borrowingPanel.ResumeLayout(false);
            this.borrowingPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBorrowPeriod)).EndInit();
            this.notificationPanel.ResumeLayout(false);
            this.notificationPanel.PerformLayout();
            this.dataPanel.ResumeLayout(false);
            this.dataPanel.PerformLayout();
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
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel accountPanel;
        private System.Windows.Forms.Label lblAccountSection;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.TextBox txtRole;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Panel systemPanel;
        private System.Windows.Forms.Label lblSystemSection;
        private System.Windows.Forms.Label lblSystem;
        private System.Windows.Forms.TextBox txtSystemName;
        private System.Windows.Forms.Label lblLaboratory;
        private System.Windows.Forms.TextBox txtLaboratoryName;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLaboratoryLocation;
        private System.Windows.Forms.Label lblSystemContact;
        private System.Windows.Forms.TextBox txtSystemContact;
        private System.Windows.Forms.Label lblSystemEmail;
        private System.Windows.Forms.TextBox txtSystemEmail;
        private System.Windows.Forms.Panel borrowingPanel;
        private System.Windows.Forms.Label lblBorrowingSection;
        private System.Windows.Forms.Label lblMaxQuantity;
        private System.Windows.Forms.NumericUpDown nudMaxQuantity;
        private System.Windows.Forms.Label lblBorrowPeriod;
        private System.Windows.Forms.NumericUpDown nudBorrowPeriod;
        private System.Windows.Forms.CheckBox chkMultipleBorrow;
        private System.Windows.Forms.CheckBox chkStaffApproval;
        private System.Windows.Forms.Panel notificationPanel;
        private System.Windows.Forms.Label lblNotificationSection;
        private System.Windows.Forms.CheckBox chkOverdueNotification;
        private System.Windows.Forms.CheckBox chkReturnedNotification;
        private System.Windows.Forms.CheckBox chkDamagedNotification;
        private System.Windows.Forms.CheckBox chkLowStockNotification;
        private System.Windows.Forms.Panel dataPanel;
        private System.Windows.Forms.Label lblDataSection;
        private System.Windows.Forms.Label lblDataDescription;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUserMng;
    }
}
