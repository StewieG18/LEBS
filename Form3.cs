
using System;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            InitializeNavigation();
        }

        private void InitializeNavigation()
        {
            btnDashboard.Click += (s, e) =>
            {
                Form2 dashboard = new Form2();
                dashboard.Show();
                this.Hide();
            };

            btnStudents.Click += (s, e) =>
            {
                // Already on the Students page.
            };

            btnStaff.Click += (s, e) =>
            {
                MessageBox.Show("Staff Form is not yet connected.");
            };

            btnEquipment.Click += (s, e) =>
            {
                MessageBox.Show("Equipment Form is not yet connected.");
            };

            btnBorrow.Click += (s, e) =>
            {
                MessageBox.Show("Borrow Form is not yet connected.");
            };

            btnReturn.Click += (s, e) =>
            {
                MessageBox.Show("Return Form is not yet connected.");
            };

            btnReports.Click += (s, e) =>
            {
                MessageBox.Show("Reports Form is not yet connected.");
            };

            btnSettings.Click += (s, e) =>
            {
                MessageBox.Show("Settings Form is not yet connected.");
            };

            btnLogout.Click += (s, e) =>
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
                    this.Hide();
                }
            };
        }
    }
}
