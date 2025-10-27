using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Training
{
    public class FitnessPlanTypes
    {
        [Key]
        public required int TypeID { get; set; }
        public required string Title { get; set; }
    }
}
