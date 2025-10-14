using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace AheraTaera.Infrastructure
{
    public static class DbInitializer
    {
        public static void EnsureDatabase()
        {
            string dbPath = SqliteFactory.GetDbPath();
            string dbDir = Path.GetDirectoryName(dbPath)!;

            if (!Directory.Exists(dbDir))
            {
                Directory.CreateDirectory(dbDir);
            }

            if (!File.Exists(dbPath))
            {
                Console.WriteLine("app.db will be created.");

                string sqlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database", "buildtable.sql");

                if (File.Exists(sqlPath))
                {
                    string script = File.ReadAllText(sqlPath);

                    using var conn = SqliteFactory.CreateConnection();
                    conn.Open();

                  
                    var statements = script.Split(';', StringSplitOptions.RemoveEmptyEntries);
                    foreach (var stmt in statements)
                    {
                        var sql = stmt.Trim();
                        if (string.IsNullOrWhiteSpace(sql)) continue;

                        using var cmd = conn.CreateCommand();
                        cmd.CommandText = sql + ";";
                        cmd.ExecuteNonQuery();
                    }

                    Console.WriteLine("buildtable.sql executed, tables created.");
                }
                else
                {
                    Console.WriteLine("buildtable.sql not found, database created without tables.");
                }
            }
            else
            {
                Console.WriteLine("Database already exists, skipping initialization.");
            }
        }
    }
}
