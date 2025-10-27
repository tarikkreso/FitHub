using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Core
{
    public class UserBadges
    {
        [Key]
        public required int BadgeID { get; set; }
        public required string Name { get; set; }
    }
}
