-- Books Management System (SMT Lab 07) - database script
-- Run this script in SQL Server / LocalDB before running the application.

CREATE DATABASE BooksManagementDB;
GO

USE BooksManagementDB;
GO

CREATE TABLE dbo.books
(
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Title         NVARCHAR(60)  NOT NULL,
    Author        NVARCHAR(60)  NOT NULL,
    Publisher     NVARCHAR(60)  NULL,
    Category      NVARCHAR(40)  NULL,
    Description   NVARCHAR(200) NULL,
    PublishedYear INT           NOT NULL DEFAULT 2020,
    Status        NVARCHAR(20)  NOT NULL DEFAULT 'Available'
);
GO

INSERT INTO dbo.books (Title, Author, Publisher, Category, Description, PublishedYear, Status)
VALUES
('Clean Code', 'Robert C. Martin', 'Prentice Hall', 'Programming', 'A handbook of agile software craftsmanship.', 2008, 'Available'),
('The Alchemist', 'Paulo Coelho', 'HarperOne', 'Novel', 'A fable about following your dream.', 1988, 'Issued'),
('A Brief History of Time', 'Stephen Hawking', 'Bantam', 'Science', 'A landmark volume in science writing.', 1988, 'Available'),
('Introduction to Algorithms', 'Thomas H. Cormen', 'MIT Press', 'Programming', 'The standard algorithms textbook.', 2009, 'Available'),
('Sapiens', 'Yuval Noah Harari', 'Harvill Secker', 'History', 'A brief history of humankind.', 2011, 'Reserved');
GO
