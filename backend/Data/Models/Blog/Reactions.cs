using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Blog
{
    public class Reactions
    {
        [Key]
        public int ReactionID { get; set; } // PRIMARY KEY
        public int UserID { get; set; }
        public Users User { get; set; }
        public int BlogPostID { get; set; }
        public BlogPosts BlogPost { get; set; }
        public string Type { get; set; }
        public DateTime DateTimeAdded { get; set; }
    }
}
