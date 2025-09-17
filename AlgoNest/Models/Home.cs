
namespace AlgoNest.Models
{
    public class Categorie
    {
        public Category Category { get; set; }

        public List<Category> Categories { get; set; }

        public List<Post> Posts { get; set; }
        public List<Tag> Tags { get; set; }
        public List<Comment> Comments { get; set; }
        public Comment NewComment { get; set; }
        public List<Reaction> Reactions { get; set; }
        public Comment Comment { get; set; } = new Comment();

       

    }
    public class ProfileViewModel
    {
        public MyUser CurrentUser { get; set; }  
        public IEnumerable<User> Users { get; set; }  // جميع المستخدمين بمعلوماتهم
        public string EncryptedId { get; set; }
        
    }


    public class CategoryViewModel
    {
        public string Id { get; set; } // مشفّر
        public string Name { get; set; }
        public Guid RealId { get; set; }    // الـ Guid الأصلي

        public string Slug { get; set; }
        public List<PostViewModel> Posts { get; set; }
        public object CategoryId { get; internal set; }
    }

    public class PostViewModel
    {
        public string Id { get; set; }       // PostId مشفر (للروابط)
        public string Title { get; set; }
        public string TitleEn { get; set; }
        public string Content { get; set; }
        public string ContentEn { get; set; }
        public byte[] CoverImage { get; set; }

        public Guid CategoryId { get; set; }     // الـ Guid الحقيقي
        public string CategoryName { get; set; }
        public string CategorySlug { get; set; }

        public string AuthorName { get; set; }
        public DateTime PublishedAt { get; internal set; }
    }


    public class Home
    {
        public IEnumerable<CategoryViewModel> Categories { get; set; }
        public IEnumerable<PostViewModel> Posts { get; set; }
        public PostViewModel LatestPost { get; set; }

        public string key  { get; set; }

       
    }

}


