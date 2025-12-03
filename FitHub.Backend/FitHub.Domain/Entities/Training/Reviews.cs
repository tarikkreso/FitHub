using FitHub.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Training
{
    public class Reviews
    {
        [Key]
        public required int ReviewID { get; set; }
        public required int Rating { get; set; }
        public required string? Comment { get; set; }
        public required int FitnessPlanID { get; set; }
        public required FitnessPlans FitnessPlan { get; set; }
        public required int CenterID { get; set; }
        public required FitnessCenters Center { get; set; }
        public required int UserID { get; set; }
        public required Users User { get; set; }
        public required DateTime CreatedAtUTC { get; set; }
        public DateTime? UpdatedAtUTC { get; set; }
        public required bool IsDeleted { get; set; }
    }
}
