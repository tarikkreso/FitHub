namespace backend.Data.Models.Blog
{
    public class Comments
    {
        public int CommentID { get; set; }
        public int AuthorID { get; set; }
        public int BlogPostID { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
