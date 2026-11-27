
using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LoginApp
{
    public class AdminAuthForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnAuthenticate;
        private Button btnCancel;

        public AdminAuthForm()
        {
            InitializeAuthForm();
        }

        private void InitializeAuthForm()
        {
            this.Text = "Administrator Authentication";
            this.Size = new Size(440, 390);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 9F);

            Label lblTitle = new Label();
            lblTitle.Text = "Admin Authentication";
            lblTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(30, 25);
            lblTitle.Size = new Size(370, 40);
            this.Controls.Add(lblTitle);

            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Enter administrator credentials to continue.";
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(33, 68);
            lblSubtitle.Size = new Size(370, 25);
            this.Controls.Add(lblSubtitle);

            Label lblUsername = new Label();
            lblUsername.Text = "Username";
            lblUsername.Location = new Point(35, 115);
            lblUsername.Size = new Size(350, 22);
            this.Controls.Add(lblUsername);

            txtUsername = new TextBox();
            txtUsername.Location = new Point(35, 140);
            txtUsername.Size = new Size(350, 30);
            txtUsername.Font = new Font("Segoe UI", 10F);
            this.Controls.Add(txtUsername);

            Label lblPassword = new Label();
            lblPassword.Text = "Password";
            lblPassword.Location = new Point(35, 185);
            lblPassword.Size = new Size(350, 22);
            this.Controls.Add(lblPassword);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(35, 210);
            txtPassword.Size = new Size(350, 30);
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.UseSystemPasswordChar = true;
            this.Controls.Add(txtPassword);

            btnAuthenticate = new Button();
            btnAuthenticate.Text = "AUTHENTICATE";
            btnAuthenticate.Location = new Point(35, 275);
            btnAuthenticate.Size = new Size(210, 40);
            btnAuthenticate.BackColor = Color.FromArgb(37, 99, 235);
            btnAuthenticate.ForeColor = Color.White;
            btnAuthenticate.FlatStyle = FlatStyle.Flat;
            btnAuthenticate.FlatAppearance.BorderSize = 0;
            btnAuthenticate.Click += btnAuthenticate_Click;
            this.Controls.Add(btnAuthenticate);

            btnCancel = new Button();
            btnCancel.Text = "CANCEL";
            btnCancel.Location = new Point(255, 275);
            btnCancel.Size = new Size(130, 40);
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnAuthenticate;
            this.CancelButton = btnCancel;
        }

        private void btnAuthenticate_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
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
                        SELECT PasswordHash
                        FROM Users
                        WHERE Username = @Username
                          AND Role = 'Admin'
                          AND IsActive = 1
                        LIMIT 1;";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Username", username);

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            string storedHash = result.ToString();

                            if (PasswordHelper.VerifyPassword(
                                password, storedHash))
                            {
                                this.DialogResult = DialogResult.OK;
                                this.Close();
                                return;
                            }
                        }
                    }
                }

                MessageBox.Show(
                    "Invalid administrator username or password.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPassword.Clear();
                txtPassword.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Authentication error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
