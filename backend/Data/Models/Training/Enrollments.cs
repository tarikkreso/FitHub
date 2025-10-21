using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Training
{
    public class Enrollments
    {
        [Key]
        public int EnrollmentID { get; set; }
        public int UserID { get; set; }
        public Users User { get; set; }
        public int FitnessPlanID { get; set; }
        public FitnessPlans FitnessPlan { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public string Status { get; set; }
        public int CenterID { get; set; }
        public FitnessCenters Center { get; set; }
    }
}
