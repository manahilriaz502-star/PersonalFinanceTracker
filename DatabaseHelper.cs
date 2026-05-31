using System;
using System.Data;
using Microsoft.Data.Sqlite;

namespace PersonalFinanceTracker
{
    public static class DatabaseHelper
    {
        private static string connectionString = "Data Source=finance.db;";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        public static void InitializeDatabase()
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                // Enable foreign key support
                using (var pragmaCmd = new SqliteCommand("PRAGMA foreign_keys = ON;", conn))
                {
                    pragmaCmd.ExecuteNonQuery();
                }

                // Create Categories table
                string sqlCat = @"CREATE TABLE IF NOT EXISTS Categories (
                                    CategoryID INTEGER PRIMARY KEY AUTOINCREMENT,
                                    CategoryName TEXT NOT NULL UNIQUE);";
                using (var cmd = new SqliteCommand(sqlCat, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Create Transactions table
                string sqlTrans = @"CREATE TABLE IF NOT EXISTS Transactions (
                                        TransactionID INTEGER PRIMARY KEY AUTOINCREMENT,
                                        Amount REAL NOT NULL,
                                        Type TEXT NOT NULL,
                                        Date TEXT NOT NULL,
                                        Description TEXT,
                                        CategoryID INTEGER,
                                        FOREIGN KEY(CategoryID) REFERENCES Categories(CategoryID) ON DELETE SET NULL);";
                using (var cmd = new SqliteCommand(sqlTrans, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Seed default categories if table is empty
                string checkCat = "SELECT COUNT(*) FROM Categories;";
                using (var cmd = new SqliteCommand(checkCat, conn))
                {
                    var result = cmd.ExecuteScalar();
                    long count = result != null ? Convert.ToInt64(result) : 0;
                    if (count == 0)
                    {
                        string seed = @"INSERT INTO Categories (CategoryName) 
                                        VALUES ('Food'), ('Salary'), ('Rent'), ('Utilities');";
                        using (var seedCmd = new SqliteCommand(seed, conn))
                        {
                            seedCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    }
}