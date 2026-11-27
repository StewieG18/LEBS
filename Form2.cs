
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form2 : Form
    {
        private Button btnMenu;
        private bool sidebarCollapsed = false;

        private readonly Dictionary<Button, string> buttonLabels =
            new Dictionary<Button, string>();

        public Form2()
        {
            InitializeComponent();

            InitializeMenuButton();
            InitializeNavigation();

            this.Load += Form2_Load;
        }

        // Load dashboard data when the form opens
        private void Form2_Load(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
            LoadDashboardData();
        }

        // Load all dashboard information from SQLite
        private void LoadDashboardData()
        {
            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Total equipment quantity
                    lblTotalValue.Text = GetCount(connection, @"
                        SELECT COUNT(*)
                        FROM Equipment;
                    ").ToString();

                    // Available equipment quantity
                    lblAvailableValue.Text = GetCount(connection, @"
                        SELECT COALESCE(SUM(AvailableQuantity), 0)
                        FROM Equipment;
                    ").ToString();

                    // Currently borrowed quantity
                    lblBorrowedValue.Text = GetCount(connection, @"
                        SELECT COALESCE(SUM(
                            CASE
                                WHEN b.Quantity -
                                    COALESCE((
                                        SELECT SUM(r.QuantityReturned)
                                        FROM ReturnRecords r
                                        WHERE r.BorrowID = b.BorrowID
                                    ), 0) > 0
                                THEN b.Quantity -
                                    COALESCE((
                                        SELECT SUM(r.QuantityReturned)
                                        FROM ReturnRecords r
                                        WHERE r.BorrowID = b.BorrowID
                                    ), 0)
                                ELSE 0
                            END
                        ), 0)
                        FROM BorrowRecords b
                        WHERE b.Status IN (
                            'Borrowed',
                            'Partially Returned',
                            'Overdue'
                        );
                    ").ToString();

                    // Overdue borrowing records
                    lblOverdueValue.Text = GetCount(connection, @"
                        SELECT COUNT(*)
                        FROM BorrowRecords b
                        WHERE b.Status IN (
                            'Borrowed',
                            'Partially Returned',
                            'Overdue'
                        )
                        AND date(b.ExpectedReturnDate) <
                            date('now', 'localtime')
                        AND b.Quantity >
                            COALESCE((
                                SELECT SUM(r.QuantityReturned)
                                FROM ReturnRecords r
                                WHERE r.BorrowID = b.BorrowID
                            ), 0);
                    ").ToString();

                    // Load recent transactions
                    LoadRecentTransactions(connection);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard data:\n" + ex.Message,
                    "Dashboard Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Execute a count or sum query
        private int GetCount(
            SQLiteConnection connection,
            string query)
        {
            using (SQLiteCommand command =
                new SQLiteCommand(query, connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Load the latest borrowing records
        private void LoadRecentTransactions(
            SQLiteConnection connection)
        {
            string query = @"
                SELECT
                    b.BorrowID AS [Borrow ID],

                    s.StudentNumber || ' - ' ||
                    s.FirstName || ' ' || s.LastName
                    AS [Student],

                    e.EquipmentCode || ' - ' ||
                    e.EquipmentName
                    AS [Equipment],

                    b.Quantity AS [Quantity],

                    b.BorrowDate AS [Borrow Date],

                    b.ExpectedReturnDate AS [Expected Return],

                    CASE
                        WHEN b.Status IN (
                            'Borrowed',
                            'Partially Returned',
                            'Overdue'
                        )
                        AND date(b.ExpectedReturnDate) <
                            date('now', 'localtime')
                        AND b.Quantity >
                            COALESCE((
                                SELECT SUM(r.QuantityReturned)
                                FROM ReturnRecords r
                                WHERE r.BorrowID = b.BorrowID
                            ), 0)
                        THEN 'Overdue'
                        ELSE b.Status
                    END AS [Status]

                FROM BorrowRecords b

                INNER JOIN Students s
                    ON b.StudentID = s.StudentID

                INNER JOIN Equipment e
                    ON b.EquipmentID = e.EquipmentID

                ORDER BY b.CreatedAt DESC, b.BorrowID DESC

                LIMIT 10;
            ";

            DataTable table = new DataTable();

            using (SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(query, connection))
            {
                adapter.Fill(table);
            }

            dgvRecentTransactions.DataSource = null;
            dgvRecentTransactions.Columns.Clear();

            dgvRecentTransactions.AutoGenerateColumns = true;
            dgvRecentTransactions.DataSource = table;

            dgvRecentTransactions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Sidebar menu button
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

        // Sidebar navigation
        private void InitializeNavigation()
        {
            btnDashboard.Click += (s, e) =>
            {
                lblPageTitle.Text = "Dashboard";
                LoadDashboardData();
            };

            btnStudents.Click += (s, e) =>
                OpenForm(new Form3());

            btnStaff.Click += (s, e) =>
                OpenForm(new Form4());

            btnEquipment.Click += (s, e) =>
                OpenForm(new Form5());

            btnBorrow.Click += (s, e) =>
                OpenForm(new Form6());

            button2.Click += (s, e) =>
                OpenForm(new Form8());

            button3.Click += (s, e) =>
                OpenForm(new Form9());

            btnQuickBorrow.Click += (s, e) =>
                OpenForm(new Form6());

            btnQuickReturn.Click += (s, e) =>
                OpenForm(new Form6());

            btnQuickAdd.Click += (s, e) =>
                OpenForm(new Form5());

            btnQuickReports.Click += (s, e) =>
                OpenForm(new Form8());

            btnLogout.Click += (s, e) =>
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to log out?",
                    "Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    Form1 loginForm = new Form1();
                    loginForm.Show();
                    this.Hide();
                }
            };

            Button[] navButtons =
            {
                btnDashboard,
                btnStudents,
                btnStaff,
                btnEquipment,
                btnBorrow,
                button2,
                button3,
                btnLogout
            };

            foreach (Button button in navButtons)
            {
                buttonLabels[button] = button.Text;
            }
        }

        // Open another form
        private void OpenForm(Form form)
        {
            form.Show();
            this.Hide();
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

        // Sidebar icons
        private string GetIcon(Button button)
        {
            if (button == btnDashboard) return "▦";
            if (button == btnStudents) return "♙";
            if (button == btnStaff) return "♙";
            if (button == btnEquipment) return "▣";
            if (button == btnBorrow) return "↗";
            if (button == button2) return "▤";
            if (button == button3) return "⚙";
            if (button == btnLogout) return "⇥";

            return "?";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form10 usermng = new Form10();
            usermng.Show();
            this.Hide();
        }
    }
}
