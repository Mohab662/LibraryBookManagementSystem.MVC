using LibraryBookManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryBookManagementSystem.Context
{
    public class LibraryContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=LibrarySystemDB;Trusted_Connection=True;Encrypt=False");
        }
        public DbSet<Book> books { get; set; }
        public DbSet<Author> Authors { get; set; }
    }
}
