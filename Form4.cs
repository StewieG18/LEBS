
using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form4 : AppForm
    {
        // Prevents loading the grid from filling the input fields.
        private bool suppressSelectionFill = false;

        public Form4()
        {
            InitializeComponent();

            // Connect button events
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            btnLogout.Click += btnLogout_Click;

            // Configure DataGridView
            dgvStaff.AutoGenerateColumns = false;

            StaffID.DataPropertyName = "StaffNumber";
            FirstName.DataPropertyName = "FirstName";
            LastName.DataPropertyName = "LastName";
            MiddleName.DataPropertyName = "MiddleName";
            Position.DataPropertyName = "Position";
            Department.DataPropertyName = "Department";
            Contact.DataPropertyName = "Contact";
            Email.DataPropertyName = "Email";

            // Hidden database primary key
            DataGridViewTextBoxColumn dbStaffID =
                new DataGridViewTextBoxColumn();

            dbStaffID.Name = "dbStaffID";
            dbStaffID.DataPropertyName = "StaffID";
            dbStaffID.Visible = false;

            dgvStaff.Columns.Add(dbStaffID);

            dgvStaff.SelectionChanged += dgvStaff_SelectionChanged;

            // Only fill the inputs after the user selects a row.
            dgvStaff.CellClick += dgvStaff_CellClick;
            dgvStaff.KeyUp += dgvStaff_KeyUp;

            LoadStaff();
        }

        // LOAD STAFF RECORDS
        private void LoadStaff(string searchText = "")
        {
            suppressSelectionFill = true;

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            StaffID,
                            StaffNumber,
                            FirstName,
                            LastName,
                            MiddleName,
                            Position,
                            Department,
                            Contact,
                            Email
                        FROM Staff
                        WHERE StaffNumber LIKE @search
                           OR FirstName LIKE @search
                           OR LastName LIKE @search
                        ORDER BY StaffID DESC";

                    using (SQLiteDataAdapter adapter =
                        new SQLiteDataAdapter(query, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "@search", "%" + searchText + "%");

                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvStaff.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load staff records.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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

        // ADD STAFF
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtStaffID.Text.Trim() == "" ||
                txtFirstName.Text.Trim() == "" ||
                txtLastName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter Staff ID, First Name, and Last Name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO Staff
                        (StaffNumber, FirstName, LastName, MiddleName,
                         Position, Department, Contact, Email)
                        VALUES
                        (@StaffNumber, @FirstName, @LastName, @MiddleName,
                         @Position, @Department, @Contact, @Email)";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        AddStaffParameters(command);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Staff member added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadStaff();
                ClearFields();
            }
            catch (SQLiteException ex)
            {
                if (ex.Message.Contains("UNIQUE"))
                {
                    MessageBox.Show(
                        "This Staff ID already exists. Please use another Staff ID.",
                        "Duplicate Staff ID",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Unable to add staff member.\n\n" + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // UPDATE STAFF
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a staff record to update.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (txtStaffID.Text.Trim() == "" ||
                txtFirstName.Text.Trim() == "" ||
                txtLastName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Staff ID, First Name, and Last Name are required.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int staffID = Convert.ToInt32(
                dgvStaff.SelectedRows[0].Cells["dbStaffID"].Value);

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE Staff SET
                            StaffNumber = @StaffNumber,
                            FirstName = @FirstName,
                            LastName = @LastName,
                            MiddleName = @MiddleName,
                            Position = @Position,
                            Department = @Department,
                            Contact = @Contact,
                            Email = @Email
                        WHERE StaffID = @StaffID";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        AddStaffParameters(command);

                        command.Parameters.AddWithValue(
                            "@StaffID", staffID);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Staff record updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadStaff();
                ClearFields();
            }
            catch (SQLiteException ex)
            {
                if (ex.Message.Contains("UNIQUE"))
                {
                    MessageBox.Show(
                        "This Staff ID is already assigned to another staff member.",
                        "Duplicate Staff ID",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Unable to update staff record.\n\n" + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // DELETE STAFF
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a staff record to delete.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this staff member?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            int staffID = Convert.ToInt32(
                dgvStaff.SelectedRows[0].Cells["dbStaffID"].Value);

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM Staff WHERE StaffID = @StaffID";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@StaffID", staffID);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Staff member deleted successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadStaff();
                ClearFields();
            }
            catch (SQLiteException ex)
            {
                if (ex.Message.Contains("FOREIGN KEY"))
                {
                    MessageBox.Show(
                        "This staff member cannot be deleted because they are linked to existing borrowing or return records.",
                        "Cannot Delete Staff",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Unable to delete staff member.\n\n" + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // SEARCH STAFF
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStaff(txtSearch.Text.Trim());
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // CLEAR INPUT FIELDS
        private void ClearFields()
        {
            ClearInputs();
            txtSearch.Clear();
        }

        private void ClearInputs()
        {
            txtStaffID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtMiddleName.Clear();
            txtPosition.Clear();
            txtDepartment.Clear();
            txtContact.Clear();
            txtEmail.Clear();

            dgvStaff.ClearSelection();
            dgvStaff.CurrentCell = null;

            // Only the ID field is auto-filled for a new record.
            txtStaffID.Text = GetNextStaffNumber();
        }

        private string GetNextStaffNumber()
        {
            string prefix = "STF-";
            int digits = 3;
            int lastNumber = 0;

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    using (SQLiteCommand command =
                        new SQLiteCommand(
                            "SELECT StaffNumber FROM Staff " +
                            "ORDER BY StaffID DESC LIMIT 1",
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

        private void dgvStaff_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            suppressSelectionFill = false;
            dgvStaff_SelectionChanged(sender, e);
        }

        private void dgvStaff_KeyUp(
            object sender, KeyEventArgs e)
        {
            suppressSelectionFill = false;
            dgvStaff_SelectionChanged(sender, e);
        }

        // FILL INPUTS WHEN A ROW IS SELECTED
        private void dgvStaff_SelectionChanged(object sender, EventArgs e)
        {
            if (suppressSelectionFill)
                return;

            if (dgvStaff.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvStaff.SelectedRows[0];

                txtStaffID.Text =
                    Convert.ToString(row.Cells["StaffID"].Value);

                txtFirstName.Text =
                    Convert.ToString(row.Cells["FirstName"].Value);

                txtLastName.Text =
                    Convert.ToString(row.Cells["LastName"].Value);

                txtMiddleName.Text =
                    Convert.ToString(row.Cells["MiddleName"].Value);

                txtPosition.Text =
                    Convert.ToString(row.Cells["Position"].Value);

                txtDepartment.Text =
                    Convert.ToString(row.Cells["Department"].Value);

                txtContact.Text =
                    Convert.ToString(row.Cells["Contact"].Value);

                txtEmail.Text =
                    Convert.ToString(row.Cells["Email"].Value);
            }
        }

        // STAFF INPUT PARAMETERS
        private void AddStaffParameters(SQLiteCommand command)
        {
            command.Parameters.AddWithValue(
                "@StaffNumber", txtStaffID.Text.Trim());

            command.Parameters.AddWithValue(
                "@FirstName", txtFirstName.Text.Trim());

            command.Parameters.AddWithValue(
                "@LastName", txtLastName.Text.Trim());

            command.Parameters.AddWithValue(
                "@MiddleName", txtMiddleName.Text.Trim());

            command.Parameters.AddWithValue(
                "@Position", txtPosition.Text.Trim());

            command.Parameters.AddWithValue(
                "@Department", txtDepartment.Text.Trim());

            command.Parameters.AddWithValue(
                "@Contact", txtContact.Text.Trim());

            command.Parameters.AddWithValue(
                "@Email", txtEmail.Text.Trim());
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
            Form3 students = new Form3();
            students.Show();
            this.Hide();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            // Already on the Staff page.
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