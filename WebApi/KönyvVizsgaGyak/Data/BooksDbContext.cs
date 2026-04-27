using KönyvVizsgaGyak.Models;
using Microsoft.EntityFrameworkCore;

namespace KönyvVizsgaGyak.Data
{
    public class BooksDbContext: DbContext
    {
        public BooksDbContext(DbContextOptions<BooksDbContext> options) : base(options) { }

        public DbSet<Books> Books { get; set; }
        public DbSet<Authors> Authors { get; set; } 
    }
}
