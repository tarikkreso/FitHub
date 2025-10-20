namespace backend.Data.Models.Training
{
    public class Ratings
    {
        public int RatingID { get; set; }
        public int Rating { get; set; }
        public int WorkoutID { get; set; }
        public int CenterID { get; set; }
        public string? Comment { get; set; }
    }
}
