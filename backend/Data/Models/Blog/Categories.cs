using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Blog
{
    public class Categories
    {
        [Key]
        public int CategoryID { get; set; } // PRIMARY KEY
        public string Title { get; set; }
        public string? Description { get; set; }
    }
}
