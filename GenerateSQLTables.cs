using System;
using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace SODV2202_Final
{
    class GenerateSQL
    {
        public void Generate()
        {
            string connectionString = "Data Source=passwordDB.sqlite";

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                ExecuteSqlFile(connection, "CreateDatabase.sql");

                try
                {
                    ExecuteSqlFile(connection, "InsertSampleUsers.sql");

                    MessageBox.Show("Database initialized successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqliteException ex)
                {
                    // Error code 19 = SQLITE_CONSTRAINT
                    if (ex.SqliteErrorCode == 19)
                    {
                        MessageBox.Show("Already Populated", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // we did not make this, this is just for loading the sql file instead of having it all in text here
        static void ExecuteSqlFile(SqliteConnection connection, string filePath)
        {
            string sql = File.ReadAllText(filePath);
            string[] commands = sql.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var commandText in commands)
            {
                if (!string.IsNullOrWhiteSpace(commandText))
                {
                    using var cmd = connection.CreateCommand();
                    cmd.CommandText = commandText.Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

}
