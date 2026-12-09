
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form2 : AppForm
    {
        public Form2()
        {
            InitializeComponent();

            InitializeNavigation();

            this.Load += Form2_Load;
        }

        // Load dashboard data when the form opens
        private void Form2_Load(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
            LoadDashboardData();
        }

        // Load all dashboard information from SQL Server
        private void LoadDashboardData()
        {
            try
            {
                using (SqlConnection connection =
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
                                    COALESCE(returned.TotalReturned, 0) > 0
                                THEN b.Quantity -
                                    COALESCE(returned.TotalReturned, 0)
                                ELSE 0
                            END
                        ), 0)
                        FROM BorrowRecords b
                        OUTER APPLY
                        (
                            SELECT SUM(r.QuantityReturned) AS TotalReturned
                            FROM ReturnRecords r
                            WHERE r.BorrowID = b.BorrowID
                        ) AS returned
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
                        AND CAST(b.ExpectedReturnDate AS date) <
                            CAST(GETDATE() AS date)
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
            SqlConnection connection,
            string query)
        {
            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Load the latest borrowing records
        private void LoadRecentTransactions(
            SqlConnection connection)
        {
            string query = @"
                SELECT TOP (10)
                    b.BorrowID AS [Borrow ID],

                    CONCAT(
                        s.StudentNumber, ' - ',
                        s.FirstName, ' ', s.LastName
                    )
                    AS [Student],

                    CONCAT(
                        e.EquipmentCode, ' - ',
                        e.EquipmentName
                    )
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
                        AND CAST(b.ExpectedReturnDate AS date) <
                            CAST(GETDATE() AS date)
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

                ORDER BY b.CreatedAt DESC, b.BorrowID DESC;
            ";

            DataTable table = new DataTable();

            using (SqlDataAdapter adapter =
                new SqlDataAdapter(query, connection))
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
        }

        // Open another form
        private void OpenForm(Form form)
        {
            form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form10 usermng = new Form10();
            usermng.Show();
            this.Hide();
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {

        }
    }
}
