using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Training
{
    public class FitnessPlanVariants
    {
        [Key]
        public int VariantID { get; set; }
        public required int PlanID { get; set; }
        public FitnessPlans? FitnessPlan { get; set; }
        public required string Name { get; set; }
        public required int DurationInWeeks { get; set; }
        public required decimal Price { get; set; }
        public required bool IsDeleted { get; set; }
    }
}
