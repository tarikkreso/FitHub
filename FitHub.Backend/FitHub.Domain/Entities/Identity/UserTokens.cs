using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Identity
{
    public class UserTokens
    {
        [Key]
        public int UserTokenID { get; set; }
        public int? UserID { get; set; }
        public Users? User { get; set; }
        public required string Email { get; set; }
        public required string Purpose { get; set; }
        public required string TokenHash { get; set; }
        public required DateTime CreatedAtUtc { get; set; }
        public required DateTime ExpiresAtUtc { get; set; }
        public DateTime? UsedAtUtc { get; set; }
        public int? InvitedByUserID { get; set; }
    }
}
