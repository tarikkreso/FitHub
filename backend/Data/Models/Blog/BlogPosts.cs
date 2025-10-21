using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Blog
{
    public class BlogPosts
    {
        [Key]
        public int BlogPostID { get; set; } // PRIMARY KEY
        public int UserID { get; set; }
        public Users User { get; set; }
        public string Title { get; set; }
        public string? Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int CategoryID { get; set; }
        public Categories Category { get; set; }
    }
}
