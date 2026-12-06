using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Training
{
    public class FitnessPlanSessions
    {
        [Key]
        public int SessionID { get; set; }
        public required int PlanID { get; set; }
        public FitnessPlans? FitnessPlan { get; set; }
        public required int WeekNumber { get; set; }
        public required string Title { get; set; }
        public required string Content { get; set; }
        public required bool IsPreview { get; set; }
        public required bool IsDeleted { get; set; }
    }
}
