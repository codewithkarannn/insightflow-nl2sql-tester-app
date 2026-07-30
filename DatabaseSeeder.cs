using Microsoft.Data.Sqlite;

namespace Nl2SqlPackageTester;

public static class DatabaseSeeder
{
    public static void SeedDatabase(string dbPath)
    {
        if (File.Exists(dbPath))
        {
            File.Delete(dbPath);
        }

        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            -- 1. Create Tables
            CREATE TABLE Customers (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT NOT NULL,
                Email TEXT NOT NULL,
                City TEXT NOT NULL,
                PasswordHash TEXT NOT NULL,
                CreditCardNumber TEXT NOT NULL
            );

            CREATE TABLE Products (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Category TEXT NOT NULL,
                Price REAL NOT NULL,
                StockQuantity INTEGER NOT NULL
            );

            CREATE TABLE Orders (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CustomerId INTEGER NOT NULL,
                ProductId INTEGER NOT NULL,
                OrderDate TEXT NOT NULL,
                Quantity INTEGER NOT NULL,
                TotalAmount REAL NOT NULL,
                FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
                FOREIGN KEY (ProductId) REFERENCES Products(Id)
            );

            -- 2. Insert Sample Data
            INSERT INTO Customers (FullName, Email, City, PasswordHash, CreditCardNumber) VALUES
            ('Karan Vishwakarma', 'karan@example.com', 'Mumbai', 'hash_secret_123', '4111-2222-3333-4444'),
            ('Rahul Sharma', 'rahul@example.com', 'Delhi', 'hash_secret_456', '5222-3333-4444-5555'),
            ('Priya Patel', 'priya@example.com', 'Mumbai', 'hash_secret_789', '4333-4444-5555-6666');

            INSERT INTO Products (Name, Category, Price, StockQuantity) VALUES
            ('Mechanical Keyboard', 'Electronics', 4999.00, 50),
            ('Ergonomic Mouse', 'Electronics', 1999.00, 120),
            ('USB-C Hub', 'Accessories', 1499.00, 200),
            ('Noise Cancelling Headphones', 'Electronics', 12999.00, 30);

            INSERT INTO Orders (CustomerId, ProductId, OrderDate, Quantity, TotalAmount) VALUES
            (1, 1, '2026-07-01', 1, 4999.00),
            (1, 3, '2026-07-05', 2, 2998.00),
            (2, 2, '2026-07-10', 1, 1999.00),
            (3, 4, '2026-07-15', 1, 12999.00);
            """;

        command.ExecuteNonQuery();
        Console.WriteLine($" Sample SQLite database created at: {Path.GetFullPath(dbPath)}\n");
    }
}