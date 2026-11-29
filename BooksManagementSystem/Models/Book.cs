using System.ComponentModel.DataAnnotations;

namespace BooksManagementSystem.Models
{
    // Book entity of the Books Management System (SMT Lab 07).
    // One row of this class is one record of the dbo.books table.
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book title is required.")]
        [StringLength(60, ErrorMessage = "Title can be at most 60 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author name is required.")]
        [StringLength(60)]
        public string Author { get; set; } = string.Empty;

        [StringLength(60)]
        public string? Publisher { get; set; }

        [StringLength(40)]
        public string? Category { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        [Range(1900, 2100, ErrorMessage = "Enter a valid published year.")]
        public int PublishedYear { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Available";
    }
}
