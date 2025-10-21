using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Training
{
    public class UsersFitnessPlanTypes
    {
        [Key]
        public int UsersFitnessPlanTypesID { get; set; }
        public int UserID { get; set; }
        public Users User { get; set; }
        
        public int FitnessPlanTypeID { get; set; }
        public FitnessPlanTypes FitnessPlanType { get; set; }
    }
}
