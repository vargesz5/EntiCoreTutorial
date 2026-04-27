using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tour.Models;

namespace Tour.Data
{
    internal class TourDbContext : DbContext
    {
        public DbSet<Versenyzo> Versenyzok { get; set; }
        public DbSet<Eredmeny> Eredmenyek { get; set; }
        public DbSet<Csapat> Csapatok { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data source=tour.sql");
        }
    }
}
