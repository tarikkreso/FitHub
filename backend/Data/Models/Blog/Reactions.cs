namespace backend.Data.Models.Blog
{
    public class Reactions
    {
        public int ReactionID { get; set; }
        public int UserID { get; set; }
        public int BlogPostID { get; set; }
        public string Type { get; set; }
        public DateTime DateTimeAdded { get; set; }
    }
}
