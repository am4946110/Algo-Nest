using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlgoNest.Models
{
    public class Sitemap : DbContext
    {
        public Sitemap(DbContextOptions<Sitemap> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Visit> Visits { get; set; }
        public DbSet<VisitStatisticsViewModel> StatisticsViewModels { get; set; }
        public DbSet<CountryCount> counts { get; set; }
    }

    public class Visit
    {
        public int Id { get; set; }
        public string IpAddress { get; set; }
        public string Country { get; set; }
        public DateTime VisitTime { get; set; }
        public string? Language { get; internal set; }
        public string? UserAgent { get; internal set; }
        [NotMapped]
        public List<SelectListItem> Ranges { get; set; } = new() {
    new SelectListItem("Today", "today"),
    new SelectListItem("Week", "week"),
    new SelectListItem("Month", "month"),
    new SelectListItem("Years", "years")
};
        [NotMapped]
        public string SelectedRange { get; set; }

    }

    public class VisitStatisticsViewModel
    {
        public int Id { get; set; } 
        public int TotalVisits { get; set; }
        public int TodayVisits { get; set; }
        public List<CountryCount> TopCountries { get; set; }
    }

    public class CountryCount
    {
        [Key]
        public int CountryCountId { get; set; }
        public string Country { get; set; }
        public string Code { get; set; } // eg, us, sa, etc.
        public int Count { get; set; }
    }



    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public Categories Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class BlogPost
    {
        [Key]
        public int BlogPostId { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; }

        public string Content { get; set; }

        [MaxLength(100)]
        public string Author { get; set; }

        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }

    public class Categories
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(300)]
        public string Description { get; set; }

        public ICollection<Product> Products { get; set; }
    }

}
