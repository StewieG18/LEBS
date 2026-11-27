
using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LoginApp
{
    public class AdminSetupForm : Form
    {
        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private Button btnCreate;

        public AdminSetupForm()
        {
            InitializeSetupForm();
        }

        private void InitializeSetupForm()
        {
            this.Text = "Initial Administrator Setup";
            this.Size = new Size(480, 570);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ControlBox = false;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 9F);

            Label title = new Label();
            title.Text = "Create Administrator";
            title.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 41, 59);
            title.Location = new Point(35, 25);
            title.Size = new Size(400, 40);
            this.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Set up the first LEBS administrator account.";
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(38, 68);
            subtitle.Size = new Size(400, 25);
            this.Controls.Add(subtitle);

            txtFullName = AddField("Full Name", 115);
            txtUsername = AddField("Username", 190);
            txtEmail = AddField("Email (Optional)", 265);
            txtPassword = AddField("Password", 340);
            txtConfirmPassword = AddField("Confirm Password", 415);

            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            btnCreate = new Button();
            btnCreate.Text = "CREATE ADMIN ACCOUNT";
            btnCreate.Location = new Point(38, 485);
            btnCreate.Size = new Size(390, 42);
            btnCreate.BackColor = Color.FromArgb(37, 99, 235);
            btnCreate.ForeColor = Color.White;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCreate.Click += btnCreate_Click;

            this.Controls.Add(btnCreate);
        }

        private TextBox AddField(string labelText, int y)
        {
            Label label = new Label();
            label.Text = labelText;
            label.Location = new Point(38, y);
            label.Size = new Size(390, 20);
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.Controls.Add(label);

            TextBox textbox = new TextBox();
            textbox.Location = new Point(38, y + 23);
            textbox.Size = new Size(390, 30);
            textbox.Font = new Font("Segoe UI", 10F);
            this.Controls.Add(textbox);

            return textbox;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (fullName == "" || username == "" ||
                password == "" || confirmPassword == "")
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show(
                    "Password must contain at least 8 characters.",
                    "Weak Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Password Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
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
                        // Only allow the first account to be created here.
                        using (SQLiteCommand checkCommand =
                            new SQLiteCommand(
                                "SELECT COUNT(*) FROM Users;",
                                connection,
                                transaction))
                        {
                            int count = Convert.ToInt32(
                                checkCommand.ExecuteScalar());

                            if (count > 0)
                            {
                                MessageBox.Show(
                                    "An account already exists. Initial setup is disabled.",
                                    "Setup Already Completed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                transaction.Rollback();
                                this.DialogResult = DialogResult.Cancel;
                                this.Close();
                                return;
                            }
                        }

                        string query = @"
                            INSERT INTO Users
                            (
                                Username,
                                PasswordHash,
                                FullName,
                                Email,
                                Role,
                                IsActive
                            )
                            VALUES
                            (
                                @Username,
                                @PasswordHash,
                                @FullName,
                                @Email,
                                'Admin',
                                1
                            );";

                        using (SQLiteCommand command =
                            new SQLiteCommand(
                                query, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@Username", username);

                            command.Parameters.AddWithValue(
                                "@PasswordHash",
                                PasswordHelper.HashPassword(password));

                            command.Parameters.AddWithValue(
                                "@FullName", fullName);

                            command.Parameters.AddWithValue(
                                "@Email",
                                email == "" ? (object)DBNull.Value : email);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show(
                    "Administrator account created successfully!\n\n" +
                    "You can now use this account to log in.",
                    "Setup Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to create administrator account:\n\n" +
                    ex.Message,
                    "Setup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
