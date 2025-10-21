using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Blog
{
    public class Comments
    {
        [Key]
        public int CommentID { get; set; }
        public int UserID { get; set; }
        public Users User { get; set; }
        public int BlogPostID { get; set; }
        public BlogPosts BlogPost { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
