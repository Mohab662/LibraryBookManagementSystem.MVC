using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryBookManagementSystem.Models
{
    public enum Category
    {
        Novel,
        Science,
        History,
        Technology
    }

    public class Book
    {
        public int Id { get; set; }

        [StringLength(50)]
        [Required]
        public string Title { get; set; }

        [StringLength(30)]
        [Required]
        public string AuthorName { get; set; }

        [DataType(DataType.Date)]
        [Remote("PDate", "Books", ErrorMessage = "PublicationDate Must Between 1800 : 2025")]
        public DateOnly PublicationDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        public bool IsAvailable { get; set; }

        public Category Category { get; set; }

        [ForeignKey("Author")]
        public int AuthorId { get; set; }
        public Author? Author { get; set; }  
    }
}
