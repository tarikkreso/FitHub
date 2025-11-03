using FitHub.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.Security.Principal;

namespace FitHub.Domain.Entities.Training
{
    public class FitnessPlans
    {
        [Key]
        public required int PlanID { get; set; }
        public required string Title { get; set; }
        public required string? Description { get; set; }
        public required string? Difficulty { get; set; }
        public required float Price { get; set; }
        public required int? DailyDurationInMinutes { get; set; }
        public required int? DurationInWeeks { get; set; }
        public required int? ReviewsNumber { get; set; }
        public required float? AverageRating { get; set; }
        public required int CenterID { get; set; }
        public required FitnessCenters Center { get; set; }
        public required int FitnessPlanTypeID { get; set; }
        public required FitnessPlanTypes FitnessPlanType { get; set; }
        public required int UserID { get; set; }
        public required Users User { get; set; }
    }
}
