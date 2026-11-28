
using System;
using System.Data.SQLite;
using System.IO;

namespace LoginApp
{
    public class DatabaseHelper
    {
        private static string databasePath =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Database",
                "LEBS.db"
            );

        public static string GetDatabasePath()
        {
            return databasePath;
        }

        private static string connectionString =
            "Data Source=" + databasePath +
            ";Version=3;Foreign Keys=True;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SQLiteConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
