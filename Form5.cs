
using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form5 : AppForm
    {
        // Prevents loading the grid from filling the input fields.
        private bool suppressSelectionFill = false;

        public Form5()
        {
            InitializeComponent();

            // Connect buttons to their functions
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            btnLogout.Click += btnLogout_Click;

            // Configure DataGridView
            dgvEquipment.AutoGenerateColumns = false;

            EquipmentID.DataPropertyName = "EquipmentCode";
            EquipmentName.DataPropertyName = "EquipmentName";
            Category.DataPropertyName = "Category";
            Description.DataPropertyName = "Description";
            Quantity.DataPropertyName = "Quantity";
            AvailableQuantity.DataPropertyName = "AvailableQuantity";
            Condition.DataPropertyName = "EquipmentCondition";
            Location.DataPropertyName = "Location";

            // Hidden database ID column
            if (!dgvEquipment.Columns.Contains("dbEquipmentID"))
            {
                DataGridViewTextBoxColumn hiddenID =
                    new DataGridViewTextBoxColumn();

                hiddenID.Name = "dbEquipmentID";
                hiddenID.DataPropertyName = "EquipmentID";
                hiddenID.Visible = false;

                dgvEquipment.Columns.Add(hiddenID);
            }

            dgvEquipment.SelectionChanged += dgvEquipment_SelectionChanged;

            // Only fill the inputs after the user selects a row.
            dgvEquipment.CellClick += dgvEquipment_CellClick;
            dgvEquipment.KeyUp += dgvEquipment_KeyUp;

            LoadEquipment();
        }

        // =====================================
        // LOAD EQUIPMENT
        // =====================================

        private void LoadEquipment(string search = "")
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
                            EquipmentID,
                            EquipmentCode,
                            EquipmentName,
                            Category,
                            Description,
                            Quantity,
                            AvailableQuantity,
                            EquipmentCondition,
                            Location
                        FROM Equipment
                        WHERE EquipmentCode LIKE @search
                           OR EquipmentName LIKE @search
                           OR Category LIKE @search
                        ORDER BY EquipmentID DESC";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@search", "%" + search + "%");

                        using (SQLiteDataAdapter adapter =
                            new SQLiteDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            dgvEquipment.DataSource = table;
                        }
                    }
                }

                lblRecords.Text =
                    "Equipment Records (" +
                    dgvEquipment.Rows.Count + ")";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading equipment: " + ex.Message,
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

        // =====================================
        // VALIDATE INPUTS
        // =====================================

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtEquipmentID.Text))
            {
                MessageBox.Show("Please enter an Equipment ID.");
                txtEquipmentID.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEquipmentName.Text))
            {
                MessageBox.Show("Please enter the Equipment Name.");
                txtEquipmentName.Focus();
                return false;
            }

            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Category.");
                cmbCategory.Focus();
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity)
                || quantity < 0)
            {
                MessageBox.Show(
                    "Please enter a valid Quantity (0 or higher).");
                txtQuantity.Focus();
                return false;
            }

            if (!int.TryParse(
                txtAvailableQuantity.Text, out int availableQuantity)
                || availableQuantity < 0)
            {
                MessageBox.Show(
                    "Please enter a valid Available Quantity.");
                txtAvailableQuantity.Focus();
                return false;
            }

            if (availableQuantity > quantity)
            {
                MessageBox.Show(
                    "Available Quantity cannot exceed Total Quantity.");
                txtAvailableQuantity.Focus();
                return false;
            }

            if (cmbCondition.SelectedIndex == -1)
            {
                MessageBox.Show("Please select the Equipment Condition.");
                cmbCondition.Focus();
                return false;
            }

            return true;
        }

        // =====================================
        // ADD EQUIPMENT
        // =====================================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO Equipment
                        (
                            EquipmentCode,
                            EquipmentName,
                            Category,
                            Description,
                            Quantity,
                            AvailableQuantity,
                            EquipmentCondition,
                            Location
                        )
                        VALUES
                        (
                            @code,
                            @name,
                            @category,
                            @description,
                            @quantity,
                            @available,
                            @condition,
                            @location
                        )";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        AddEquipmentParameters(command);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Equipment added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadEquipment();
                ClearFields();
            }
            catch (SQLiteException ex)
            {
                if (ex.Message.Contains("UNIQUE"))
                {
                    MessageBox.Show(
                        "This Equipment ID already exists.");
                }
                else
                {
                    MessageBox.Show(
                        "Database Error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding equipment: " + ex.Message);
            }
        }

        // =====================================
        // UPDATE EQUIPMENT
        // =====================================

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an equipment record first.");
                return;
            }

            if (!ValidateInputs())
                return;

            try
            {
                int databaseID = Convert.ToInt32(
                    dgvEquipment.SelectedRows[0]
                    .Cells["dbEquipmentID"].Value);

                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE Equipment
                        SET
                            EquipmentCode = @code,
                            EquipmentName = @name,
                            Category = @category,
                            Description = @description,
                            Quantity = @quantity,
                            AvailableQuantity = @available,
                            EquipmentCondition = @condition,
                            Location = @location
                        WHERE EquipmentID = @id";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        AddEquipmentParameters(command);

                        command.Parameters.AddWithValue(
                            "@id", databaseID);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Equipment updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadEquipment();
                ClearFields();
            }
            catch (SQLiteException ex)
            {
                if (ex.Message.Contains("UNIQUE"))
                {
                    MessageBox.Show(
                        "This Equipment ID is already being used.");
                }
                else
                {
                    MessageBox.Show(
                        "Database Error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating equipment: " + ex.Message);
            }
        }

        // =====================================
        // DELETE EQUIPMENT
        // =====================================

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an equipment record first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this equipment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int databaseID = Convert.ToInt32(
                    dgvEquipment.SelectedRows[0]
                    .Cells["dbEquipmentID"].Value);

                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM Equipment WHERE EquipmentID = @id";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@id", databaseID);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Equipment deleted successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadEquipment();
                ClearFields();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show(
                    "This equipment cannot be deleted because it may " +
                    "already be linked to borrowing records.\n\n" +
                    ex.Message,
                    "Unable to Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting equipment: " + ex.Message);
            }
        }

        // =====================================
        // SEARCH EQUIPMENT
        // =====================================

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadEquipment(txtSearch.Text.Trim());
        }

        // =====================================
        // CLEAR BUTTON
        // =====================================

        private void btnClear_Click(object sender, EventArgs e)
        {
            LoadEquipment();
            ClearFields();
        }

        private void ClearFields()
        {
            ClearInputs();
            txtSearch.Clear();
        }

        private void ClearInputs()
        {
            txtEquipmentID.Clear();
            txtEquipmentName.Clear();
            txtDescription.Clear();
            txtQuantity.Clear();
            txtAvailableQuantity.Clear();
            txtLocation.Clear();

            cmbCategory.SelectedIndex = -1;
            cmbCondition.SelectedIndex = -1;

            dgvEquipment.ClearSelection();
            dgvEquipment.CurrentCell = null;

            // Only the ID field is auto-filled for a new record.
            txtEquipmentID.Text = GetNextEquipmentCode();
        }

        private string GetNextEquipmentCode()
        {
            string prefix = "EQ-";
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
                            "SELECT EquipmentCode FROM Equipment " +
                            "ORDER BY EquipmentID DESC LIMIT 1",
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

        // =====================================
        // SELECT EQUIPMENT FROM DATAGRIDVIEW
        // =====================================

        private void dgvEquipment_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            suppressSelectionFill = false;
            dgvEquipment_SelectionChanged(sender, e);
        }

        private void dgvEquipment_KeyUp(
            object sender, KeyEventArgs e)
        {
            suppressSelectionFill = false;
            dgvEquipment_SelectionChanged(sender, e);
        }

        private void dgvEquipment_SelectionChanged(
            object sender, EventArgs e)
        {
            if (suppressSelectionFill)
                return;

            if (dgvEquipment.SelectedRows.Count == 0)
                return;

            DataGridViewRow row =
                dgvEquipment.SelectedRows[0];

            if (row.Cells["EquipmentID"].Value == null)
                return;

            txtEquipmentID.Text =
                row.Cells["EquipmentID"].Value.ToString();

            txtEquipmentName.Text =
                row.Cells["EquipmentName"].Value?.ToString();

            cmbCategory.Text =
                row.Cells["Category"].Value?.ToString();

            txtDescription.Text =
                row.Cells["Description"].Value?.ToString();

            txtQuantity.Text =
                row.Cells["Quantity"].Value?.ToString();

            txtAvailableQuantity.Text =
                row.Cells["AvailableQuantity"].Value?.ToString();

            cmbCondition.Text =
                row.Cells["Condition"].Value?.ToString();

            txtLocation.Text =
                row.Cells["Location"].Value?.ToString();
        }

        // =====================================
        // EQUIPMENT PARAMETERS
        // =====================================

        private void AddEquipmentParameters(SQLiteCommand command)
        {
            command.Parameters.AddWithValue(
                "@code", txtEquipmentID.Text.Trim());

            command.Parameters.AddWithValue(
                "@name", txtEquipmentName.Text.Trim());

            command.Parameters.AddWithValue(
                "@category", cmbCategory.Text);

            command.Parameters.AddWithValue(
                "@description", txtDescription.Text.Trim());

            command.Parameters.AddWithValue(
                "@quantity", int.Parse(txtQuantity.Text));

            command.Parameters.AddWithValue(
                "@available", int.Parse(txtAvailableQuantity.Text));

            command.Parameters.AddWithValue(
                "@condition", cmbCondition.Text);

            command.Parameters.AddWithValue(
                "@location", txtLocation.Text.Trim());
        }

        // =====================================
        // SIDEBAR NAVIGATION
        // =====================================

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
            Form4 staff = new Form4();
            staff.Show();
            this.Hide();
        }

        private void btnEquipment_Click(object sender, EventArgs e)
        {
            // Already on Equipment page.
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

        private void sidebar_Paint(object sender, PaintEventArgs e)
        {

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
