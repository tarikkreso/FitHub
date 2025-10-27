using backend.Data.Models.Training;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Core
{
    public class Users
    {
        [Key]
        public required int UserID { get; set; }
        public required string Name { get; set; }
        public required string Surname { get; set; }
        public required int CenterID { get; set; }
        public required FitnessCenters FitnessCenter { get; set; }
        public required bool Gender { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public required string Status { get; set; }
        public float? Weight { get; set; }
        public float? Height { get; set; }
        public string? Address { get; set; }
        public required string PhoneNumber { get; set; }
        public int FitnessPlanTypeID { get; set; }
        public FitnessPlanTypes FitnessPlanType { get; set; }
        public required int RoleID { get; set; }
        public required Roles Role { get; set; }
        public int? BadgeID { get; set; }
        public UserBadges? Badge { get; set; }
    }
}
