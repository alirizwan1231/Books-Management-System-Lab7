# Books Management System — SMT Lab 07

A web application to manage the book records of a library. Books can be added,
viewed, searched, edited and deleted. This project is Lab 07 of the Software
Modeling Technologies (Lab) course.

**Prepared by:** Ali Rizwan (25-ST-020)
**Class:** BS Software Engineering Technology, Semester 3 (B), PTUT Lahore
**Submitted to:** Sir Umar Hayat

## Features

- Book list with search by title or author
- Add a new book (title, author, publisher, category, description, published year, status)
- Edit any book record
- Delete a record with a confirmation page
- Form validation with data annotations

## Technology

- ASP.NET Core Razor Pages (.NET 10)
- ADO.NET (Microsoft.Data.SqlClient) with parameterized SQL queries
- SQL Server LocalDB database
- Bootstrap 5

## Database setup

1. Open `database.sql` in SQL Server Management Studio (or Visual Studio SQL
   Server Object Explorer) and run it. It creates the `BooksManagementDB`
   database, the `dbo.books` table and five sample records.
2. If your SQL Server name is different, update the `DefaultConnection`
   string in `BooksManagementSystem/appsettings.json`.

## How to run

1. Open `BooksManagementSystem/BooksManagementSystem.csproj` in Visual Studio 2022 or later.
2. Press **F5** (or run `dotnet run` inside the project folder).
3. Open the **Books** page from the top menu.
