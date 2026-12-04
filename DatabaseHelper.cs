
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;

namespace LoginApp
{
    /// <summary>
    /// Central SQL Server access point for the LEBS application.
    /// The connection string is read from App.config so each machine can
    /// point at its own local SQL Server instance.
    /// </summary>
    public static class DatabaseHelper
    {
        private const string ConnectionStringName = "LEBS";
        private const string DefaultDatabaseName = "LEBS";
        private const string ScriptResourceName =
            "LoginApp.Database.LEBS_SQLServer.sql";

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings setting =
                    ConfigurationManager.ConnectionStrings[ConnectionStringName];

                if (setting == null ||
                    string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    throw new ConfigurationErrorsException(
                        "The LEBS SQL Server connection string is missing. " +
                        "Add a connection string named \"" +
                        ConnectionStringName + "\" to App.config.");
                }

                return setting.ConnectionString;
            }
        }

        public static string DatabaseName
        {
            get
            {
                SqlConnectionStringBuilder builder =
                    new SqlConnectionStringBuilder(ConnectionString);

                return string.IsNullOrWhiteSpace(builder.InitialCatalog)
                    ? DefaultDatabaseName
                    : builder.InitialCatalog;
            }
        }

        public static SqlConnection GetConnection()
        {
            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder(ConnectionString);

            if (string.IsNullOrWhiteSpace(builder.InitialCatalog))
                builder.InitialCatalog = DefaultDatabaseName;

            return new SqlConnection(builder.ConnectionString);
        }

        public static SqlConnection GetMasterConnection()
        {
            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder(ConnectionString);

            builder.InitialCatalog = "master";

            return new SqlConnection(builder.ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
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

        public static string GetConnectionDescription()
        {
            try
            {
                SqlConnectionStringBuilder builder =
                    new SqlConnectionStringBuilder(ConnectionString);

                string catalog = string.IsNullOrWhiteSpace(builder.InitialCatalog)
                    ? DefaultDatabaseName
                    : builder.InitialCatalog;

                return builder.DataSource + " / " + catalog;
            }
            catch (Exception)
            {
                return "the configured SQL Server instance";
            }
        }

        /// <summary>
        /// Creates the LEBS database when it does not exist and applies the
        /// idempotent SQL Server schema/data script from the embedded resource.
        /// </summary>
        public static void EnsureDatabase()
        {
            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder(ConnectionString);

            string databaseName = string.IsNullOrWhiteSpace(builder.InitialCatalog)
                ? DefaultDatabaseName
                : builder.InitialCatalog;

            string safeDatabaseName = databaseName.Replace("'", "''");

            string script = LoadMigrationScript()
                .Replace(
                    "IF DB_ID(N'LEBS') IS NULL",
                    "IF DB_ID(N'" + safeDatabaseName + "') IS NULL")
                .Replace(
                    "CREATE DATABASE [LEBS]",
                    "CREATE DATABASE " + QuoteIdentifier(databaseName))
                .Replace(
                    "USE [LEBS]",
                    "USE " + QuoteIdentifier(databaseName));

            using (SqlConnection connection = GetMasterConnection())
            {
                connection.Open();

                foreach (string batch in SplitSqlBatches(script))
                {
                    if (string.IsNullOrWhiteSpace(batch))
                        continue;

                    using (SqlCommand command = new SqlCommand(batch, connection))
                    {
                        command.CommandTimeout = 120;
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        private static string LoadMigrationScript()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            using (Stream stream =
                assembly.GetManifestResourceStream(ScriptResourceName))
            {
                if (stream == null)
                {
                    throw new InvalidOperationException(
                        "The embedded SQL Server migration script could not be found.");
                }

                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        private static string[] SplitSqlBatches(string script)
        {
            return Regex.Split(
                script,
                @"^\s*GO\s*(?:--.*)?$",
                RegexOptions.IgnoreCase | RegexOptions.Multiline);
        }

        public static string QuoteIdentifier(string value)
        {
            return "[" + value.Replace("]", "]]") + "]";
        }

        /// <summary>
        /// True when SQL Server rejected the statement because of a duplicate
        /// key (unique constraint/index or primary key).
        /// </summary>
        public static bool IsDuplicateKey(SqlException ex)
        {
            return ex != null && (ex.Number == 2627 || ex.Number == 2601);
        }

        /// <summary>
        /// True when SQL Server rejected the statement because of a
        /// foreign-key constraint.
        /// </summary>
        public static bool IsForeignKeyViolation(SqlException ex)
        {
            return ex != null && ex.Number == 547;
        }
    }
}
