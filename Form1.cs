using System;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            if (DatabaseHelper.TestConnection())
            {
                MessageBox.Show(
                    "Database connected successfully!",
                    "LEBS Database"
                );
            }
            else
            {
                MessageBox.Show(
                    "Database connection failed. Please check LEBS.db.",
                    "Database Error"
                );
            }
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email address and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Example login verification logic
            if (email == "admin@lebs.edu" && password == "password123")
            {
                MessageBox.Show("Welcome back to LEBS!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Invalid email address or password.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void lnkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Password reset link will be sent to your email.", "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lnkCreateAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Redirecting to Registration form...", "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}