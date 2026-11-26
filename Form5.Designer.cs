
namespace LoginApp
{
    partial class Form5
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.sidebar = new System.Windows.Forms.Panel();
            this.lblSystemName = new System.Windows.Forms.Label();
            this.lblSidebarSubtitle = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnStudents = new System.Windows.Forms.Button();
            this.btnStaff = new System.Windows.Forms.Button();
            this.btnEquipment = new System.Windows.Forms.Button();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();

            this.mainPanel = new System.Windows.Forms.Panel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.contentPanel = new System.Windows.Forms.Panel();

            this.searchPanel = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();

            this.formPanel = new System.Windows.Forms.Panel();

            this.lblEquipmentID = new System.Windows.Forms.Label();
            this.txtEquipmentID = new System.Windows.Forms.TextBox();

            this.lblEquipmentName = new System.Windows.Forms.Label();
            this.txtEquipmentName = new System.Windows.Forms.TextBox();

            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();

            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();

            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();

            this.lblAvailableQuantity = new System.Windows.Forms.Label();
            this.txtAvailableQuantity = new System.Windows.Forms.TextBox();

            this.lblCondition = new System.Windows.Forms.Label();
            this.cmbCondition = new System.Windows.Forms.ComboBox();

            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.lblRecords = new System.Windows.Forms.Label();
            this.dgvEquipment = new System.Windows.Forms.DataGridView();

