
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form10 : AppForm
    {
        private const int EM_SETMARGINS = 0xD3;
        private const int EC_RIGHTMARGIN = 2;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private int selectedUserID = 0;
        private bool authenticationPassed = false;

        public Form10()
        {
            InitializeComponent();
            SetupPasswordToggles();

            // Match the actual Users table role values.
            cboRole.Items.Clear();
            cboRole.Items.Add("Admin");
            cboRole.Items.Add("Staff");

            cboStatus.Items.Clear();
            cboStatus.Items.Add("Active");
            cboStatus.Items.Add("Inactive");

            // Connect buttons.
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            dgvUsers.CellClick += dgvUsers_CellClick;
            btnLogout.Click += btnLogout_Click;

            // Require administrator authentication when opening.
            this.Shown += Form10_Shown;

            dgvUsers.AutoGenerateColumns = false;

            UserID.DataPropertyName = "UserID";
            Username.DataPropertyName = "Username";
            FullName.DataPropertyName = "FullName";
            Email.DataPropertyName = "Email";
            Role.DataPropertyName = "Role";
            Status.DataPropertyName = "Status";
            DateCreated.DataPropertyName = "DateCreated";
        }

        private void SetupPasswordToggles()
        {
            SetupPasswordToggle(txtPassword, btnTogglePassword);
            SetupPasswordToggle(txtConfirmPassword, btnToggleConfirmPassword);
        }

        private void SetupPasswordToggle(TextBox textBox, Button button)
        {
            // Host the toggle button inside the textbox so it appears "in" the field.
            button.BackColor = Color.White;
            button.Size = new Size(24, textBox.ClientSize.Height - 2);
            button.Location = new Point(textBox.ClientSize.Width - button.Width - 1, 1);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.White;
            button.FlatAppearance.MouseDownBackColor = Color.White;
            button.Cursor = Cursors.Hand;
            button.TabStop = false;
            button.Text = "\uE7B3";

            textBox.Controls.Add(button);
            button.BringToFront();

            // Reserve space on the right so typed text doesn't go under the icon.
            SendMessage(textBox.Handle, EM_SETMARGINS, EC_RIGHTMARGIN, (button.Width << 16));
        }

        // ==========================================
        // ADMIN AUTHENTICATION
        // ==========================================

        private void Form10_Shown(object sender, EventArgs e)
        {
            if (authenticationPassed)
                return;

            using (AdminLoginDialog auth = new AdminLoginDialog())
            {
                if (auth.ShowDialog(this) != DialogResult.OK)
                {
                    // Return to Dashboard if authentication is cancelled.
                    Form2 dashboard = new Form2();
                    dashboard.Show();

                    this.Close();
                    return;
                }
            }

            authenticationPassed = true;
            LoadUsers();
        }

        // ==========================================
        // LOAD USERS
        // ==========================================

        private void LoadUsers()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            UserID,
                            Username,
                            FullName,
                            Email,
                            Role,
                            CASE
                                WHEN IsActive = 1 THEN 'Active'
                                ELSE 'Inactive'
                            END AS Status,
                            CreatedAt AS DateCreated
                        FROM Users
                        ORDER BY UserID DESC;";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgvUsers.DataSource = table;
                    }
                }

                dgvUsers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load user accounts:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // ADD USER ACCOUNT
        // ==========================================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (username == "" || fullName == "" ||
                password == "" || confirmPassword == "")
            {
                MessageBox.Show(
                    "Please complete the required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (cboRole.SelectedIndex == -1 ||
                cboStatus.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a role and account status.",
                    "Missing Information",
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

            try
            {
                using (SqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO Users
                        (Username, PasswordHash, FullName,
                         Email, Role, IsActive)
                        VALUES
                        (@Username, @PasswordHash, @FullName,
                         @Email, @Role, @IsActive);";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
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
                            string.IsNullOrWhiteSpace(email)
                                ? (object)DBNull.Value
                                : email);

                        command.Parameters.AddWithValue(
                            "@Role", cboRole.SelectedItem.ToString());

                        command.Parameters.AddWithValue(
                            "@IsActive",
                            cboStatus.SelectedItem.ToString() == "Active"
                                ? 1 : 0);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "User account created successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadUsers();
                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("UNIQUE"))
                {
                    MessageBox.Show(
                        "That username already exists.",
                        "Duplicate Username",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Unable to create account:\n" + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // UPDATE USER ACCOUNT
        // ==========================================

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserID == 0)
            {
                MessageBox.Show(
                    "Please select a user account from the table.",
                    "No Account Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (username == "" || fullName == "")
            {
                MessageBox.Show(
                    "Username and Full Name are required.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (cboRole.SelectedIndex == -1 ||
                cboStatus.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a role and status.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (password != "" || confirmPassword != "")
            {
                if (password != confirmPassword)
                {
                    MessageBox.Show(
                        "Passwords do not match.",
                        "Password Error",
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
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query;

                    if (password == "")
                    {
                        query = @"
                            UPDATE Users
                            SET Username = @Username,
                                FullName = @FullName,
                                Email = @Email,
                                Role = @Role,
                                IsActive = @IsActive
                            WHERE UserID = @UserID;";
                    }
                    else
                    {
                        query = @"
                            UPDATE Users
                            SET Username = @Username,
                                FullName = @FullName,
                                Email = @Email,
                                Role = @Role,
                                IsActive = @IsActive,
                                PasswordHash = @PasswordHash
                            WHERE UserID = @UserID;";
                    }

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Username", username);

                        command.Parameters.AddWithValue(
                            "@FullName", fullName);

                        command.Parameters.AddWithValue(
                            "@Email",
                            string.IsNullOrWhiteSpace(email)
                                ? (object)DBNull.Value
                                : email);

                        command.Parameters.AddWithValue(
                            "@Role", cboRole.SelectedItem.ToString());

                        command.Parameters.AddWithValue(
                            "@IsActive",
                            cboStatus.SelectedItem.ToString() == "Active"
                                ? 1 : 0);

                        command.Parameters.AddWithValue(
                            "@UserID", selectedUserID);

                        if (password != "")
                        {
                            command.Parameters.AddWithValue(
                                "@PasswordHash",
                                PasswordHelper.HashPassword(password));
                        }

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "User account updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadUsers();
                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("UNIQUE"))
                {
                    MessageBox.Show(
                        "That username already exists.",
                        "Duplicate Username",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Unable to update account:\n" + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // DELETE USER ACCOUNT
        // ==========================================

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserID == 0)
            {
                MessageBox.Show(
                    "Please select an account to delete.",
                    "No Account Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to permanently delete this account?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Prevent deleting the last active administrator.
                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM Users
                        WHERE Role = 'Admin'
                          AND IsActive = 1
                          AND UserID <> @UserID;";

                    using (SqlCommand checkCommand =
                        new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue(
                            "@UserID", selectedUserID);

                        int remainingAdmins =
                            Convert.ToInt32(checkCommand.ExecuteScalar());

                        string roleQuery = @"
                            SELECT Role
                            FROM Users
                            WHERE UserID = @UserID;";

                        string selectedRole;

                        using (SqlCommand roleCommand =
                            new SqlCommand(roleQuery, connection))
                        {
                            roleCommand.Parameters.AddWithValue(
                                "@UserID", selectedUserID);

                            object role = roleCommand.ExecuteScalar();
                            selectedRole = role == null
                                ? "" : role.ToString();
                        }

                        if (selectedRole == "Admin" &&
                            remainingAdmins == 0)
                        {
                            MessageBox.Show(
                                "You cannot delete the last active administrator.",
                                "Operation Not Allowed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query =
                        "DELETE FROM Users WHERE UserID = @UserID;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@UserID", selectedUserID);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "User account deleted successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadUsers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete account:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // SELECT USER FROM DATAGRIDVIEW
        // ==========================================

        private void dgvUsers_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

            selectedUserID =
                Convert.ToInt32(row.Cells["UserID"].Value);

            txtUserID.Text = selectedUserID.ToString();
            txtUsername.Text =
                row.Cells["Username"].Value.ToString();

            txtFullName.Text =
                row.Cells["FullName"].Value.ToString();

            txtEmail.Text =
                row.Cells["Email"].Value == DBNull.Value
                    ? ""
                    : row.Cells["Email"].Value.ToString();

            cboRole.SelectedItem =
                row.Cells["Role"].Value.ToString();

            cboStatus.SelectedItem =
                row.Cells["Status"].Value.ToString();

            // Password fields remain blank for security.
            txtPassword.Clear();
            txtConfirmPassword.Clear();
        }

        // ==========================================
        // SEARCH USERS
        // ==========================================

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            try
            {
                using (SqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            UserID,
                            Username,
                            FullName,
                            Email,
                            Role,
                            CASE
                                WHEN IsActive = 1 THEN 'Active'
                                ELSE 'Inactive'
                            END AS Status,
                            CreatedAt AS DateCreated
                        FROM Users
                        WHERE Username LIKE @Search
                           OR FullName LIKE @Search
                           OR Email LIKE @Search
                        ORDER BY UserID DESC;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Search", "%" + search + "%");

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            dgvUsers.DataSource = table;
                        }
                    }
                }

                dgvUsers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Search failed:\n" + ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // CLEAR FIELDS
        // ==========================================

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedUserID = 0;

            txtUserID.Clear();
            txtUsername.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
            btnTogglePassword.Text = "\uE7B3";
            btnToggleConfirmPassword.Text = "\uE7B3";

            cboRole.SelectedIndex = -1;
            cboStatus.SelectedIndex = -1;

            dgvUsers.ClearSelection();
            txtUsername.Focus();
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            bool show = txtPassword.UseSystemPasswordChar;
            txtPassword.UseSystemPasswordChar = !show;
            btnTogglePassword.Text = show ? "\uE890" : "\uE7B3";
        }

        private void btnToggleConfirmPassword_Click(object sender, EventArgs e)
        {
            bool show = txtConfirmPassword.UseSystemPasswordChar;
            txtConfirmPassword.UseSystemPasswordChar = !show;
            btnToggleConfirmPassword.Text = show ? "\uE890" : "\uE7B3";
        }

        // ==========================================
        // SIDEBAR NAVIGATION
        // ==========================================

        private void OpenForm(Form form)
        {
            form.Show();
            this.Hide();

            form.FormClosed += (s, e) =>
            {
                if (!this.IsDisposed)
                    this.Show();
            };
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            OpenForm(new Form2());
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            OpenForm(new Form3());
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            OpenForm(new Form4());
        }

        private void btnEquipment_Click(object sender, EventArgs e)
        {
            OpenForm(new Form5());
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            OpenForm(new Form6());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            OpenForm(new Form8());
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            OpenForm(new Form9());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Already on User Account Management.
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Form1 login = new Form1();
                login.Show();
                this.Close();
            }
        }
    }

    // ==============================================
    // ADMIN LOGIN DIALOG FOR FORM10
    // ==============================================

    internal class AdminLoginDialog : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;

        public AdminLoginDialog()
        {
            InitializeDialog();
        }

        private void InitializeDialog()
        {
            this.Text = "Administrator Authentication";
            this.Size = new Size(410, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 9F);

            Label title = new Label();
            title.Text = "Admin Authentication";
            title.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            title.Location = new Point(25, 20);
            title.Size = new Size(340, 35);
            this.Controls.Add(title);

            Label userLabel = new Label();
            userLabel.Text = "Administrator Username";
            userLabel.Location = new Point(30, 75);
            userLabel.Size = new Size(330, 22);
            this.Controls.Add(userLabel);

            txtUsername = new TextBox();
            txtUsername.Location = new Point(30, 98);
            txtUsername.Size = new Size(330, 27);
            this.Controls.Add(txtUsername);

            Label passLabel = new Label();
            passLabel.Text = "Password";
            passLabel.Location = new Point(30, 137);
            passLabel.Size = new Size(330, 22);
            this.Controls.Add(passLabel);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(30, 160);
            txtPassword.Size = new Size(330, 27);
            txtPassword.UseSystemPasswordChar = true;
            this.Controls.Add(txtPassword);

            Button btnLogin = new Button();
            btnLogin.Text = "Authenticate";
            btnLogin.Location = new Point(30, 210);
            btnLogin.Size = new Size(195, 35);
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += btnLogin_Click;
            this.Controls.Add(btnLogin);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(235, 210);
            btnCancel.Size = new Size(125, 35);
            btnCancel.DialogResult = DialogResult.Cancel;
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnLogin;
            this.CancelButton = btnCancel;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show(
                    "Enter your administrator username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT TOP (1) PasswordHash
                        FROM Users
                        WHERE Username = @Username
                          AND Role = 'Admin'
                          AND IsActive = 1;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Username", username);

                        object result = command.ExecuteScalar();

                        if (result != null &&
                            result != DBNull.Value &&
                            PasswordHelper.VerifyPassword(
                                password, result.ToString()))
                        {
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                            return;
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
