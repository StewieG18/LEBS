
using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form9 : AppForm
    {
        private readonly string databasePath =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Database",
                "LEBS.db"
            );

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
                using (SQLiteConnection connection =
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
            SQLiteConnection connection,
            string settingName,
            string defaultValue)
        {
            using (SQLiteCommand command =
                new SQLiteCommand(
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
            SQLiteConnection connection,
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
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    using (SQLiteTransaction transaction =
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
            SQLiteConnection connection,
            SQLiteTransaction transaction,
            string settingName,
            string settingValue)
        {
            using (SQLiteCommand updateCommand =
                new SQLiteCommand(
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
                    using (SQLiteCommand insertCommand =
                        new SQLiteCommand(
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
            try
            {
                if (!File.Exists(databasePath))
                {
                    MessageBox.Show(
                        "Database file could not be found.",
                        "Backup Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }

                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Title = "Backup LEBS Database";
                    dialog.Filter = "SQLite Database (*.db)|*.db";
                    dialog.FileName =
                        "LEBS_Backup_" +
                        DateTime.Now.ToString("yyyyMMdd_HHmmss") +
                        ".db";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        File.Copy(
                            databasePath,
                            dialog.FileName,
                            true
                        );

                        MessageBox.Show(
                            "Database backup created successfully!",
                            "Backup Complete",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to back up database: " + ex.Message,
                    "Backup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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
                dialog.Filter = "SQLite Database (*.db)|*.db";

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

                string temporaryPath = databasePath + ".restore";

                try
                {
                    // Validate the selected backup first.
                    using (SQLiteConnection testConnection =
                        new SQLiteConnection(
                            "Data Source=" + dialog.FileName +
                            ";Version=3;"))
                    {
                        testConnection.Open();

                        string validationQuery = @"
                            SELECT COUNT(*)
                            FROM sqlite_master
                            WHERE type = 'table'
                            AND name IN (
                                'Students',
                                'Staff',
                                'Equipment',
                                'BorrowRecords',
                                'ReturnRecords',
                                'SystemSettings'
                            )";

                        using (SQLiteCommand command =
                            new SQLiteCommand(
                                validationQuery,
                                testConnection))
                        {
                            int tableCount =
                                Convert.ToInt32(command.ExecuteScalar());

                            if (tableCount < 6)
                            {
                                MessageBox.Show(
                                    "The selected file is not a valid LEBS database backup.",
                                    "Invalid Backup",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                return;
                            }
                        }
                    }

                    // Prepare the replacement file.
                    File.Copy(
                        dialog.FileName,
                        temporaryPath,
                        true
                    );

                    // Remove old SQLite temporary files.
                    if (File.Exists(databasePath + "-wal"))
                        File.Delete(databasePath + "-wal");

                    if (File.Exists(databasePath + "-shm"))
                        File.Delete(databasePath + "-shm");

                    // Replace the current database.
                    File.Copy(
                        temporaryPath,
                        databasePath,
                        true
                    );

                    File.Delete(temporaryPath);

                    MessageBox.Show(
                        "Database restored successfully!\n\n" +
                        "The application will now restart so the restored data can be loaded.",
                        "Restore Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Application.Restart();
                }
                catch (Exception ex)
                {
                    if (File.Exists(temporaryPath))
                        File.Delete(temporaryPath);

                    MessageBox.Show(
                        "Unable to restore database: " + ex.Message,
                        "Restore Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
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
