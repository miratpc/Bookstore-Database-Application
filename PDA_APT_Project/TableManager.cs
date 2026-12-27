using System;
using System.Data.SqlClient;

namespace PDA_APT_Project
{
    public class TableManager
    {
        private SqlConnection connection;

        public TableManager(SqlConnection connection)
        {
            this.connection = connection;
        }

        public static void EnsureDatabaseExists(string dsn)
        {
            var builder = new SqlConnectionStringBuilder(dsn);
            string database = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var master = new SqlConnection(builder.ConnectionString))
            using (var cmd = new SqlCommand("IF DB_ID(@name) IS NULL BEGIN DECLARE @sql NVARCHAR(300) = N'CREATE DATABASE ' + QUOTENAME(@name); EXEC(@sql); END", master))
            {
                cmd.Parameters.AddWithValue("@name", database);
                master.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void CreateBooksTable()
        {
            string commandText = @"IF OBJECT_ID('dbo.Books') IS NULL CREATE TABLE [dbo].[Books] 
            (
                [ID] INT NOT NULL PRIMARY KEY IDENTITY,
                [BookName] NVARCHAR(50) NULL,
                [Author] NVARCHAR(50) NULL,
                [Price] NVARCHAR(50) NULL,
                [PageNumber] INT NULL
                
            )";

            using (SqlCommand cmd = new SqlCommand(commandText, connection))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public void CreateCustomersTable()
        {
            string commandText = @"IF OBJECT_ID('dbo.Customers') IS NULL CREATE TABLE [dbo].[Customers]
            (
                [ID] INT NOT NULL PRIMARY KEY IDENTITY,
                [Name] NVARCHAR(50) NULL,
                [Email] NVARCHAR(50) NULL,
                [Phone] NVARCHAR(20) NULL
            )";

            using (SqlCommand cmd = new SqlCommand(commandText, connection))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public void CreateOrdersTable()
        {
            string commandText = @"IF OBJECT_ID('dbo.Orders') IS NULL CREATE TABLE [dbo].[Orders]
            (
                [ID] INT NOT NULL PRIMARY KEY IDENTITY,
                [CustomerId] INT NOT NULL,
                [OrderDate] DATETIME NULL,
                FOREIGN KEY (CustomerId) REFERENCES Customers(ID)
            )";

            using (SqlCommand cmd = new SqlCommand(commandText, connection))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public void CreateOrderItemsTable()
        {
            string commandText = @"IF OBJECT_ID('dbo.OrderItems') IS NULL CREATE TABLE [dbo].[OrderItems]
            (
                [ID] INT NOT NULL PRIMARY KEY IDENTITY,
                [OrderId] INT NOT NULL,
                [BookId] INT NOT NULL,
                [Quantity] INT NOT NULL,
                FOREIGN KEY (OrderId) REFERENCES Orders(ID),
                FOREIGN KEY (BookId) REFERENCES Books(ID)
            )";

            using (SqlCommand cmd = new SqlCommand(commandText, connection))
            {
                cmd.ExecuteNonQuery();
            }
        }

  /*      public void CreateDeliveriesTable()
        {
            string commandText = @"CREATE TABLE [dbo].[Deliveries]
            (
                [ID] INT NOT NULL PRIMARY KEY IDENTITY,
                [OrderId] INT NOT NULL,
                [DeliveryDate] DATETIME NULL,
                [Status] NVARCHAR(50) NULL,
                FOREIGN KEY (OrderId) REFERENCES Orders(ID)
            )";

            using (SqlCommand cmd = new SqlCommand(commandText, connection))
            {
                cmd.ExecuteNonQuery();
            }
        }*/
    }
}
