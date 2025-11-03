using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Training
{
    public class FitnessPlanTypes
    {
        [Key]
        public required int TypeID { get; set; }
        public required string Title { get; set; }
    }
}
