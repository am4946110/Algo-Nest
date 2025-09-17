using Azure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web;

namespace AlgoNest.Models
{
    public class AlgoNestDB : DbContext
    {
        public AlgoNestDB(DbContextOptions<AlgoNestDB> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // تعليق حذف سلسلة المنشورات إذا حُذفت التصنيفات
            modelBuilder.Entity<Post>()
                .HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Post>()
                .HasOne(p => p.Author)
                .WithMany()
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reaction>()
                .HasOne(r => r.Post)
                .WithMany()
                .HasForeignKey(r => r.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Reaction>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Post)
                .WithMany()
                .HasForeignKey(c => c.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

        }



        public DbSet<User> User { get; set; }
        public DbSet<Post> Post { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<PostCategory> PostCategory { get; set; }
        public DbSet<Tag> Tag { get; set; }
        public DbSet<PostTag> PostTag { get; set; }
        public DbSet<Comment> Comment { get; set; }
        public DbSet<NewsletterSubscriber> NewsletterSubscriber { get; set; }
        public DbSet<Reaction> Reaction { get; set; }
        public DbSet<ContactMessage> ContactMessage { get; set; }

    }

    [Table("User" , Schema = "US")]
    public class User
    {
        [NotMapped]
        public string Id { get; set; }
        [Key]
        public Guid UserId { get; set; } = Guid.NewGuid();
        [Display(Name = "name")]
        public string? Username { get; set; }
        [Display(Name = "E_Mail")]
        [EmailAddress]
        public string? Email { get; set; }
        [Display(Name = "Profile Image")]
        [Required]
        public byte[]? ProfileImage { get; set; }
        [NotMapped]
        public IFormFile? FormFile { get; set; }
        [Display(Name = "Create At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

   
        public ICollection<Post> Posts { get; set; } = new List<Post>();

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        
        public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();

    }

    [Table("Posts", Schema = "po")]
    public class Post
    {
        [NotMapped]
        public string Id { get; set; }
        [Key]
        public Guid PostId { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string TitleEn { get; set; }
        [DataType(DataType.Html)]
        public string Content { get; set; }
        public string ContentEn { get; set; }
        public byte[]? CoverImage { get; set; }       // يتم تخزين الصورة كـ byte[]
        [NotMapped]
        public IFormFile? FormFile { get; set; }
        [NotMapped]
        public string? CoverImageContentType { get; set; }
        // لا يُخزن في قاعدة البيانات، فقط لاستقبال الملف من النموذج
        public Guid AuthorId { get; set; }
        public User Author { get; set; }
        public DateTime PublishedAt { get; set; } 
        public Guid CategoryId { get; set; } // FK
        public Category Category { get; set; }
        
        public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
      
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();

        public static implicit operator Post?(Categorie? v)
        {
            throw new NotImplementedException();
        }
    }

    [Table("Category", Schema = "ca")]
    public class Category
    {
        [NotMapped]
        public string Id { get; set; }
        [Key]
        public Guid CategoryId { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Slug { get; set; }
        public string? Description { get; set; }
        public ICollection<PostCategory> PostCategories { get; set; }
        public DbSet<Post> Post { get; set; }

    }

    [Table("PostCategory", Schema = "pc")]
    public class PostCategory
    {
        [NotMapped]
        public string Id { get; set; }
        [Key]
        public Guid PostCategoryId { get; set; } = Guid.NewGuid();
        public Guid PostId { get; set; }
        public Post Post { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
    }

    [Table("Tag" , Schema ="Ta")]
    public class Tag
    {
        [NotMapped]
        public string Id { get; set; }
        [Key]
        public Guid TagId { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Slug { get; set; }
        public ICollection<PostTag> PostTags { get; set; }
    }

    [Table("PostTag" , Schema = "pt")]
    public class PostTag
    {
        [NotMapped]
        public string Id { get; set; }
        [Key]
        public Guid PostTagId { get; set; } = Guid.NewGuid();
        public Guid PostId { get; set; }
        public Post Post { get; set; }
        public Guid TagId { get; set; }
        public Tag Tag { get; set; }
    }

    [Table("Comment", Schema ="co")]
    public class Comment
    {
        [NotMapped]
        public string Id { get; set; }
        [Key]
        public Guid CommentId { get; set; } = Guid.NewGuid();
        public Guid PostId { get; set; }
        public Post Post { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsApproved { get; set; }
       
    }

    [Table("NewsletterSubscriber", Schema ="NlS")]
    public class NewsletterSubscriber
    {
        [NotMapped]
        public string Id { get; set; }
        [Key]
        public Guid SubscriberId { get; set; } = Guid.NewGuid();
        [EmailAddress]
        public string Email { get; set; }
        public DateTime SubscribedAt { get; set; } = DateTime.Now;
        public bool IsConfirmed { get; set; }
    }

    [Table("Reaction", Schema ="Re")]
    public class Reaction
    {
        [NotMapped]
        public string Id { get; set; }

        [Key]
        public Guid ReactionId { get; set; } = Guid.NewGuid();
        public Guid PostId { get; set; }
        public Post Post { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
        public string Type { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    [Table("ContactMessage", Schema ="CM")]
    public class ContactMessage
    {
        [NotMapped]
        public string Id { get; set; }
        [Key]
        public Guid MessageId { get; set; }  = Guid.NewGuid();
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime SentAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; }
    }

}
