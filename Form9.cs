
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form9 : AppForm
    {
        public Form9()
        {
            InitializeComponent();

            // Button events
            btnSave.Click += btnSave_Click;
            btnReset.Click += btnReset_Click;
            btnBackup.Click += btnBackup_Click;
            btnRestore.Click += btnRestore_Click;
            btnChangePassword.Click += btnChangePassword_Click;
            btnLogout.Click += btnLogout_Click;

            // Account information is not yet connected
            // because the Users table structure is not confirmed.
            txtUsername.ReadOnly = true;
            txtFullName.ReadOnly = true;
            txtEmail.ReadOnly = true;
            txtContact.ReadOnly = true;
            txtRole.ReadOnly = true;

            btnChangePassword.Enabled = false;

            // These fields are not present in the
            // SystemSettings table shown in DB Browser.
            txtSystemContact.Enabled = false;
            txtSystemEmail.Enabled = false;

            LoadSettings();
        }

        // ==========================================
        // LOAD SETTINGS
        // ==========================================

        private void LoadSettings()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    txtSystemName.Text =
                        GetSetting(connection, "SystemName", "LEBS");

                    txtLaboratoryName.Text =
                        GetSetting(connection, "LaboratoryName", "");

                    txtLaboratoryLocation.Text =
                        GetSetting(connection, "LaboratoryLocation", "");

                    nudMaxQuantity.Value =
                        GetNumericSetting(
                            connection,
                            "MaxBorrowQuantity",
                            5,
                            nudMaxQuantity.Minimum,
                            nudMaxQuantity.Maximum
                        );

                    nudBorrowPeriod.Value =
                        GetNumericSetting(
                            connection,
                            "BorrowPeriodDays",
                            7,
                            nudBorrowPeriod.Minimum,
                            nudBorrowPeriod.Maximum
                        );

                    chkMultipleBorrow.Checked =
                        GetSetting(connection, "AllowMultipleBorrow", "1") == "1";

                    chkStaffApproval.Checked =
                        GetSetting(connection, "RequireStaffApproval", "0") == "1";

                    chkOverdueNotification.Checked =
                        GetSetting(connection, "OverdueNotification", "1") == "1";

                    chkReturnedNotification.Checked =
                        GetSetting(connection, "ReturnedNotification", "1") == "1";

                    chkDamagedNotification.Checked =
                        GetSetting(connection, "DamagedNotification", "1") == "1";

                    chkLowStockNotification.Checked =
                        GetSetting(connection, "LowStockNotification", "1") == "1";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load settings: " + ex.Message,
                    "Settings Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private string GetSetting(
            SqlConnection connection,
            string settingName,
            string defaultValue)
        {
            using (SqlCommand command =
                new SqlCommand(
                    @"SELECT SettingValue
                      FROM SystemSettings
                      WHERE SettingName = @name",
                    connection))
            {
                command.Parameters.AddWithValue("@name", settingName);

                object result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return defaultValue;

                return result.ToString();
            }
        }

        private decimal GetNumericSetting(
            SqlConnection connection,
            string settingName,
            decimal defaultValue,
            decimal minimum,
            decimal maximum)
        {
            string value = GetSetting(
                connection,
                settingName,
                defaultValue.ToString()
            );

            decimal number;

            if (!decimal.TryParse(value, out number))
                number = defaultValue;

            if (number < minimum)
                number = minimum;

            if (number > maximum)
                number = maximum;

            return number;
        }

        // ==========================================
        // SAVE SETTINGS
        // ==========================================

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSystemName.Text))
            {
                MessageBox.Show(
                    "System Name cannot be empty.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtSystemName.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                        connection.BeginTransaction())
                    {
                        SaveSetting(
                            connection,
                            transaction,
                            "SystemName",
                            txtSystemName.Text.Trim()
                        );

                        SaveSetting(
                            connection,
                            transaction,
                            "LaboratoryName",
                            txtLaboratoryName.Text.Trim()
                        );

                        SaveSetting(
                            connection,
                            transaction,
                            "LaboratoryLocation",
                            txtLaboratoryLocation.Text.Trim()
                        );

                        SaveSetting(
                            connection,
                            transaction,
                            "MaxBorrowQuantity",
                            nudMaxQuantity.Value.ToString()
                        );

                        SaveSetting(
                            connection,
                            transaction,
                            "BorrowPeriodDays",
                            nudBorrowPeriod.Value.ToString()
                        );

                        SaveSetting(
                            connection,
                            transaction,
                            "AllowMultipleBorrow",
                            chkMultipleBorrow.Checked ? "1" : "0"
                        );

                        SaveSetting(
                            connection,
                            transaction,
                            "RequireStaffApproval",
                            chkStaffApproval.Checked ? "1" : "0"
                        );

                        SaveSetting(
                            connection,
                            transaction,
                            "OverdueNotification",
                            chkOverdueNotification.Checked ? "1" : "0"
                        );

                        SaveSetting(
                            connection,
                            transaction,
                            "ReturnedNotification",
                            chkReturnedNotification.Checked ? "1" : "0"
                        );

                        SaveSetting(
                            connection,
                            transaction,
                            "DamagedNotification",
                            chkDamagedNotification.Checked ? "1" : "0"
                        );

                        SaveSetting(
                            connection,
                            transaction,
                            "LowStockNotification",
                            chkLowStockNotification.Checked ? "1" : "0"
                        );

                        transaction.Commit();
                    }
                }

                MessageBox.Show(
                    "Settings saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Update the sidebar title.
                lblSystemName.Text = txtSystemName.Text.Trim();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save settings: " + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void SaveSetting(
            SqlConnection connection,
            SqlTransaction transaction,
            string settingName,
            string settingValue)
        {
            using (SqlCommand updateCommand =
                new SqlCommand(
                    @"UPDATE SystemSettings
                      SET SettingValue = @value
                      WHERE SettingName = @name",
                    connection,
                    transaction))
            {
                updateCommand.Parameters.AddWithValue("@value", settingValue);
                updateCommand.Parameters.AddWithValue("@name", settingName);

                int rowsAffected = updateCommand.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    using (SqlCommand insertCommand =
                        new SqlCommand(
                            @"INSERT INTO SystemSettings
                              (SettingName, SettingValue)
                              VALUES (@name, @value)",
                            connection,
                            transaction))
                    {
                        insertCommand.Parameters.AddWithValue(
                            "@name", settingName);

                        insertCommand.Parameters.AddWithValue(
                            "@value", settingValue);

                        insertCommand.ExecuteNonQuery();
                    }
                }
            }
        }

        // ==========================================
        // RESET SETTINGS
        // ==========================================

        private void btnReset_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Reload the last saved settings? Any unsaved changes will be lost.",
                "Reset Settings",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                LoadSettings();
            }
        }

        // ==========================================
        // BACKUP DATABASE
        // ==========================================

        private void btnBackup_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Backup LEBS Database";
                dialog.Filter = "SQL Server Backup (*.bak)|*.bak";
                dialog.FileName =
                    "LEBS_Backup_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmmss") +
                    ".bak";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    using (SqlConnection connection =
                        DatabaseHelper.GetMasterConnection())
                    {
                        connection.Open();

                        string query =
                            "BACKUP DATABASE " +
                            DatabaseHelper.QuoteIdentifier(
                                DatabaseHelper.DatabaseName) +
                            " TO DISK = @path WITH INIT, STATS = 10";

                        using (SqlCommand command =
                            new SqlCommand(query, connection))
                        {
                            command.CommandTimeout = 300;
                            command.Parameters.AddWithValue(
                                "@path", dialog.FileName);

                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(
                        "Database backup created successfully!\n\n" +
                        dialog.FileName,
                        "Backup Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to back up database.\n\n" +
                        "Make sure the selected folder is accessible to the " +
                        "SQL Server service account.\n\n" +
                        ex.Message,
                        "Backup Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================
        // RESTORE DATABASE
        // ==========================================

        private void btnRestore_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select LEBS Database Backup";
                dialog.Filter = "SQL Server Backup (*.bak)|*.bak";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                DialogResult confirmation = MessageBox.Show(
                    "Restoring will replace the current database with the selected backup.\n\n" +
                    "Any changes made after that backup may be lost.\n\n" +
                    "Continue?",
                    "Confirm Database Restore",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirmation != DialogResult.Yes)
                    return;

                try
                {
                    RestoreDatabase(dialog.FileName);

                    MessageBox.Show(
                        "Database restored successfully!\n\n" +
                        "The application will now restart so the restored data can be loaded.",
                        "Restore Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Application.Restart();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to restore database: " + ex.Message,
                        "Restore Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void RestoreDatabase(string backupPath)
        {
            string databaseName = DatabaseHelper.DatabaseName;
            string quotedDatabase = DatabaseHelper.QuoteIdentifier(databaseName);

            List<string> logicalNames = new List<string>();
            List<string> fileTypes = new List<string>();
            List<string> currentDataPaths = new List<string>();
            List<string> currentLogPaths = new List<string>();

            using (SqlConnection connection =
                DatabaseHelper.GetMasterConnection())
            {
                connection.Open();

                // Throws when the file is not a valid SQL Server backup.
                using (SqlCommand headerCommand =
                    new SqlCommand(
                        "RESTORE HEADERONLY FROM DISK = @path",
                        connection))
                {
                    headerCommand.CommandTimeout = 300;
                    headerCommand.Parameters.AddWithValue("@path", backupPath);

                    using (SqlDataReader reader =
                        headerCommand.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException(
                                "The selected file is not a valid LEBS database backup.");
                        }
                    }
                }

                using (SqlCommand listCommand =
                    new SqlCommand(
                        "RESTORE FILELISTONLY FROM DISK = @path",
                        connection))
                {
                    listCommand.CommandTimeout = 300;
                    listCommand.Parameters.AddWithValue("@path", backupPath);

                    using (SqlDataReader reader =
                        listCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            logicalNames.Add(
                                Convert.ToString(reader["LogicalName"]));
                            fileTypes.Add(
                                Convert.ToString(reader["Type"]));
                        }
                    }
                }

                using (SqlCommand filesCommand =
                    new SqlCommand(
                        "SELECT type_desc, physical_name " +
                        "FROM " + quotedDatabase + ".sys.database_files",
                        connection))
                {
                    using (SqlDataReader reader =
                        filesCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string type =
                                Convert.ToString(reader["type_desc"]);
                            string path =
                                Convert.ToString(reader["physical_name"]);

                            if (string.Equals(
                                type, "LOG", StringComparison.OrdinalIgnoreCase))
                            {
                                currentLogPaths.Add(path);
                            }
                            else
                            {
                                currentDataPaths.Add(path);
                            }
                        }
                    }
                }
            }

            if (logicalNames.Count == 0)
            {
                throw new InvalidOperationException(
                    "The selected file does not contain a restorable database.");
            }

            // Move every logical file to this installation's physical paths.
            List<string> moveClauses = new List<string>();
            int dataIndex = 0;
            int logIndex = 0;

            for (int i = 0; i < logicalNames.Count; i++)
            {
                bool isLog = string.Equals(
                    fileTypes[i], "L", StringComparison.OrdinalIgnoreCase);

                string targetPath;

                if (isLog)
                {
                    targetPath = currentLogPaths.Count > 0
                        ? currentLogPaths[Math.Min(logIndex, currentLogPaths.Count - 1)]
                        : string.Empty;
                    logIndex++;
                }
                else
                {
                    targetPath = currentDataPaths.Count > 0
                        ? currentDataPaths[Math.Min(dataIndex, currentDataPaths.Count - 1)]
                        : string.Empty;
                    dataIndex++;
                }

                if (string.IsNullOrWhiteSpace(targetPath))
                    continue;

                moveClauses.Add(
                    "MOVE " + QuoteSqlLiteral(logicalNames[i]) +
                    " TO " + QuoteSqlLiteral(targetPath));
            }

            string restoreQuery =
                "ALTER DATABASE " + quotedDatabase +
                " SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " +
                "RESTORE DATABASE " + quotedDatabase +
                " FROM DISK = @path WITH REPLACE, RECOVERY" +
                (moveClauses.Count > 0
                    ? ", " + string.Join(", ", moveClauses)
                    : string.Empty) +
                "; ALTER DATABASE " + quotedDatabase +
                " SET MULTI_USER;";

            using (SqlConnection connection =
                DatabaseHelper.GetMasterConnection())
            {
                connection.Open();

                try
                {
                    using (SqlCommand command =
                        new SqlCommand(restoreQuery, connection))
                    {
                        command.CommandTimeout = 600;
                        command.Parameters.AddWithValue("@path", backupPath);

                        command.ExecuteNonQuery();
                    }
                }
                catch
                {
                    // Never leave the database stuck in SINGLE_USER mode.
                    try
                    {
                        using (SqlCommand command =
                            new SqlCommand(
                                "ALTER DATABASE " + quotedDatabase +
                                " SET MULTI_USER",
                                connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }
                    catch
                    {
                        // Keep the original restore error.
                    }

                    throw;
                }
            }
        }

        private static string QuoteSqlLiteral(string value)
        {
            return "N'" + (value ?? string.Empty).Replace("'", "''") + "'";
        }

        // ==========================================
        // CHANGE PASSWORD
        // ==========================================

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Password management will be connected after the Users table structure is confirmed.",
                "Account Settings",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // ==========================================
        // SIDEBAR NAVIGATION
        // ==========================================

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new Form2().Show();
            this.Hide();
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            new Form3().Show();
            this.Hide();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            new Form4().Show();
            this.Hide();
        }

        private void btnEquipment_Click(object sender, EventArgs e)
        {
            new Form5().Show();
            this.Hide();
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            new Form6().Show();
            this.Hide();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new Form8().Show();
            this.Hide();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            // Already on the Settings page.
        }

        // ==========================================
        // LOGOUT
        // ==========================================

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
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Form10().Show();
            this.Hide();
        }
    }
}
