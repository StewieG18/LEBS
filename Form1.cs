
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form1 : Form
    {
        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_CLOSE = 0xF060;
        private const int EM_SETMARGINS = 0xD3;
        private const int EC_RIGHTMARGIN = 2;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        public Form1()
        {
            InitializeComponent();
            SetupPasswordToggle();

            this.Shown += Form1_Shown;
        }

        private void SetupPasswordToggle()
        {
            // Host the toggle button inside the textbox so it appears "in" the field.
            btnTogglePassword.BackColor = Color.White;
            btnTogglePassword.Size = new Size(26, txtPassword.ClientSize.Height - 2);
            btnTogglePassword.Location = new Point(txtPassword.ClientSize.Width - btnTogglePassword.Width - 1, 1);
            btnTogglePassword.FlatStyle = FlatStyle.Flat;
            btnTogglePassword.FlatAppearance.BorderSize = 0;
            btnTogglePassword.FlatAppearance.MouseOverBackColor = Color.White;
            btnTogglePassword.FlatAppearance.MouseDownBackColor = Color.White;
            btnTogglePassword.Cursor = Cursors.Hand;
            btnTogglePassword.TabStop = false;
            btnTogglePassword.Text = "\uE7B3";

            txtPassword.Controls.Add(btnTogglePassword);
            btnTogglePassword.BringToFront();

            // Reserve space on the right so typed text doesn't go under the icon.
            SendMessage(txtPassword.Handle, EM_SETMARGINS, EC_RIGHTMARGIN, (btnTogglePassword.Width << 16));
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            bool show = txtPassword.UseSystemPasswordChar;
            txtPassword.UseSystemPasswordChar = !show;
            btnTogglePassword.Text = show ? "\uE890" : "\uE7B3"; // E890 = hide, E7B3 = show
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            try
            {
                if (!DatabaseHelper.TestConnection())
                {
                    MessageBox.Show(
                        "Database connection failed.\n\n" +
                        "Server: " + DatabaseHelper.GetConnectionDescription() + "\n\n" +
                        "Please make sure the local SQL Server service is running " +
                        "and that the connection string in App.config is correct.",
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    this.Close();
                    return;
                }

                if (!HasAdminAccount())
                {
                    using (AdminSetupForm setupForm = new AdminSetupForm())
                    {
                        DialogResult result = setupForm.ShowDialog();

                        if (result != DialogResult.OK)
                        {
                            this.Close();
                            return;
                        }
                    }

                    if (!HasAdminAccount())
                    {
                        MessageBox.Show(
                            "Admin account was not created. Please try again."
                        );

                        this.Close();
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Startup error: " + ex.Message,
                    "LEBS Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                this.Close();
            }
        }

        private bool HasAdminAccount()
        {
            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query =
                    "SELECT COUNT(*) FROM Users WHERE Role = 'Admin'";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT TOP (1) PasswordHash, FullName, Role
                        FROM Users
                        WHERE Username = @Username
                        AND IsActive = 1";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Username", username);

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedHash =
                                    reader["PasswordHash"].ToString();

                                string fullName =
                                    reader["FullName"].ToString();

                                string role =
                                    reader["Role"].ToString();

                                if (PasswordHelper.VerifyPassword(
                                    password, storedHash))
                                {
                                    MessageBox.Show(
                                        "Welcome back, " + fullName + "!",
                                        "Login Successful",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information
                                    );

                                    Form2 dashboard = new Form2();
                                    dashboard.Show();
                                    this.Hide();

                                    return;
                                }
                            }
                        }
                    }
                }

                MessageBox.Show(
                    "Invalid username or password.",
                    "Authentication Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                txtPassword.Clear();
                txtPassword.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Login error: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void lnkForgot_LinkClicked(
            object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Please contact your system administrator.",
                "Forgot Password"
            );
        }

        private void lnkCreateAccount_LinkClicked(
            object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Only the administrator can create system accounts.",
                "Account Registration"
            );
        }

        // Confirm before closing with X / Alt+F4, then exit the whole app.
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SYSCOMMAND && m.WParam.ToInt32() == SC_CLOSE)
            {
                if (ExitHelper.ConfirmExit())
                    Application.Exit();

                return;
            }

            base.WndProc(ref m);
        }
    }
}