            this.colEquipmentID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEquipmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailableQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCondition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.sidebar.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.searchPanel.SuspendLayout();
            this.formPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipment)).BeginInit();
            this.SuspendLayout();

            // SIDEBAR
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(25, 39, 65);
            this.sidebar.Controls.Add(this.lblSystemName);
            this.sidebar.Controls.Add(this.lblSidebarSubtitle);
            this.sidebar.Controls.Add(this.btnDashboard);
            this.sidebar.Controls.Add(this.btnStudents);
            this.sidebar.Controls.Add(this.btnStaff);
            this.sidebar.Controls.Add(this.btnEquipment);
            this.sidebar.Controls.Add(this.btnBorrow);
            this.sidebar.Controls.Add(this.btnReturn);
            this.sidebar.Controls.Add(this.btnReports);
            this.sidebar.Controls.Add(this.btnSettings);
            this.sidebar.Controls.Add(this.btnLogout);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(225, 800);
            this.sidebar.TabIndex = 1;

            // SYSTEM NAME
            this.lblSystemName.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblSystemName.ForeColor = System.Drawing.Color.White;
            this.lblSystemName.Location = new System.Drawing.Point(20, 20);
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.Size = new System.Drawing.Size(180, 45);
            this.lblSystemName.Text = "LEBS";

            // SIDEBAR SUBTITLE
            this.lblSidebarSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblSidebarSubtitle.ForeColor = System.Drawing.Color.Silver;
            this.lblSidebarSubtitle.Location = new System.Drawing.Point(23, 65);
            this.lblSidebarSubtitle.Name = "lblSidebarSubtitle";
            this.lblSidebarSubtitle.Size = new System.Drawing.Size(190, 25);
            this.lblSidebarSubtitle.Text = "LABORATORY MANAGEMENT";

            // DASHBOARD BUTTON
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(25, 39, 65);
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(10, 125);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(195, 43);
            this.btnDashboard.Text = "▦   Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;

            // STUDENTS BUTTON
            this.btnStudents.BackColor = System.Drawing.Color.FromArgb(25, 39, 65);
            this.btnStudents.FlatAppearance.BorderSize = 0;
            this.btnStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStudents.ForeColor = System.Drawing.Color.White;
            this.btnStudents.Location = new System.Drawing.Point(10, 174);
            this.btnStudents.Name = "btnStudents";
            this.btnStudents.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnStudents.Size = new System.Drawing.Size(195, 43);
            this.btnStudents.Text = "♙   Students";
            this.btnStudents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStudents.UseVisualStyleBackColor = false;

            // STAFF BUTTON
            this.btnStaff.BackColor = System.Drawing.Color.FromArgb(25, 39, 65);
            this.btnStaff.FlatAppearance.BorderSize = 0;
            this.btnStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStaff.ForeColor = System.Drawing.Color.White;
            this.btnStaff.Location = new System.Drawing.Point(10, 223);
            this.btnStaff.Name = "btnStaff";
            this.btnStaff.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnStaff.Size = new System.Drawing.Size(195, 43);
            this.btnStaff.Text = "♙   Staff";
            this.btnStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStaff.UseVisualStyleBackColor = false;

            // EQUIPMENT BUTTON - ACTIVE
            this.btnEquipment.BackColor = System.Drawing.Color.FromArgb(43, 67, 105);
            this.btnEquipment.FlatAppearance.BorderSize = 0;
            this.btnEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEquipment.ForeColor = System.Drawing.Color.White;
            this.btnEquipment.Location = new System.Drawing.Point(10, 272);
            this.btnEquipment.Name = "btnEquipment";
            this.btnEquipment.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnEquipment.Size = new System.Drawing.Size(195, 43);
            this.btnEquipment.Text = "▣   Equipment";
            this.btnEquipment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEquipment.UseVisualStyleBackColor = false;

            // BORROW BUTTON
            this.btnBorrow.BackColor = System.Drawing.Color.FromArgb(25, 39, 65);
            this.btnBorrow.FlatAppearance.BorderSize = 0;
            this.btnBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrow.ForeColor = System.Drawing.Color.White;
            this.btnBorrow.Location = new System.Drawing.Point(10, 321);
            this.btnBorrow.Name = "btnBorrow";
            this.btnBorrow.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnBorrow.Size = new System.Drawing.Size(195, 43);
            this.btnBorrow.Text = "↗   Borrow Equipment";
            this.btnBorrow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrow.UseVisualStyleBackColor = false;

            // RETURN BUTTON
            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(25, 39, 65);
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(10, 370);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnReturn.Size = new System.Drawing.Size(195, 43);
            this.btnReturn.Text = "↙   Return Equipment";
            this.btnReturn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReturn.UseVisualStyleBackColor = false;

            // REPORTS BUTTON
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(25, 39, 65);
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(10, 419);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(195, 43);
            this.btnReports.Text = "▤   Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;

            // SETTINGS BUTTON
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(25, 39, 65);
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Location = new System.Drawing.Point(10, 468);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnSettings.Size = new System.Drawing.Size(195, 43);
            this.btnSettings.Text = "⚙   Settings";
            this.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.UseVisualStyleBackColor = false;

            // LOGOUT BUTTON
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(25, 39, 65);
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(10, 710);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(195, 43);
            this.btnLogout.Text = "⇥   Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;

            // MAIN PANEL
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.mainPanel.Controls.Add(this.contentPanel);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.TabIndex = 0;

            // HEADER PANEL
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1100, 80);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(25, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Equipment Management";

            // CONTENT PANEL
            this.contentPanel.AutoScroll = true;
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.contentPanel.Controls.Add(this.searchPanel);
            this.contentPanel.Controls.Add(this.formPanel);
            this.contentPanel.Controls.Add(this.lblRecords);
            this.contentPanel.Controls.Add(this.dgvEquipment);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Name = "contentPanel";

            // SEARCH PANEL
            this.searchPanel.BackColor = System.Drawing.Color.White;
            this.searchPanel.Controls.Add(this.lblSearch);
            this.searchPanel.Controls.Add(this.txtSearch);
            this.searchPanel.Controls.Add(this.btnSearch);
            this.searchPanel.Location = new System.Drawing.Point(25, 25);
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Size = new System.Drawing.Size(1050, 60);

            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(20, 20);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Text = "Search Equipment:";

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(170, 16);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(360, 25);

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(550, 12);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 34);
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;

            // EQUIPMENT FORM PANEL
            this.formPanel.BackColor = System.Drawing.Color.White;
            this.formPanel.Controls.Add(this.lblEquipmentID);
            this.formPanel.Controls.Add(this.txtEquipmentID);
            this.formPanel.Controls.Add(this.lblEquipmentName);
            this.formPanel.Controls.Add(this.txtEquipmentName);
            this.formPanel.Controls.Add(this.lblCategory);
            this.formPanel.Controls.Add(this.cmbCategory);
            this.formPanel.Controls.Add(this.lblDescription);
            this.formPanel.Controls.Add(this.txtDescription);
            this.formPanel.Controls.Add(this.lblQuantity);
            this.formPanel.Controls.Add(this.txtQuantity);
            this.formPanel.Controls.Add(this.lblAvailableQuantity);
            this.formPanel.Controls.Add(this.txtAvailableQuantity);
            this.formPanel.Controls.Add(this.lblCondition);
            this.formPanel.Controls.Add(this.cmbCondition);
            this.formPanel.Controls.Add(this.lblLocation);
            this.formPanel.Controls.Add(this.txtLocation);
            this.formPanel.Controls.Add(this.btnAdd);
            this.formPanel.Controls.Add(this.btnUpdate);
            this.formPanel.Controls.Add(this.btnDelete);
            this.formPanel.Controls.Add(this.btnClear);
            this.formPanel.Location = new System.Drawing.Point(25, 100);
            this.formPanel.Name = "formPanel";
            this.formPanel.Size = new System.Drawing.Size(1050, 240);

            // ROW 1
            this.lblEquipmentID.AutoSize = true;
            this.lblEquipmentID.Location = new System.Drawing.Point(20, 15);
            this.lblEquipmentID.Text = "Equipment ID";
            this.txtEquipmentID.Location = new System.Drawing.Point(20, 38);
            this.txtEquipmentID.Size = new System.Drawing.Size(180, 23);
            this.txtEquipmentID.Name = "txtEquipmentID";

            this.lblEquipmentName.AutoSize = true;
            this.lblEquipmentName.Location = new System.Drawing.Point(220, 15);
            this.lblEquipmentName.Text = "Equipment Name";
            this.txtEquipmentName.Location = new System.Drawing.Point(220, 38);
            this.txtEquipmentName.Size = new System.Drawing.Size(180, 23);
            this.txtEquipmentName.Name = "txtEquipmentName";

            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(420, 15);
            this.lblCategory.Text = "Category";
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Location = new System.Drawing.Point(420, 38);
            this.cmbCategory.Size = new System.Drawing.Size(180, 23);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Items.AddRange(new object[] {
                "Glassware",
                "Measuring Equipment",
                "Laboratory Apparatus",
                "Safety Equipment",
                "Electrical Equipment",
                "Chemicals and Reagents"
            });

            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(620, 15);
            this.lblDescription.Text = "Description";
            this.txtDescription.Location = new System.Drawing.Point(620, 38);
            this.txtDescription.Size = new System.Drawing.Size(380, 23);
            this.txtDescription.Name = "txtDescription";

            // ROW 2
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(20, 85);
            this.lblQuantity.Text = "Quantity";
            this.txtQuantity.Location = new System.Drawing.Point(20, 108);
            this.txtQuantity.Size = new System.Drawing.Size(180, 23);
            this.txtQuantity.Name = "txtQuantity";

            this.lblAvailableQuantity.AutoSize = true;
            this.lblAvailableQuantity.Location = new System.Drawing.Point(220, 85);
            this.lblAvailableQuantity.Text = "Available Quantity";
            this.txtAvailableQuantity.Location = new System.Drawing.Point(220, 108);
            this.txtAvailableQuantity.Size = new System.Drawing.Size(180, 23);
            this.txtAvailableQuantity.Name = "txtAvailableQuantity";

            this.lblCondition.AutoSize = true;
            this.lblCondition.Location = new System.Drawing.Point(420, 85);
            this.lblCondition.Text = "Condition";
            this.cmbCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCondition.Location = new System.Drawing.Point(420, 108);
            this.cmbCondition.Size = new System.Drawing.Size(180, 23);
            this.cmbCondition.Name = "cmbCondition";
            this.cmbCondition.Items.AddRange(new object[] {
                "Good",
                "Damaged",
                "Under Maintenance"
            });

            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(620, 85);
            this.lblLocation.Text = "Location";
            this.txtLocation.Location = new System.Drawing.Point(620, 108);
            this.txtLocation.Size = new System.Drawing.Size(380, 23);
            this.txtLocation.Name = "txtLocation";

            // ADD BUTTON
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(500, 178);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 38);
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;

            // UPDATE BUTTON
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(620, 178);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 38);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;

            // DELETE BUTTON
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(740, 178);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 38);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;

            // CLEAR BUTTON
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(870, 178);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 38);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;

            // RECORDS LABEL
            this.lblRecords.AutoSize = true;
            this.lblRecords.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRecords.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblRecords.Location = new System.Drawing.Point(25, 365);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Text = "Equipment Records";

            // EQUIPMENT DATAGRIDVIEW
            this.dgvEquipment.AllowUserToAddRows = false;
            this.dgvEquipment.AllowUserToDeleteRows = false;
            this.dgvEquipment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEquipment.BackgroundColor = System.Drawing.Color.White;
            this.dgvEquipment.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEquipment.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvEquipment.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvEquipment.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.dgvEquipment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colEquipmentID,
                this.colEquipmentName,
                this.colCategory,
                this.colDescription,
                this.colQuantity,
                this.colAvailableQuantity,
                this.colCondition,
                this.colLocation
            });

            this.dgvEquipment.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvEquipment.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.dgvEquipment.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvEquipment.EnableHeadersVisualStyles = false;
            this.dgvEquipment.Location = new System.Drawing.Point(25, 400);
            this.dgvEquipment.MultiSelect = false;
            this.dgvEquipment.Name = "dgvEquipment";
            this.dgvEquipment.ReadOnly = true;
            this.dgvEquipment.RowHeadersVisible = false;
            this.dgvEquipment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEquipment.Size = new System.Drawing.Size(1050, 300);

            // GRID COLUMNS
            this.colEquipmentID.HeaderText = "Equipment ID";
            this.colEquipmentID.Name = "EquipmentID";

            this.colEquipmentName.HeaderText = "Equipment Name";
            this.colEquipmentName.Name = "EquipmentName";

            this.colCategory.HeaderText = "Category";
            this.colCategory.Name = "Category";

            this.colDescription.HeaderText = "Description";
            this.colDescription.Name = "Description";

            this.colQuantity.HeaderText = "Quantity";
            this.colQuantity.Name = "Quantity";

            this.colAvailableQuantity.HeaderText = "Available Quantity";
            this.colAvailableQuantity.Name = "AvailableQuantity";

            this.colCondition.HeaderText = "Condition";
            this.colCondition.Name = "Condition";

            this.colLocation.HeaderText = "Location";
            this.colLocation.Name = "Location";

            // FORM SETTINGS
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1325, 800);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.sidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "Form5";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LEBS - Equipment Management";

            this.sidebar.ResumeLayout(false);
            this.mainPanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.contentPanel.PerformLayout();
            this.searchPanel.ResumeLayout(false);
            this.searchPanel.PerformLayout();
            this.formPanel.ResumeLayout(false);
            this.formPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipment)).EndInit();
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
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnLogout;

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel contentPanel;

        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;

        private System.Windows.Forms.Panel formPanel;

        private System.Windows.Forms.Label lblEquipmentID;
        private System.Windows.Forms.TextBox txtEquipmentID;

        private System.Windows.Forms.Label lblEquipmentName;
        private System.Windows.Forms.TextBox txtEquipmentName;

        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;

        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;

        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;

        private System.Windows.Forms.Label lblAvailableQuantity;
        private System.Windows.Forms.TextBox txtAvailableQuantity;

        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.ComboBox cmbCondition;

        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.DataGridView dgvEquipment;

        private System.Windows.Forms.DataGridViewTextBoxColumn colEquipmentID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEquipmentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailableQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCondition;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLocation;
    }
}
