using backend.Data.Models.Training;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Core
{
    public class Users
    {
        [Key]
        public int UserID { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int CenterID { get; set; }
        public FitnessCenters FitnessCenter { get; set; }
        public bool Gender { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Status { get; set; }
        public float? Weight { get; set; }
        public float? Height { get; set; }
        public string? Address { get; set; }
        public string PhoneNumber { get; set; }
        public int FitnessPlanTypeID { get; set; }
        public FitnessPlanTypes FitnessPlanType { get; set; }
        public int RoleID { get; set; }
        public Roles Role { get; set; }
        public int? BadgeID { get; set; }
        public UserBadges? Badge { get; set; }
    }
}
