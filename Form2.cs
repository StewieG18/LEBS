
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form2 : Form
    {
        private Panel dashboardPage;
        private Button btnMenu;
        private bool sidebarCollapsed = false;

        private readonly Dictionary<Button, string> buttonLabels =
            new Dictionary<Button, string>();

        public Form2()
        {
            InitializeComponent();

            InitializeDashboard();
            InitializeMenuButton();
            InitializeNavigation();
        }

        // Preserve the existing dashboard controls
        private void InitializeDashboard()
        {
            dashboardPage = new Panel();
            dashboardPage.Dock = DockStyle.Fill;
            dashboardPage.BackColor = contentPanel.BackColor;

            List<Control> dashboardControls =
                contentPanel.Controls.Cast<Control>().ToList();

            contentPanel.Controls.Clear();

            foreach (Control control in dashboardControls)
            {
                dashboardPage.Controls.Add(control);
            }

            contentPanel.Controls.Add(dashboardPage);
        }

        // Create the sidebar toggle button
        private void InitializeMenuButton()
        {
            btnMenu = new Button();

            btnMenu.Text = "☰";
            btnMenu.Font = new Font("Segoe UI", 15F);
            btnMenu.ForeColor = Color.FromArgb(30, 41, 59);
            btnMenu.BackColor = Color.White;

            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.FlatAppearance.BorderSize = 0;

            btnMenu.Size = new Size(40, 40);
            btnMenu.Location = new Point(12, 18);

            btnMenu.Click += btnMenu_Click;

            headerPanel.Controls.Add(btnMenu);
            btnMenu.BringToFront();

            lblPageTitle.Location = new Point(65, 12);
            
        }

        // Connect sidebar buttons
        private void InitializeNavigation()
        {
            btnDashboard.Click += (s, e) =>
                ShowDashboard();

            btnStudents.Click += (s, e) =>
            {
                Form3 studentsForm = new Form3();
                studentsForm.Show();
                this.Hide();
            };

            btnStaff.Click += (s, e) =>
                ShowPage("Staff");

            btnEquipment.Click += (s, e) =>
                ShowPage("Equipment");

            btnBorrow.Click += (s, e) =>
                ShowPage("Borrow Equipment");

            btnReturn.Click += (s, e) =>
                ShowPage("Return Equipment");

            btnReports.Click += (s, e) =>
                ShowPage("Reports");

            btnSettings.Click += (s, e) =>
                ShowPage("Settings");

            btnQuickBorrow.Click += (s, e) =>
                ShowPage("Borrow Equipment");

            btnQuickReturn.Click += (s, e) =>
                ShowPage("Return Equipment");

            btnQuickAdd.Click += (s, e) =>
                ShowPage("Equipment");

            btnQuickReports.Click += (s, e) =>
                ShowPage("Reports");

            btnLogout.Click += (s, e) =>
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to log out?",
                    "Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Form1 loginForm = new Form1();
                    loginForm.Show();

                    this.Hide();
                }
            };

            Button[] navButtons =
            {
                btnDashboard, btnStudents, btnStaff,
                btnEquipment, btnBorrow, btnReturn,
                btnReports, btnSettings, btnLogout
            };

            foreach (Button button in navButtons)
            {
                buttonLabels[button] = button.Text;
            }
        }

        // Collapse or expand sidebar
        private void btnMenu_Click(object sender, EventArgs e)
        {
            sidebarCollapsed = !sidebarCollapsed;

            if (sidebarCollapsed)
            {
                sidebar.Width = 70;

                lblSystemName.Visible = false;
                lblSubtitle.Visible = false;

                foreach (var item in buttonLabels)
                {
                    item.Key.Width = 50;
                    item.Key.Text = GetIcon(item.Key);
                    item.Key.Padding = new Padding(0);
                    item.Key.TextAlign = ContentAlignment.MiddleCenter;
                }
            }
            else
            {
                sidebar.Width = 225;

                lblSystemName.Visible = true;
                lblSubtitle.Visible = true;

                foreach (var item in buttonLabels)
                {
                    item.Key.Width = 195;
                    item.Key.Text = item.Value;
                    item.Key.Padding = new Padding(12, 0, 0, 0);
                    item.Key.TextAlign = ContentAlignment.MiddleLeft;
                }
            }
        }

        private string GetIcon(Button button)
        {
            if (button == btnDashboard) return "▦";
            if (button == btnStudents) return "♙";
            if (button == btnStaff) return "♙";
            if (button == btnEquipment) return "▣";
            if (button == btnBorrow) return "↗";
            if (button == btnReturn) return "↙";
            if (button == btnReports) return "▤";
            if (button == btnSettings) return "⚙";
            if (button == btnLogout) return "⇥";

            return "?";
        }

        // Display dashboard
        private void ShowDashboard()
        {
            contentPanel.Controls.Clear();

            dashboardPage.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(dashboardPage);

            lblPageTitle.Text = "Dashboard";
            
        }

        // Display another page
        private void ShowPage(string pageName)
        {
            contentPanel.Controls.Clear();

            if (pageName == "Students")
            {
                StudentControl studentPage = new StudentControl();
                studentPage.Dock = DockStyle.Fill;
                contentPanel.Controls.Add(studentPage);
            }
            else
            {
                Panel page = CreatePlaceholderPage(pageName);
                contentPanel.Controls.Add(page);
            }

            lblPageTitle.Text = pageName;
        }

        // Temporary pages until their interfaces are created
        private Panel CreatePlaceholderPage(string pageName)
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = Color.FromArgb(245, 247, 251);

            Label title = new Label();
            title.Text = pageName;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 41, 59);
            title.Location = new Point(25, 25);
            title.AutoSize = true;

            Label description = new Label();
            description.Text = pageName + " management page";
            description.Font = new Font("Segoe UI", 10F);
            description.ForeColor = Color.Gray;
            description.Location = new Point(28, 70);
            description.AutoSize = true;

            panel.Controls.Add(title);
            panel.Controls.Add(description);

            return panel;
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {

        }

        private void btnStudents_Click(object sender, EventArgs e)
        {

        }

        private void btnStaff_Click(object sender, EventArgs e)
        {

        }

        private void btnEquipment_Click(object sender, EventArgs e)
        {

        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {

        }

        private void btnReturn_Click(object sender, EventArgs e)
        {

        }

        private void btnReports_Click(object sender, EventArgs e)
        {

        }

        private void btnSettings_Click(object sender, EventArgs e)
        {

        }
    }
}
