# Bookstore Management System

A Windows Forms desktop app for managing a bookstore's data, built with C#, .NET 8 and SQL Server.

## Features

- List, add, edit and delete books
- List customers
- Fill the database with sample books, customers and orders in one click
- The database and its tables are created automatically on first run

Orders and order items exist in the database schema but do not have a screen yet.

## Tech stack

C#, .NET 8, Windows Forms, SQL Server, Dapper, ADO.NET

## Database schema

```mermaid
erDiagram
    Customers ||--o{ Orders : places
    Orders ||--o{ OrderItems : contains
    Books ||--o{ OrderItems : "appears in"
```

## Project structure

| Path | Purpose |
| --- | --- |
| `Entities/` | Book, Customer, Order and OrderItem classes |
| `Repositories/` | Data access with Dapper (repository pattern) |
| `TableManager.cs` | Creates the database and tables |
| `DataInserter.cs` | Inserts the sample data |
| `FormHome.cs`, `FormInsertBook.cs` | Main window and the add/edit window |

## Getting started

Requires Windows, the .NET 8 SDK (or Visual Studio 2022) and SQL Server Express.

```powershell
dotnet run --project PDA_APT_Project
```

The app connects to `.\SQLEXPRESS` with Windows authentication by default. To use another server:

```powershell
$env:BOOKSTORE_DB = "Data Source=SERVER;Initial Catalog=DB_1;Integrated Security=True;Encrypt=False"
```
