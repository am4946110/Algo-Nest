using Microsoft.EntityFrameworkCore;

namespace AlgoNest.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Translation> Translations { get; set; }
    }
    public class Translation
    {
        public int Id { get; set; }
        public string Culture { get; set; } // "en", "ar"
        public string Key { get; set; }
        public string Value { get; set; }
    }
}