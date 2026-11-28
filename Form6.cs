
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form6 : AppForm
    {
        private int selectedStudentID = 0;
        private int selectedEquipmentID = 0;
        private int selectedBorrowID = 0;
        private int selectedReturnBorrowID = 0;

        private bool settingStudentSelection = false;
        private bool settingEquipmentSelection = false;

        private ListBox studentSuggestions;
        private ListBox equipmentSuggestions;

        public Form6()
        {
            InitializeComponent();

            InitializeAutocomplete();

            txtStudentID.TextChanged += txtStudentID_TextChanged;
            txtStudentName.TextChanged += txtStudentName_TextChanged;

            txtEquipmentID.TextChanged += txtEquipmentID_TextChanged;
            txtEquipmentName.TextChanged += txtEquipmentName_TextChanged;

            LoadBorrowRecords();
            ClearBorrowFields();
            ClearReturnFields();
        }

        // ==========================================
        // AUTOCOMPLETE INITIALIZATION
        // ==========================================

        private void InitializeAutocomplete()
        {
            studentSuggestions = new ListBox();
            studentSuggestions.Visible = false;
            studentSuggestions.Height = 120;
            studentSuggestions.Font = new Font("Segoe UI", 9F);

            equipmentSuggestions = new ListBox();
            equipmentSuggestions.Visible = false;
            equipmentSuggestions.Height = 120;
            equipmentSuggestions.Font = new Font("Segoe UI", 9F);

            // Add suggestions to the same GroupBox as the input fields.
            grpBorrowDetails.Controls.Add(studentSuggestions);
            grpBorrowDetails.Controls.Add(equipmentSuggestions);

            studentSuggestions.BringToFront();
            equipmentSuggestions.BringToFront();

            studentSuggestions.Click += studentSuggestions_Click;
            equipmentSuggestions.Click += equipmentSuggestions_Click;
        }

        // ==========================================
        // STUDENT AUTOCOMPLETE
        // ==========================================

        private void txtStudentID_TextChanged(object sender, EventArgs e)
        {
            if (settingStudentSelection)
                return;

            selectedStudentID = 0;

            settingStudentSelection = true;
            txtStudentName.Clear();
            settingStudentSelection = false;

            if (!string.IsNullOrWhiteSpace(txtStudentID.Text))
                LoadStudentSuggestions(txtStudentID.Text);
            else
                studentSuggestions.Visible = false;
        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {
            if (settingStudentSelection)
                return;

            selectedStudentID = 0;

            settingStudentSelection = true;
            txtStudentID.Clear();
            settingStudentSelection = false;

            if (!string.IsNullOrWhiteSpace(txtStudentName.Text))
                LoadStudentSuggestions(txtStudentName.Text);
            else
                studentSuggestions.Visible = false;
        }

        private void LoadStudentSuggestions(string search)
        {
            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            StudentID,
                            StudentNumber,
                            FirstName,
                            COALESCE(MiddleName, '') AS MiddleName,
                            LastName
                        FROM Students
                        WHERE Status = 'Active'
                        AND (
                            StudentNumber LIKE @search
                            OR FirstName LIKE @search
                            OR MiddleName LIKE @search
                            OR LastName LIKE @search
                            OR (FirstName || ' ' || LastName) LIKE @search
                            OR (FirstName || ' ' ||
                                COALESCE(MiddleName || ' ', '') ||
                                LastName) LIKE @search
                        )
                        ORDER BY FirstName
                        LIMIT 8;";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@search", "%" + search + "%");

                        DataTable table = new DataTable();

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }

                        table.Columns.Add("Suggestion", typeof(string));

                        foreach (DataRow row in table.Rows)
                        {
                            string fullName = row["FirstName"].ToString() + " " +
                                row["MiddleName"].ToString() + " " +
                                row["LastName"].ToString();

                            fullName = fullName.Trim();

                            row["Suggestion"] =
                                row["StudentNumber"].ToString() + " - " + fullName;
                        }

                        studentSuggestions.DataSource = null;
                        studentSuggestions.DisplayMember = "Suggestion";
                        studentSuggestions.ValueMember = "StudentID";
                        studentSuggestions.DataSource = table;

                        TextBox activeTextBox = !string.IsNullOrWhiteSpace(txtStudentID.Text)
                        ? txtStudentID
                        : txtStudentName;

                        studentSuggestions.Location = new Point(
                            activeTextBox.Left,
                            activeTextBox.Bottom
                        );

                        studentSuggestions.Width = activeTextBox.Width;
                        studentSuggestions.Height = 120;

                        studentSuggestions.BringToFront();
                        studentSuggestions.Visible = table.Rows.Count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load student suggestions: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void studentSuggestions_Click(object sender, EventArgs e)
        {
            if (studentSuggestions.SelectedItem == null)
                return;

            DataRowView row = studentSuggestions.SelectedItem as DataRowView;

            if (row == null)
                return;

            settingStudentSelection = true;

            selectedStudentID = Convert.ToInt32(row["StudentID"]);

            txtStudentID.Text = row["StudentNumber"].ToString();

            txtStudentName.Text =
                (row["FirstName"].ToString() + " " +
                 row["MiddleName"].ToString() + " " +
                 row["LastName"].ToString()).Trim();

            settingStudentSelection = false;

            studentSuggestions.Visible = false;

            // Student selection changes only student fields.
        }

        // ==========================================
        // EQUIPMENT AUTOCOMPLETE
        // ==========================================

        private void txtEquipmentID_TextChanged(object sender, EventArgs e)
        {
            if (settingEquipmentSelection)
                return;

            selectedEquipmentID = 0;

            settingEquipmentSelection = true;
            txtEquipmentName.Clear();
            settingEquipmentSelection = false;

            if (!string.IsNullOrWhiteSpace(txtEquipmentID.Text))
                LoadEquipmentSuggestions(txtEquipmentID.Text);
            else
                equipmentSuggestions.Visible = false;
        }

        private void txtEquipmentName_TextChanged(object sender, EventArgs e)
        {
            if (settingEquipmentSelection)
                return;

            selectedEquipmentID = 0;

            settingEquipmentSelection = true;
            txtEquipmentID.Clear();
            settingEquipmentSelection = false;

            if (!string.IsNullOrWhiteSpace(txtEquipmentName.Text))
                LoadEquipmentSuggestions(txtEquipmentName.Text);
            else
                equipmentSuggestions.Visible = false;
        }

        private void LoadEquipmentSuggestions(string search)
        {
            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT
                    EquipmentID,
                    EquipmentCode,
                    EquipmentName,
                    AvailableQuantity
                FROM Equipment
                WHERE EquipmentCode LIKE @search
                   OR EquipmentName LIKE @search
                ORDER BY EquipmentName
                LIMIT 8;";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@search", "%" + search + "%");

                        DataTable table = new DataTable();

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }

                        // Create the suggestion text.
                        table.Columns.Add("Suggestion", typeof(string));

                        foreach (DataRow row in table.Rows)
                        {
                            row["Suggestion"] =
                                row["EquipmentCode"].ToString() + " - " +
                                row["EquipmentName"].ToString() +
                                " (Available: " +
                                row["AvailableQuantity"].ToString() + ")";
                        }

                        // IMPORTANT: Connect the results to the ListBox.
                        equipmentSuggestions.DataSource = null;
                        equipmentSuggestions.DisplayMember = "Suggestion";
                        equipmentSuggestions.ValueMember = "EquipmentID";
                        equipmentSuggestions.DataSource = table;

                        // Position the suggestion list below the active textbox.
                        TextBox activeTextBox = !string.IsNullOrWhiteSpace(txtEquipmentID.Text)
                            ? txtEquipmentID
                            : txtEquipmentName;

                        equipmentSuggestions.Location = new Point(
                            activeTextBox.Left,
                            activeTextBox.Bottom
                        );

                        equipmentSuggestions.Width = activeTextBox.Width;
                        equipmentSuggestions.Height = 120;

                        equipmentSuggestions.BringToFront();
                        equipmentSuggestions.Visible = table.Rows.Count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load equipment suggestions: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void equipmentSuggestions_Click(object sender, EventArgs e)
        {
            if (equipmentSuggestions.SelectedItem == null)
                return;

            DataRowView row = equipmentSuggestions.SelectedItem as DataRowView;

            if (row == null)
                return;

            settingEquipmentSelection = true;

            selectedEquipmentID = Convert.ToInt32(row["EquipmentID"]);

            txtEquipmentID.Text = row["EquipmentCode"].ToString();
            txtEquipmentName.Text = row["EquipmentName"].ToString();

            settingEquipmentSelection = false;

            equipmentSuggestions.Visible = false;

            // Equipment selection changes only equipment fields.
        }

        // ==========================================
        // BORROW EQUIPMENT
        // ==========================================

        private void btnBorrowEquipment_Click(object sender, EventArgs e)
        {
            int quantity;

            if (selectedStudentID <= 0)
            {
                MessageBox.Show("Please select a valid student from the suggestions.");
                return;
            }

            if (selectedEquipmentID <= 0)
            {
                MessageBox.Show("Please select valid equipment from the suggestions.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid borrowing quantity.");
                return;
            }

            if (dtpReturnDate.Value.Date < dtpBorrowDate.Value.Date)
            {
                MessageBox.Show("Expected return date cannot be earlier than borrow date.");
                return;
            }

            using (SQLiteConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                using (SQLiteTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int availableQuantity = 0;

                        string stockQuery = @"
                            SELECT AvailableQuantity
                            FROM Equipment
                            WHERE EquipmentID = @equipmentID;";

                        using (SQLiteCommand stockCommand =
                            new SQLiteCommand(stockQuery, connection, transaction))
                        {
                            stockCommand.Parameters.AddWithValue(
                                "@equipmentID", selectedEquipmentID);

                            object result = stockCommand.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                                throw new Exception("Selected equipment was not found.");

                            availableQuantity = Convert.ToInt32(result);
                        }

                        if (quantity > availableQuantity)
                        {
                            throw new Exception(
                                "Not enough available stock. Available quantity: " +
                                availableQuantity);
                        }

                        string insertQuery = @"
                            INSERT INTO BorrowRecords
                            (
                                StudentID,
                                EquipmentID,
                                Quantity,
                                BorrowDate,
                                ExpectedReturnDate,
                                Status
                            )
                            VALUES
                            (
                                @studentID,
                                @equipmentID,
                                @quantity,
                                @borrowDate,
                                @returnDate,
                                'Borrowed'
                            );";

                        using (SQLiteCommand insertCommand =
                            new SQLiteCommand(insertQuery, connection, transaction))
                        {
                            insertCommand.Parameters.AddWithValue(
                                "@studentID", selectedStudentID);

                            insertCommand.Parameters.AddWithValue(
                                "@equipmentID", selectedEquipmentID);

                            insertCommand.Parameters.AddWithValue(
                                "@quantity", quantity);

                            insertCommand.Parameters.AddWithValue(
                                "@borrowDate", dtpBorrowDate.Value.ToString("yyyy-MM-dd"));

                            insertCommand.Parameters.AddWithValue(
                                "@returnDate", dtpReturnDate.Value.ToString("yyyy-MM-dd"));

                            insertCommand.ExecuteNonQuery();
                        }

                        string updateStock = @"
                            UPDATE Equipment
                            SET AvailableQuantity = AvailableQuantity - @quantity
                            WHERE EquipmentID = @equipmentID;";

                        using (SQLiteCommand stockUpdate =
                            new SQLiteCommand(updateStock, connection, transaction))
                        {
                            stockUpdate.Parameters.AddWithValue("@quantity", quantity);
                            stockUpdate.Parameters.AddWithValue(
                                "@equipmentID", selectedEquipmentID);

                            stockUpdate.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        MessageBox.Show(
                            "Equipment successfully borrowed!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadBorrowRecords();
                        ClearBorrowFields();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "Unable to process borrowing: " + ex.Message,
                            "Borrowing Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        // ==========================================
        // UPDATE BORROW RECORD
        // ==========================================

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBorrowID <= 0)
            {
                MessageBox.Show("Please select a borrowing record from the table first.");
                return;
            }

            if (selectedStudentID <= 0 || selectedEquipmentID <= 0)
            {
                MessageBox.Show("Please select a valid student and equipment.");
                return;
            }

            int newQuantity;

            if (!int.TryParse(txtQuantity.Text, out newQuantity) || newQuantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            if (dtpReturnDate.Value.Date < dtpBorrowDate.Value.Date)
            {
                MessageBox.Show("Expected return date cannot be earlier than borrow date.");
                return;
            }

            using (SQLiteConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                using (SQLiteTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int oldEquipmentID;
                        int oldQuantity;
                        string oldStatus;

                        string oldQuery = @"
                            SELECT EquipmentID, Quantity, Status
                            FROM BorrowRecords
                            WHERE BorrowID = @borrowID;";

                        using (SQLiteCommand command =
                            new SQLiteCommand(oldQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@borrowID", selectedBorrowID);

                            using (SQLiteDataReader reader = command.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception("Borrowing record not found.");

                                oldEquipmentID = Convert.ToInt32(reader["EquipmentID"]);
                                oldQuantity = Convert.ToInt32(reader["Quantity"]);
                                oldStatus = reader["Status"].ToString();
                            }
                        }

                        if (oldStatus != "Borrowed")
                        {
                            throw new Exception(
                                "Only borrowing records that have not been returned can be updated.");
                        }

                        string returnCheck = @"
                            SELECT COUNT(*)
                            FROM ReturnRecords
                            WHERE BorrowID = @borrowID;";

                        using (SQLiteCommand checkCommand =
                            new SQLiteCommand(returnCheck, connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@borrowID", selectedBorrowID);

                            if (Convert.ToInt32(checkCommand.ExecuteScalar()) > 0)
                                throw new Exception("This transaction already has return records.");
                        }

                        // Restore the original quantity first.
                        string restoreQuery = @"
                            UPDATE Equipment
                            SET AvailableQuantity = AvailableQuantity + @quantity
                            WHERE EquipmentID = @equipmentID;";

                        using (SQLiteCommand restoreCommand =
                            new SQLiteCommand(restoreQuery, connection, transaction))
                        {
                            restoreCommand.Parameters.AddWithValue("@quantity", oldQuantity);
                            restoreCommand.Parameters.AddWithValue("@equipmentID", oldEquipmentID);
                            restoreCommand.ExecuteNonQuery();
                        }

                        // Check the stock of the newly selected equipment.
                        string availableQuery = @"
                            SELECT AvailableQuantity
                            FROM Equipment
                            WHERE EquipmentID = @equipmentID;";

                        int available;

                        using (SQLiteCommand availableCommand =
                            new SQLiteCommand(availableQuery, connection, transaction))
                        {
                            availableCommand.Parameters.AddWithValue(
                                "@equipmentID", selectedEquipmentID);

                            object result = availableCommand.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                                throw new Exception("Selected equipment was not found.");

                            available = Convert.ToInt32(result);
                        }

                        if (newQuantity > available)
                            throw new Exception("Not enough available equipment stock.");

                        string updateQuery = @"
                            UPDATE BorrowRecords
                            SET StudentID = @studentID,
                                EquipmentID = @equipmentID,
                                Quantity = @quantity,
                                BorrowDate = @borrowDate,
                                ExpectedReturnDate = @returnDate
                            WHERE BorrowID = @borrowID;";

                        using (SQLiteCommand updateCommand =
                            new SQLiteCommand(updateQuery, connection, transaction))
                        {
                            updateCommand.Parameters.AddWithValue("@studentID", selectedStudentID);
                            updateCommand.Parameters.AddWithValue("@equipmentID", selectedEquipmentID);
                            updateCommand.Parameters.AddWithValue("@quantity", newQuantity);
                            updateCommand.Parameters.AddWithValue(
                                "@borrowDate", dtpBorrowDate.Value.ToString("yyyy-MM-dd"));
                            updateCommand.Parameters.AddWithValue(
                                "@returnDate", dtpReturnDate.Value.ToString("yyyy-MM-dd"));
                            updateCommand.Parameters.AddWithValue("@borrowID", selectedBorrowID);

                            updateCommand.ExecuteNonQuery();
                        }

                        string deductQuery = @"
                            UPDATE Equipment
                            SET AvailableQuantity = AvailableQuantity - @quantity
                            WHERE EquipmentID = @equipmentID;";

                        using (SQLiteCommand deductCommand =
                            new SQLiteCommand(deductQuery, connection, transaction))
                        {
                            deductCommand.Parameters.AddWithValue("@quantity", newQuantity);
                            deductCommand.Parameters.AddWithValue(
                                "@equipmentID", selectedEquipmentID);

                            deductCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        MessageBox.Show("Borrowing record successfully updated.");

                        LoadBorrowRecords();
                        ClearBorrowFields();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "Unable to update record: " + ex.Message,
                            "Update Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        // ==========================================
        // CANCEL BORROW RECORD
        // ==========================================

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (selectedBorrowID <= 0)
            {
                MessageBox.Show("Please select a borrowing record first.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to cancel this borrowing transaction?",
                "Confirm Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (answer != DialogResult.Yes)
                return;

            using (SQLiteConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                using (SQLiteTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int equipmentID;
                        int quantity;
                        string status;

                        string query = @"
                            SELECT EquipmentID, Quantity, Status
                            FROM BorrowRecords
                            WHERE BorrowID = @borrowID;";

                        using (SQLiteCommand command =
                            new SQLiteCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@borrowID", selectedBorrowID);

                            using (SQLiteDataReader reader = command.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception("Borrowing record not found.");

                                equipmentID = Convert.ToInt32(reader["EquipmentID"]);
                                quantity = Convert.ToInt32(reader["Quantity"]);
                                status = reader["Status"].ToString();
                            }
                        }

                        if (status != "Borrowed")
                            throw new Exception("Only active borrowing records can be cancelled.");

                        string returnCheck = @"
                            SELECT COUNT(*)
                            FROM ReturnRecords
                            WHERE BorrowID = @borrowID;";

                        using (SQLiteCommand checkCommand =
                            new SQLiteCommand(returnCheck, connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@borrowID", selectedBorrowID);

                            if (Convert.ToInt32(checkCommand.ExecuteScalar()) > 0)
                                throw new Exception("This transaction already has return records.");
                        }

                        string updateStatus = @"
                            UPDATE BorrowRecords
                            SET Status = 'Rejected'
                            WHERE BorrowID = @borrowID;";

                        using (SQLiteCommand command =
                            new SQLiteCommand(updateStatus, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@borrowID", selectedBorrowID);
                            command.ExecuteNonQuery();
                        }

                        string restoreStock = @"
                            UPDATE Equipment
                            SET AvailableQuantity = AvailableQuantity + @quantity
                            WHERE EquipmentID = @equipmentID;";

                        using (SQLiteCommand command =
                            new SQLiteCommand(restoreStock, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@quantity", quantity);
                            command.Parameters.AddWithValue("@equipmentID", equipmentID);
                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        MessageBox.Show("Borrowing transaction cancelled successfully.");

                        LoadBorrowRecords();
                        ClearBorrowFields();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "Unable to cancel transaction: " + ex.Message,
                            "Cancellation Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        // ==========================================
        // CLEAR BORROW FIELDS
        // ==========================================

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearBorrowFields();
        }

        private void ClearBorrowFields()
        {
            settingStudentSelection = true;
            settingEquipmentSelection = true;

            selectedStudentID = 0;
            selectedEquipmentID = 0;
            selectedBorrowID = 0;

            txtBorrowID.Text = "Auto-generated";

            txtStudentID.Clear();
            txtStudentName.Clear();

            txtEquipmentID.Clear();
            txtEquipmentName.Clear();

            txtQuantity.Clear();

            dtpBorrowDate.Value = DateTime.Today;
            dtpReturnDate.Value = DateTime.Today.AddDays(7);

            settingStudentSelection = false;
            settingEquipmentSelection = false;

            if (studentSuggestions != null)
                studentSuggestions.Visible = false;

            if (equipmentSuggestions != null)
                equipmentSuggestions.Visible = false;
        }

        // ==========================================
        // PROCESS EQUIPMENT RETURN
        // ==========================================

        private void btnProcessReturn_Click(object sender, EventArgs e)
        {
            if (selectedReturnBorrowID <= 0)
            {
                MessageBox.Show("Please search for a borrowing transaction first.");
                return;
            }

            int quantityReturning;

            if (!int.TryParse(txtQuantityReturning.Text, out quantityReturning) ||
                quantityReturning <= 0)
            {
                MessageBox.Show("Enter a valid return quantity.");
                return;
            }

            int remaining = Convert.ToInt32(txtRemainingQuantity.Text);

            if (quantityReturning > remaining)
            {
                MessageBox.Show(
                    "You cannot return more than the remaining quantity of " +
                    remaining + ".");
                return;
            }

            string condition = cmbCondition.SelectedItem.ToString();

            using (SQLiteConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                using (SQLiteTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int equipmentID;
                        int borrowedQuantity;
                        int alreadyReturned;
                        string status;

                        string borrowQuery = @"
                            SELECT
                                B.EquipmentID,
                                B.Quantity,
                                B.Status,
                                COALESCE(
                                    (SELECT SUM(R.QuantityReturned)
                                     FROM ReturnRecords R
                                     WHERE R.BorrowID = B.BorrowID), 0
                                ) AS AlreadyReturned
                            FROM BorrowRecords B
                            WHERE B.BorrowID = @borrowID;";

                        using (SQLiteCommand command =
                            new SQLiteCommand(borrowQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@borrowID", selectedReturnBorrowID);

                            using (SQLiteDataReader reader = command.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception("Borrowing transaction not found.");

                                equipmentID = Convert.ToInt32(reader["EquipmentID"]);
                                borrowedQuantity = Convert.ToInt32(reader["Quantity"]);
                                alreadyReturned = Convert.ToInt32(reader["AlreadyReturned"]);
                                status = reader["Status"].ToString();
                            }
                        }

                        if (status != "Borrowed" && status != "Partially Returned")
                            throw new Exception("This borrowing transaction is no longer active.");

                        int currentRemaining = borrowedQuantity - alreadyReturned;

                        if (quantityReturning > currentRemaining)
                            throw new Exception("The return quantity exceeds the remaining quantity.");

                        string insertReturn = @"
                            INSERT INTO ReturnRecords
                            (
                                BorrowID,
                                QuantityReturned,
                                ReturnDate,
                                ConditionOnReturn,
                                Remarks
                            )
                            VALUES
                            (
                                @borrowID,
                                @quantity,
                                @returnDate,
                                @condition,
                                @remarks
                            );";

                        using (SQLiteCommand command =
                            new SQLiteCommand(insertReturn, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@borrowID", selectedReturnBorrowID);

                            command.Parameters.AddWithValue(
                                "@quantity", quantityReturning);

                            command.Parameters.AddWithValue(
                                "@returnDate", dtpActualReturnDate.Value.ToString("yyyy-MM-dd"));

                            command.Parameters.AddWithValue("@condition", condition);

                            command.Parameters.AddWithValue(
                                "@remarks",
                                string.IsNullOrWhiteSpace(txtReturnRemarks.Text)
                                    ? (object)DBNull.Value
                                    : txtReturnRemarks.Text.Trim());

                            command.ExecuteNonQuery();
                        }

                        // Only good equipment is added back to available stock.
                        if (condition == "Good")
                        {
                            string stockQuery = @"
                                UPDATE Equipment
                                SET AvailableQuantity = AvailableQuantity + @quantity
                                WHERE EquipmentID = @equipmentID;";

                            using (SQLiteCommand command =
                                new SQLiteCommand(stockQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@quantity", quantityReturning);
                                command.Parameters.AddWithValue("@equipmentID", equipmentID);
                                command.ExecuteNonQuery();
                            }
                        }

                        int totalReturned = alreadyReturned + quantityReturning;

                        string newStatus =
                            totalReturned >= borrowedQuantity
                                ? "Returned"
                                : "Partially Returned";

                        string updateBorrow = @"
                            UPDATE BorrowRecords
                            SET Status = @status
                            WHERE BorrowID = @borrowID;";

                        using (SQLiteCommand command =
                            new SQLiteCommand(updateBorrow, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@status", newStatus);
                            command.Parameters.AddWithValue("@borrowID", selectedReturnBorrowID);
                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        MessageBox.Show(
                            "Equipment return successfully recorded!",
                            "Return Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadBorrowRecords();
                        ClearReturnFields();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "Unable to process return: " + ex.Message,
                            "Return Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        // ==========================================
        // CLEAR RETURN FIELDS
        // ==========================================

        private void btnClearReturn_Click(object sender, EventArgs e)
        {
            ClearReturnFields();
        }

        private void ClearReturnFields()
        {
            selectedReturnBorrowID = 0;

            txtReturnBorrowID.Clear();
            txtReturnStudent.Clear();
            txtReturnEquipment.Clear();

            txtBorrowedQuantity.Clear();
            txtAlreadyReturned.Clear();
            txtRemainingQuantity.Clear();

            txtQuantityReturning.Clear();
            txtReturnRemarks.Clear();

            cmbCondition.SelectedIndex = 0;
            dtpActualReturnDate.Value = DateTime.Today;
        }

        // ==========================================
        // LOAD BORROW AND RETURN RECORDS
        // ==========================================

        private void LoadBorrowRecords(string search = "")
        {
            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            B.BorrowID,
                            B.StudentID,
                            S.StudentNumber,
                            S.FirstName || ' ' || S.LastName AS StudentName,
                            B.EquipmentID,
                            E.EquipmentCode,
                            E.EquipmentName,
                            B.Quantity,
                            B.BorrowDate,
                            B.ExpectedReturnDate,
                            COALESCE(
                                (SELECT SUM(R.QuantityReturned)
                                 FROM ReturnRecords R
                                 WHERE R.BorrowID = B.BorrowID), 0
                            ) AS ReturnedQuantity,
                            B.Status
                        FROM BorrowRecords B
                        INNER JOIN Students S ON B.StudentID = S.StudentID
                        INNER JOIN Equipment E ON B.EquipmentID = E.EquipmentID
                        WHERE
                            CAST(B.BorrowID AS TEXT) LIKE @search
                            OR S.StudentNumber LIKE @search
                            OR S.FirstName LIKE @search
                            OR S.LastName LIKE @search
                            OR E.EquipmentCode LIKE @search
                            OR E.EquipmentName LIKE @search
                            OR B.Status LIKE @search
                        ORDER BY B.BorrowID DESC;";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@search", "%" + search + "%");

                        DataTable table = new DataTable();

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }

                        dgvBorrowRecords.DataSource = table;

                        if (dgvBorrowRecords.Columns.Contains("StudentID"))
                            dgvBorrowRecords.Columns["StudentID"].Visible = false;

                        if (dgvBorrowRecords.Columns.Contains("EquipmentID"))
                            dgvBorrowRecords.Columns["EquipmentID"].Visible = false;

                        if (dgvBorrowRecords.Columns.Contains("BorrowID"))
                            dgvBorrowRecords.Columns["BorrowID"].HeaderText = "Borrow ID";

                        if (dgvBorrowRecords.Columns.Contains("StudentNumber"))
                            dgvBorrowRecords.Columns["StudentNumber"].HeaderText = "Student Number";

                        if (dgvBorrowRecords.Columns.Contains("StudentName"))
                            dgvBorrowRecords.Columns["StudentName"].HeaderText = "Student Name";

                        if (dgvBorrowRecords.Columns.Contains("EquipmentCode"))
                            dgvBorrowRecords.Columns["EquipmentCode"].HeaderText = "Equipment Code";

                        if (dgvBorrowRecords.Columns.Contains("EquipmentName"))
                            dgvBorrowRecords.Columns["EquipmentName"].HeaderText = "Equipment Name";

                        if (dgvBorrowRecords.Columns.Contains("ReturnedQuantity"))
                            dgvBorrowRecords.Columns["ReturnedQuantity"].HeaderText = "Returned Qty";

                        if (dgvBorrowRecords.Columns.Contains("ExpectedReturnDate"))
                            dgvBorrowRecords.Columns["ExpectedReturnDate"].HeaderText = "Expected Return";

                        if (dgvBorrowRecords.Columns.Contains("BorrowDate"))
                            dgvBorrowRecords.Columns["BorrowDate"].HeaderText = "Borrow Date";

                        if (dgvBorrowRecords.Columns.Contains("Quantity"))
                            dgvBorrowRecords.Columns["Quantity"].HeaderText = "Borrowed Qty";

                        if (dgvBorrowRecords.Columns.Contains("Status"))
                            dgvBorrowRecords.Columns["Status"].HeaderText = "Status";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load borrowing records: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // RECORD SEARCH AND REFRESH
        // ==========================================

        private void txtSearchRecords_TextChanged(object sender, EventArgs e)
        {
            LoadBorrowRecords(txtSearchRecords.Text.Trim());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchRecords.Clear();
            LoadBorrowRecords();
        }

        // ==========================================
        // SELECT RECORD FROM GRID
        // ==========================================

        private void dgvBorrowRecords_CellClick(
    object sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvBorrowRecords.Rows[e.RowIndex];

            selectedBorrowID = Convert.ToInt32(row.Cells["BorrowID"].Value);

            selectedStudentID = Convert.ToInt32(row.Cells["StudentID"].Value);
            selectedEquipmentID = Convert.ToInt32(row.Cells["EquipmentID"].Value);

            // =================================
            // FILL BORROW TAB
            // =================================

            txtBorrowID.Text = selectedBorrowID.ToString();

            settingStudentSelection = true;
            settingEquipmentSelection = true;

            txtStudentID.Text = row.Cells["StudentNumber"].Value.ToString();
            txtStudentName.Text = row.Cells["StudentName"].Value.ToString();

            txtEquipmentID.Text = row.Cells["EquipmentCode"].Value.ToString();
            txtEquipmentName.Text = row.Cells["EquipmentName"].Value.ToString();

            settingStudentSelection = false;
            settingEquipmentSelection = false;

            txtQuantity.Text = row.Cells["Quantity"].Value.ToString();

            dtpBorrowDate.Value =
                Convert.ToDateTime(row.Cells["BorrowDate"].Value);

            dtpReturnDate.Value =
                Convert.ToDateTime(row.Cells["ExpectedReturnDate"].Value);

            studentSuggestions.Visible = false;
            equipmentSuggestions.Visible = false;

            // =================================
            // FILL RETURN TAB
            // =================================

            selectedReturnBorrowID = selectedBorrowID;

            int borrowedQuantity =
                Convert.ToInt32(row.Cells["Quantity"].Value);

            int alreadyReturned =
                Convert.ToInt32(row.Cells["ReturnedQuantity"].Value);

            int remainingQuantity =
                borrowedQuantity - alreadyReturned;

            txtReturnBorrowID.Text = selectedBorrowID.ToString();

            txtReturnStudent.Text =
                row.Cells["StudentNumber"].Value.ToString() +
                " - " +
                row.Cells["StudentName"].Value.ToString();

            txtReturnEquipment.Text =
                row.Cells["EquipmentCode"].Value.ToString() +
                " - " +
                row.Cells["EquipmentName"].Value.ToString();

            txtBorrowedQuantity.Text = borrowedQuantity.ToString();

            txtAlreadyReturned.Text = alreadyReturned.ToString();

            txtRemainingQuantity.Text = remainingQuantity.ToString();

            txtQuantityReturning.Clear();
            txtReturnRemarks.Clear();

            cmbCondition.SelectedIndex = 0;
            dtpActualReturnDate.Value = DateTime.Today;

            // Automatically open the Return tab for active transactions.
            string status = row.Cells["Status"].Value.ToString();

            if (status == "Borrowed" || status == "Partially Returned")
            {
                tabControl.SelectedTab = tabReturn;
            }
            else
            {
                tabControl.SelectedTab = tabBorrow;
            }
        }

        // ==========================================
        // SIDEBAR NAVIGATION
        // ==========================================

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Show();
            this.Hide();
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            Form3 form = new Form3();
            form.Show();
            this.Hide();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            Form4 form = new Form4();
            form.Show();
            this.Hide();
        }

        private void btnEquipment_Click(object sender, EventArgs e)
        {
            Form5 form = new Form5();
            form.Show();
            this.Hide();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            Form8 form = new Form8();
            form.Show();
            this.Hide();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            Form9 form = new Form9();
            form.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Form1 login = new Form1();
                login.Show();
                this.Close();
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {

        }

        private void btnUserMng_Click(object sender, EventArgs e)
        {
            Form10 usermng = new Form10();
            usermng.Show();
            this.Hide();
        }
    }
}
