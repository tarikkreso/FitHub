using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Core
{
    public class UserBadges
    {
        [Key]
        public int BadgeID { get; set; }
        public string Name { get; set; }
    }
}
