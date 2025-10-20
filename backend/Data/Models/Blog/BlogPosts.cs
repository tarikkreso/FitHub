namespace backend.Data.Models.Blog
{
    public class BlogPosts
    {
        public int BlogPostID { get; set; }
        public int AuthorID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int CategoryID { get; set; }
    }
}
