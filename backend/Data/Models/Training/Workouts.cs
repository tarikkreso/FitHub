namespace backend.Data.Models.Training
{
    public class Workouts
    {
        public int WorkoutID { get; set; }
        public string Name { get; set; }
        public int DurationinMinutes { get; set; }
        public string? Description { get; set; }
        public float Difficulty { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int CenterID { get; set; }
        public int UserID { get; set; }
        public int NumberOfRepetitions { get; set; }
        public int NumberOfSeries { get; set; }
    }
}
