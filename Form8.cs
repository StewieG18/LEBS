
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form8 : AppForm
    {
        private DataTable currentReport;
        private PrintDocument printDocument;
        private int printRowIndex = 0;

        public Form8()
        {
            InitializeComponent();

            // Report controls
            cmbReportType.SelectedIndex = 0;

            dtpStartDate.Value = DateTime.Today.AddDays(-30);
            dtpEndDate.Value = DateTime.Today;

            // Button events
            btnGenerate.Click += btnGenerate_Click;
            btnReset.Click += btnReset_Click;
            btnPrint.Click += btnPrint_Click;
            btnExport.Click += btnExport_Click;
            btnLogout.Click += btnLogout_Click;

            // Printing
            printDocument = new PrintDocument();
            printDocument.PrintPage += printDocument_PrintPage;

            // Initial data
            LoadSummaryCards();
            GenerateReport();
        }

        // ==========================================
        // SUMMARY CARDS
        // ==========================================

        private void LoadSummaryCards()
        {
            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    lblStudentsValue.Text = ExecuteCount(
                        connection,
                        "SELECT COUNT(*) FROM Students WHERE Status = 'Active';"
                    ).ToString();

                    lblEquipmentValue.Text = ExecuteCount(
                        connection,
                        "SELECT COALESCE(SUM(Quantity), 0) FROM Equipment;"
                    ).ToString();

                    lblBorrowedValue.Text = ExecuteCount(
                        connection,
                        @"SELECT COUNT(*)
                          FROM BorrowRecords
                          WHERE Status IN ('Borrowed', 'Partially Returned');"
                    ).ToString();

                    lblReturnedValue.Text = ExecuteCount(
                        connection,
                        "SELECT COUNT(*) FROM BorrowRecords WHERE Status = 'Returned';"
                    ).ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load report summaries: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private int ExecuteCount(
            SQLiteConnection connection,
            string query)
        {
            using (SQLiteCommand command =
                new SQLiteCommand(query, connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // ==========================================
        // GENERATE REPORT
        // ==========================================

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }


        private void GenerateReport()
        {
            if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
            {
                MessageBox.Show(
                    "End date cannot be earlier than start date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string reportType = cmbReportType.Text;
            string search = txtSearch.Text.Trim();

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = "";
                    string dateColumn = "";

                    // ----------------------------------
                    // ALL TRANSACTIONS / BORROWING REPORTS
                    // CURRENTLY BORROWED / OVERDUE
                    // ----------------------------------

                    if (reportType == "All Transactions" ||
                        reportType == "Borrowing Reports" ||
                        reportType == "Currently Borrowed" ||
                        reportType == "Overdue Equipment")
                    {
                        query = @"
                    SELECT
                        B.BorrowID AS TransactionID,
                        S.StudentNumber AS StudentID,
                        S.FirstName || ' ' || S.LastName AS StudentName,
                        E.EquipmentName AS EquipmentName,
                        B.Quantity AS Quantity,
                        B.BorrowDate AS BorrowDate,
                        B.ExpectedReturnDate AS ExpectedReturn,
                        (
                            SELECT MAX(R.ReturnDate)
                            FROM ReturnRecords R
                            WHERE R.BorrowID = B.BorrowID
                        ) AS ActualReturn,
                        B.Status AS Status
                    FROM BorrowRecords B
                    INNER JOIN Students S
                        ON B.StudentID = S.StudentID
                    INNER JOIN Equipment E
                        ON B.EquipmentID = E.EquipmentID
                    WHERE 1 = 1";

                        dateColumn = "B.BorrowDate";

                        if (reportType == "Currently Borrowed")
                        {
                            query += @"
                        AND B.Status IN
                        ('Borrowed', 'Partially Returned')";
                        }
                        else if (reportType == "Overdue Equipment")
                        {
                            query += @"
                        AND B.Status IN
                        ('Borrowed', 'Partially Returned')
                        AND date(B.ExpectedReturnDate) <
                            date('now', 'localtime')";
                        }
                    }

                    // ----------------------------------
                    // RETURN REPORTS
                    // ----------------------------------

                    else if (reportType == "Return Reports")
                    {
                        query = @"
                    SELECT
                        R.ReturnID AS TransactionID,
                        S.StudentNumber AS StudentID,
                        S.FirstName || ' ' || S.LastName AS StudentName,
                        E.EquipmentName AS EquipmentName,
                        R.QuantityReturned AS Quantity,
                        B.BorrowDate AS BorrowDate,
                        B.ExpectedReturnDate AS ExpectedReturn,
                        R.ReturnDate AS ActualReturn,
                        R.ConditionOnReturn AS Status
                    FROM ReturnRecords R
                    INNER JOIN BorrowRecords B
                        ON R.BorrowID = B.BorrowID
                    INNER JOIN Students S
                        ON B.StudentID = S.StudentID
                    INNER JOIN Equipment E
                        ON B.EquipmentID = E.EquipmentID
                    WHERE 1 = 1";

                        dateColumn = "R.ReturnDate";
                    }

                    // ----------------------------------
                    // EQUIPMENT INVENTORY / DAMAGED
                    // ----------------------------------

                    else if (reportType == "Equipment Inventory" ||
                             reportType == "Damaged Equipment")
                    {
                        query = @"
                    SELECT
                        E.EquipmentID AS TransactionID,
                        E.EquipmentCode AS StudentID,
                        E.EquipmentName AS StudentName,
                        COALESCE(E.Category, '') AS EquipmentName,
                        E.Quantity AS Quantity,
                        E.DateAdded AS BorrowDate,
                        E.AvailableQuantity AS ExpectedReturn,
                        '' AS ActualReturn,
                        E.EquipmentCondition AS Status
                    FROM Equipment E
                    WHERE 1 = 1";

                        dateColumn = "E.DateAdded";

                        if (reportType == "Damaged Equipment")
                        {
                            query += @"
                        AND (
                            E.EquipmentCondition = 'Damaged'
                            OR EXISTS (
                                SELECT 1
                                FROM ReturnRecords RR
                                INNER JOIN BorrowRecords BB
                                    ON RR.BorrowID = BB.BorrowID
                                WHERE BB.EquipmentID = E.EquipmentID
                                AND RR.ConditionOnReturn = 'Damaged'
                            )
                        )";
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            "Please select a valid report type."
                        );
                        return;
                    }

                    // ----------------------------------
                    // DATE FILTER
                    // ----------------------------------

                    query += @"
                AND date(" + dateColumn + @") >= date(@startDate)
                AND date(" + dateColumn + @") < date(@endDate)";

                    // ----------------------------------
                    // OUTER SEARCH FILTER
                    // ----------------------------------

                    query = @"
                SELECT *
                FROM (
                    " + query + @"
                ) AS ReportData
                WHERE
                    CAST(TransactionID AS TEXT) LIKE @search
                    OR CAST(StudentID AS TEXT) LIKE @search
                    OR StudentName LIKE @search
                    OR EquipmentName LIKE @search
                    OR Status LIKE @search
                ORDER BY TransactionID DESC;";

                    // ----------------------------------
                    // EXECUTE QUERY
                    // ----------------------------------

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@startDate",
                            dtpStartDate.Value.ToString("yyyy-MM-dd")
                        );

                        command.Parameters.AddWithValue(
                            "@endDate",
                            dtpEndDate.Value.Date.AddDays(1).ToString("yyyy-MM-dd")
                        );

                        command.Parameters.AddWithValue(
                            "@search",
                            "%" + search + "%"
                        );

                        DataTable table = new DataTable();

                        using (SQLiteDataAdapter adapter =
                            new SQLiteDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }

                        currentReport = table;

                        DisplayReport(table, reportType);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to generate report: " + ex.Message,
                    "Report Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // ==========================================
        // DISPLAY REPORT IN DATAGRIDVIEW
        // ==========================================

        private void DisplayReport(
            DataTable table,
            string reportType)
        {
            dgvReports.AutoGenerateColumns = false;

            dgvReports.Columns[0].DataPropertyName = "TransactionID";
            dgvReports.Columns[1].DataPropertyName = "StudentID";
            dgvReports.Columns[2].DataPropertyName = "StudentName";
            dgvReports.Columns[3].DataPropertyName = "EquipmentName";
            dgvReports.Columns[4].DataPropertyName = "Quantity";
            dgvReports.Columns[5].DataPropertyName = "BorrowDate";
            dgvReports.Columns[6].DataPropertyName = "ExpectedReturn";
            dgvReports.Columns[7].DataPropertyName = "ActualReturn";
            dgvReports.Columns[8].DataPropertyName = "Status";

            if (reportType == "Equipment Inventory" ||
                reportType == "Damaged Equipment")
            {
                dgvReports.Columns[0].HeaderText = "Equipment ID";
                dgvReports.Columns[1].HeaderText = "Equipment Code";
                dgvReports.Columns[2].HeaderText = "Equipment Name";
                dgvReports.Columns[3].HeaderText = "Category";
                dgvReports.Columns[4].HeaderText = "Total Qty";
                dgvReports.Columns[5].HeaderText = "Date Added";
                dgvReports.Columns[6].HeaderText = "Available Qty";
                dgvReports.Columns[7].HeaderText = " ";
                dgvReports.Columns[8].HeaderText = "Condition";
            }
            else if (reportType == "Return Reports")
            {
                dgvReports.Columns[0].HeaderText = "Return ID";
                dgvReports.Columns[7].HeaderText = "Return Date";
                dgvReports.Columns[8].HeaderText = "Condition";
            }
            else
            {
                dgvReports.Columns[0].HeaderText = "Borrow ID";
                dgvReports.Columns[1].HeaderText = "Student Number";
                dgvReports.Columns[2].HeaderText = "Student Name";
                dgvReports.Columns[3].HeaderText = "Equipment Name";
                dgvReports.Columns[4].HeaderText = "Quantity";
                dgvReports.Columns[5].HeaderText = "Borrow Date";
                dgvReports.Columns[6].HeaderText = "Expected Return";
                dgvReports.Columns[7].HeaderText = "Actual Return";
                dgvReports.Columns[8].HeaderText = "Status";
            }

            dgvReports.DataSource = table;

            lblRecords.Text =
                "Report Records (" + table.Rows.Count + ")";
        }

        // ==========================================
        // RESET FILTERS
        // ==========================================

        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = 0;

            dtpStartDate.Value = DateTime.Today.AddDays(-30);
            dtpEndDate.Value = DateTime.Today;

            txtSearch.Clear();

            GenerateReport();
            LoadSummaryCards();
        }

        // ==========================================
        // EXPORT REPORT TO CSV
        // ==========================================

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (currentReport == null || currentReport.Rows.Count == 0)
            {
                MessageBox.Show(
                    "There are no records to export.",
                    "Export Report",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV File (*.csv)|*.csv";
                saveDialog.Title = "Export Report";
                saveDialog.FileName =
                    cmbReportType.Text.Replace(" ", "_") + "_Report.csv";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    using (StreamWriter writer =
                        new StreamWriter(saveDialog.FileName, false, Encoding.UTF8))
                    {
                        // Column headers
                        for (int i = 0; i < dgvReports.Columns.Count; i++)
                        {
                            writer.Write(EscapeCsv(
                                dgvReports.Columns[i].HeaderText
                            ));

                            if (i < dgvReports.Columns.Count - 1)
                                writer.Write(",");
                        }

                        writer.WriteLine();

                        // Report rows
                        foreach (DataGridViewRow row in dgvReports.Rows)
                        {
                            if (row.IsNewRow)
                                continue;

                            for (int i = 0; i < dgvReports.Columns.Count; i++)
                            {
                                object value = row.Cells[i].Value;

                                writer.Write(EscapeCsv(
                                    value == null ? "" : value.ToString()
                                ));

                                if (i < dgvReports.Columns.Count - 1)
                                    writer.Write(",");
                            }

                            writer.WriteLine();
                        }
                    }

                    MessageBox.Show(
                        "Report exported successfully!",
                        "Export Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to export report: " + ex.Message,
                        "Export Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private string EscapeCsv(string value)
        {
            if (value == null)
                return "";

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // ==========================================
        // PRINT REPORT
        // ==========================================

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (currentReport == null || currentReport.Rows.Count == 0)
            {
                MessageBox.Show(
                    "There are no records to print.",
                    "Print Report",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            try
            {
                printRowIndex = 0;

                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = printDocument;
                    preview.Width = 1000;
                    preview.Height = 700;
                    preview.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to print report: " + ex.Message,
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void printDocument_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            Font titleFont = new Font("Arial", 16, FontStyle.Bold);
            Font headerFont = new Font("Arial", 9, FontStyle.Bold);
            Font rowFont = new Font("Arial", 8);

            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;

            float lineHeight = 24;

            e.Graphics.DrawString(
                "LEBS - " + cmbReportType.Text,
                titleFont,
                Brushes.Black,
                x,
                y
            );

            y += 35;

            e.Graphics.DrawString(
                "Date Range: " +
                dtpStartDate.Value.ToShortDateString() +
                " - " +
                dtpEndDate.Value.ToShortDateString(),
                rowFont,
                Brushes.Black,
                x,
                y
            );

            y += 35;

            // Print column headings
            string headings = "";

            foreach (DataGridViewColumn column in dgvReports.Columns)
            {
                headings += column.HeaderText + " | ";
            }

            e.Graphics.DrawString(
                headings,
                headerFont,
                Brushes.Black,
                x,
                y
            );

            y += lineHeight;

            // Print records
            while (printRowIndex < dgvReports.Rows.Count)
            {
                DataGridViewRow row =
                    dgvReports.Rows[printRowIndex];

                string line = "";

                foreach (DataGridViewCell cell in row.Cells)
                {
                    string value = cell.Value == null
                        ? ""
                        : cell.Value.ToString();

                    line += value + " | ";
                }

                if (y + lineHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                e.Graphics.DrawString(
                    line,
                    rowFont,
                    Brushes.Black,
                    x,
                    y
                );

                y += lineHeight;
                printRowIndex++;
            }

            e.HasMorePages = false;
            printRowIndex = 0;
        }

        // ==========================================
        // SIDEBAR NAVIGATION
        // ==========================================

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Form2 dashboard = new Form2();
            dashboard.Show();
            this.Hide();
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            Form3 students = new Form3();
            students.Show();
            this.Hide();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            Form4 staff = new Form4();
            staff.Show();
            this.Hide();
        }

        private void btnEquipment_Click(object sender, EventArgs e)
        {
            Form5 equipment = new Form5();
            equipment.Show();
            this.Hide();
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            Form6 borrow = new Form6();
            borrow.Show();
            this.Hide();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            // Already on the Reports page.
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            Form9 settings = new Form9();
            settings.Show();
            this.Hide();
        }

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
                Form1 login = new Form1();
                login.Show();
                this.Close();
            }
        }

        private void btnUserMng_Click(object sender, EventArgs e)
        {
            Form10 usermng = new Form10();
            usermng.Show();
            this.Hide();
        }
    }
}
