
using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form3 : AppForm
    {
        // Prevents loading the grid from filling the input fields.
        private bool suppressSelectionFill = false;

        public Form3()
        {
            InitializeComponent();

            // Connect buttons to their functions
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            btnLogout.Click += btnLogout_Click;

            // Configure the records table
            dgvStudents.AutoGenerateColumns = false;

            StudentID.DataPropertyName = "StudentNumber";
            FirstName.DataPropertyName = "FirstName";
            LastName.DataPropertyName = "LastName";
            MiddleName.DataPropertyName = "MiddleName";
            Course.DataPropertyName = "Course";
            YearLevel.DataPropertyName = "YearLevel";
            Section.DataPropertyName = "Section";
            Contact.DataPropertyName = "Contact";
            Email.DataPropertyName = "Email";

            // Hidden database ID used for updating and deleting
            DataGridViewTextBoxColumn dbID =
                new DataGridViewTextBoxColumn();

            dbID.Name = "dbStudentID";
            dbID.DataPropertyName = "StudentID";
            dbID.Visible = false;

            dgvStudents.Columns.Add(dbID);

            dgvStudents.SelectionChanged +=
                dgvStudents_SelectionChanged;

            // Only fill the inputs after the user selects a row.
            dgvStudents.CellClick += dgvStudents_CellClick;
            dgvStudents.KeyUp += dgvStudents_KeyUp;

            LoadStudents();
            ApplyConsistentStyle();

            // Match Form4 window dimensions exactly
            this.WindowState = FormWindowState.Normal;
            this.ClientSize = new System.Drawing.Size(1325, 800);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

        }


        private void ApplyConsistentStyle()
        {
            // FORM SIZE
            this.ClientSize = new System.Drawing.Size(1325, 800);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);

            // SIDEBAR
            sidebar.Width = 225;
            sidebar.BackColor = System.Drawing.Color.FromArgb(25, 39, 65);

            // SYSTEM NAME
            lblSystemName.Location = new System.Drawing.Point(20, 20);
            lblSystemName.Size = new System.Drawing.Size(180, 40);
            lblSystemName.Font = new System.Drawing.Font(
                "Segoe UI", 23F, System.Drawing.FontStyle.Bold);

            // SUBTITLE
            lblSubtitle.Location = new System.Drawing.Point(23, 65);
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F);

            // SIDEBAR BUTTONS
            StyleSidebarButton(btnDashboard, "▦   Dashboard", 125);
            StyleSidebarButton(btnStudents, "♙   Students", 174);
            StyleSidebarButton(btnStaff, "♙   Staff", 223);
            StyleSidebarButton(btnEquipment, "▣   Equipment", 272);
            StyleSidebarButton(btnBorrow, "↗   Borrow & Return", 321);
            StyleSidebarButton(btnReports, "▤   Reports", 370);
            StyleSidebarButton(btnUserMng, "♙   Users Management", 419);
            StyleSidebarButton(btnSettings, "⚙   Settings", 468);

            // Keep the current page highlighted.
            btnStudents.BackColor =
                System.Drawing.Color.FromArgb(43, 67, 105);
            btnStudents.UseVisualStyleBackColor = false;

            // Hide the old separate Return button.
            // Borrow and Return are now combined in Form6.

            btnLogout.Location = new System.Drawing.Point(10, 710);
            btnLogout.Size = new System.Drawing.Size(195, 43);
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.Text = "⇥   Logout";
            btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnLogout.Padding = new Padding(12, 0, 0, 0);

            // MAIN PANEL
            mainPanel.Dock = DockStyle.Fill;

            // HEADER
            headerPanel.Height = 80;

            lblTitle.Location = new System.Drawing.Point(25, 22);
            lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 18F, System.Drawing.FontStyle.Bold);

            // CONTENT
            contentPanel.BackColor =
                System.Drawing.Color.FromArgb(241, 245, 249);

            contentPanel.AutoScroll = true;

            // SEARCH PANEL
            searchPanel.Location = new System.Drawing.Point(25, 82);
            searchPanel.Size = new System.Drawing.Size(1050, 52);

            lblSearch.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F);

            // STUDENT FORM PANEL
            formPanel.Location = new System.Drawing.Point(25, 147);
            formPanel.Size = new System.Drawing.Size(1050, 208);

            // RECORDS LABEL
            lblRecords.Location = new System.Drawing.Point(25, 416);
            lblRecords.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);

            // DATAGRIDVIEW
            dgvStudents.Location = new System.Drawing.Point(25, 446);
            dgvStudents.Size = new System.Drawing.Size(1050, 260);

            // APPLY SEGEO UI TO FORM CONTROLS
            SetControlFont(this);

            // Restore special heading fonts after applying the default font.
            lblSystemName.Font = new System.Drawing.Font(
                "Segoe UI", 23F, System.Drawing.FontStyle.Bold);

            lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 18F, System.Drawing.FontStyle.Bold);

            lblRecords.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);

            lblSearch.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F);
        }

        private void StyleSidebarButton(
            Button button, string text, int y)
        {
            button.Location = new System.Drawing.Point(10, y);
            button.Size = new System.Drawing.Size(195, 43);

            button.Text = text;
            button.Font = new System.Drawing.Font("Segoe UI", 9F);

            button.BackColor =
                System.Drawing.Color.FromArgb(25, 39, 65);

            button.ForeColor = System.Drawing.Color.White;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.Padding = new Padding(12, 0, 0, 0);
        }

        // Apply Segoe UI to the controls throughout the form.
        private void SetControlFont(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control != lblSystemName &&
                    control != lblTitle &&
                    control != lblRecords &&
                    control != lblSearch &&
                    control != lblSubtitle)
                {
                    control.Font = new System.Drawing.Font("Segoe UI", 9F);
                }

                if (control.HasChildren)
                {
                    SetControlFont(control);
                }
            }
        }


        // LOAD STUDENTS
        private void LoadStudents(string search = "")
        {
            suppressSelectionFill = true;

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT StudentID, StudentNumber, FirstName,
                               LastName, MiddleName, Course, YearLevel,
                               Section, Contact, Email
                        FROM Students
                        WHERE StudentNumber LIKE @search
                           OR FirstName LIKE @search
                           OR LastName LIKE @search
                        ORDER BY StudentID DESC";

                    using (SQLiteDataAdapter adapter =
                        new SQLiteDataAdapter(query, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "@search", "%" + search + "%");

                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvStudents.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load students: " + ex.Message);
            }
            finally
            {
                ClearInputs();

                // Stay suppressed until the user picks a row. DataGridView
                // raises SelectionChanged when it first displays, which
                // would otherwise fill the empty inputs.
                suppressSelectionFill = true;
            }
        }

        // ADD STUDENT
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtStudentID.Text.Trim() == "" ||
                txtFirstName.Text.Trim() == "" ||
                txtLastName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the Student ID, First Name, and Last Name.");

                return;
            }

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO Students
                        (StudentNumber, FirstName, LastName, MiddleName,
                         Course, YearLevel, Section, Contact, Email)
                        VALUES
                        (@number, @first, @last, @middle,
                         @course, @year, @section, @contact, @email)";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        AddStudentParameters(command);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student added successfully!");

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to add student. Check that the Student ID is not already registered.\n\n"
                    + ex.Message);
            }
        }

        // UPDATE STUDENT
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to update.");
                return;
            }

            if (txtStudentID.Text.Trim() == "" ||
                txtFirstName.Text.Trim() == "" ||
                txtLastName.Text.Trim() == "")
            {
                MessageBox.Show("Please complete the required fields.");
                return;
            }

            try
            {
                int id = Convert.ToInt32(
                    dgvStudents.SelectedRows[0]
                    .Cells["dbStudentID"].Value);

                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE Students SET
                        StudentNumber = @number,
                        FirstName = @first,
                        LastName = @last,
                        MiddleName = @middle,
                        Course = @course,
                        YearLevel = @year,
                        Section = @section,
                        Contact = @contact,
                        Email = @email
                        WHERE StudentID = @id";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        AddStudentParameters(command);

                        command.Parameters.AddWithValue("@id", id);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student updated successfully!");

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update student: " + ex.Message);
            }
        }

        // DELETE STUDENT
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(
                    dgvStudents.SelectedRows[0]
                    .Cells["dbStudentID"].Value);

                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM Students WHERE StudentID = @id";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student deleted successfully!");

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete student. This student may have existing borrowing records.\n\n"
                    + ex.Message);
            }
        }

        // SEARCH STUDENT
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStudents(txtSearch.Text.Trim());
        }

        // CLEAR FIELDS
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            ClearInputs();
            txtStudentID.Focus();
        }

        private void ClearInputs()
        {
            txtStudentID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtMiddleName.Clear();
            txtCourse.Clear();
            txtYearLevel.Clear();
            txtSection.Clear();
            txtContact.Clear();
            txtEmail.Clear();

            dgvStudents.ClearSelection();

            // Only the ID field is auto-filled for a new record.
            txtStudentID.Text = GetNextStudentNumber();
        }

        private string GetNextStudentNumber()
        {
            string prefix = "2026-";
            int digits = 4;
            int lastNumber = 0;

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    using (SQLiteCommand command =
                        new SQLiteCommand(
                            "SELECT StudentNumber FROM Students " +
                            "ORDER BY StudentID DESC LIMIT 1",
                            connection))
                    {
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            string last = result.ToString();
                            int dash = last.LastIndexOf('-');

                            if (dash >= 0)
                            {
                                prefix = last.Substring(0, dash + 1);

                                string suffix = last.Substring(dash + 1);
                                if (suffix.Length > 0)
                                    digits = suffix.Length;

                                int.TryParse(suffix, out lastNumber);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Keep the default prefix if the database is unavailable.
            }

            return prefix + (lastNumber + 1).ToString("D" + digits);
        }

        private void dgvStudents_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            suppressSelectionFill = false;
            dgvStudents_SelectionChanged(sender, e);
        }

        private void dgvStudents_KeyUp(
            object sender, KeyEventArgs e)
        {
            suppressSelectionFill = false;
            dgvStudents_SelectionChanged(sender, e);
        }

        // SELECT STUDENT FROM TABLE
        private void dgvStudents_SelectionChanged(
            object sender, EventArgs e)
        {
            if (suppressSelectionFill)
                return;

            if (dgvStudents.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dgvStudents.SelectedRows[0];

            if (row.Cells["StudentID"].Value == null)
                return;

            txtStudentID.Text =
                Convert.ToString(row.Cells["StudentID"].Value);

            txtFirstName.Text =
                Convert.ToString(row.Cells["FirstName"].Value);

            txtLastName.Text =
                Convert.ToString(row.Cells["LastName"].Value);

            txtMiddleName.Text =
                Convert.ToString(row.Cells["MiddleName"].Value);

            txtCourse.Text =
                Convert.ToString(row.Cells["Course"].Value);

            txtYearLevel.Text =
                Convert.ToString(row.Cells["YearLevel"].Value);

            txtSection.Text =
                Convert.ToString(row.Cells["Section"].Value);

            txtContact.Text =
                Convert.ToString(row.Cells["Contact"].Value);

            txtEmail.Text =
                Convert.ToString(row.Cells["Email"].Value);
        }

        // REUSABLE STUDENT PARAMETERS
        private void AddStudentParameters(SQLiteCommand command)
        {
            command.Parameters.AddWithValue(
                "@number", txtStudentID.Text.Trim());

            command.Parameters.AddWithValue(
                "@first", txtFirstName.Text.Trim());

            command.Parameters.AddWithValue(
                "@last", txtLastName.Text.Trim());

            command.Parameters.AddWithValue(
                "@middle", txtMiddleName.Text.Trim());

            command.Parameters.AddWithValue(
                "@course", txtCourse.Text.Trim());

            command.Parameters.AddWithValue(
                "@year", txtYearLevel.Text.Trim());

            command.Parameters.AddWithValue(
                "@section", txtSection.Text.Trim());

            command.Parameters.AddWithValue(
                "@contact", txtContact.Text.Trim());

            command.Parameters.AddWithValue(
                "@email", txtEmail.Text.Trim());
        }

        // SIDEBAR NAVIGATION

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Form2 dashboard = new Form2();
            dashboard.Show();
            this.Hide();
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            // Already on Students form
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            Form4 staff = new Form4();
            staff.Show();
            this.Hide();
        }

        private void btnEquipment_Click(object sender, EventArgs e)
        {
            Form5 equipment = new Form5();
            equipment.Show();
            this.Hide();
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            Form6 borrow = new Form6();
            borrow.Show();
            this.Hide();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {

        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            Form8 reports = new Form8();
            reports.Show();
            this.Hide();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            Form9 settings = new Form9();
            settings.Show();
            this.Hide();
        }

        private void btnUserMng_Click(object sender, EventArgs e)
        {
            Form10 usermng = new Form10();
            usermng.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LogoutHelper.Logout();
        }
    }
}
