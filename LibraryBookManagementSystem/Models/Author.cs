using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LibraryBookManagementSystem.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required, StringLength(30)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Bio { get; set; }

        [DataType(DataType.Date)]
        [Remote("DOB", "Authors",ErrorMessage ="DOB Must Between 1800 : 2010")]
        public DateOnly DateOfBirth { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
