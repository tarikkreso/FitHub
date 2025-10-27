using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Blog
{
    public class Comments
    {
        [Key]
        public required int CommentID { get; set; }
        public required int UserID { get; set; }
        public required Users User { get; set; }
        public required int BlogPostID { get; set; }
        public required BlogPosts BlogPost { get; set; }
        public required string Content { get; set; }
        public required DateTime CreatedAtUTC { get; set; }
    }
}
