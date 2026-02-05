using karaikudi.Models;
using Microsoft.EntityFrameworkCore;

namespace karaikudi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Business> Businesses { get; set; }
    }
}
