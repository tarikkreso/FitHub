namespace backend.Data.Models.Training
{
    public class FitnessPlans
    {
        public int PlanID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Difficulty { get; set; }
        public float Price { get; set; }
        public int DailyDurationInMinutes { get; set; }
        public int DurationInWeeks { get; set; }
        public float Rating { get; set; }
        public int ReviewsNumber { get; set; }
        public float AverageRating { get; set; }
        public int CenterID { get; set; }
        public int FitnessPlanTypeID { get; set; }
        public int UserID { get; set; }
    }
}
