using System;
using System.Windows.Forms;

namespace LoginApp
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Creates the local SQL Server database/schema on first run
                // and applies any missing tables in a safe, idempotent way.
                DatabaseHelper.EnsureDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to connect to the local Microsoft SQL Server database.\n\n" +
                    "Server: " + DatabaseHelper.GetConnectionDescription() + "\n\n" +
                    "Please make sure the SQL Server service is running and that " +
                    "the connection string in App.config is correct. You can also " +
                    "run Database\\LEBS_SQLServer.sql once in SQL Server Management " +
                    "Studio (SSMS).\n\n" +
                    "Details:\n" + ex.Message,
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            Application.Run(new Form1());
        }
    }
}
