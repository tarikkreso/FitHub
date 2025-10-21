using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Training
{
    public class Reviews
    {
        [Key]
        public int ReviewID { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public int FitnessPlanID { get; set; }
        public FitnessPlans FitnessPlan { get; set; }
        public int CenterID { get; set; }
        public FitnessCenters Center { get; set; }
        public int UserID { get; set; }
        public Users User { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
