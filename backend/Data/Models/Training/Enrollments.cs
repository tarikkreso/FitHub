namespace backend.Data.Models.Training
{
    public class Enrollments
    {
        public int EnrollmentID { get; set; }
        public int UserID { get; set; }
        public int FitnessPlanID { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public bool Status { get; set; }
        public int CenterID { get; set; }
    }
}
