using FitHub.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Blog
{
    public class BlogPosts
    {
        [Key]
        public int BlogPostID { get; set; } // PRIMARY KEY (auto-generated)
        public required int UserID { get; set; }
        public required Users User { get; set; }
        public required string Title { get; set; }
        public string? Content { get; set; }
        public required DateTime CreatedAtUTC { get; set; }
        public DateTime? UpdatedAtUTC { get; set; }
        public required int CategoryID { get; set; }
        public required Categories Category { get; set; }
        public ICollection<Comments>? Comments { get; set; }
    }
}
