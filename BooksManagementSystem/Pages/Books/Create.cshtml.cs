using BooksManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace BooksManagementSystem.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly string _connectionString;

        public CreateModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
        }

        [BindProperty]
        public Book NewBook { get; set; } = new();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string sql = @"INSERT INTO dbo.books (Title, Author, Publisher, Category, Description, PublishedYear, Status)
                           VALUES (@Title, @Author, @Publisher, @Category, @Description, @PublishedYear, @Status)";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Title", NewBook.Title);
            command.Parameters.AddWithValue("@Author", NewBook.Author);
            command.Parameters.AddWithValue("@Publisher", (object?)NewBook.Publisher ?? DBNull.Value);
            command.Parameters.AddWithValue("@Category", (object?)NewBook.Category ?? DBNull.Value);
            command.Parameters.AddWithValue("@Description", (object?)NewBook.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@PublishedYear", NewBook.PublishedYear);
            command.Parameters.AddWithValue("@Status", NewBook.Status);

            connection.Open();
            command.ExecuteNonQuery();

            return RedirectToPage("Index");
        }
    }
}
