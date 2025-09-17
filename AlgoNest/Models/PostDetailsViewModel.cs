namespace AlgoNest.Models
{
    public class PostDetailsViewModel
    {
        public Post Post { get; set; }
        public List<Category> Categories { get; set; }
        public List<Tag> Tags { get; set; }
        public List<Comment> Comments { get; set; }
        public List<Reaction> Reactions { get; set; }
        public string PostProtectedId { get; internal set; }
    }
}
