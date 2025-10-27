using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Training
{
    public class UsersFitnessPlanTypes
    {
        [Key]
        public required int UsersFitnessPlanTypesID { get; set; }
        public required int UserID { get; set; }
        public required Users User { get; set; }
        
        public required int FitnessPlanTypeID { get; set; }
        public required FitnessPlanTypes FitnessPlanType { get; set; }
    }
}
