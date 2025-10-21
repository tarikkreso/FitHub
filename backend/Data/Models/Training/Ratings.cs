using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Training
{
    public class Ratings
    {
        [Key]
        public int RatingID { get; set; }
        public int Rating { get; set; }
        public int WorkoutID { get; set; }
        public Workouts Workout { get; set; }
        public int CenterID { get; set; }
        public FitnessCenters Center { get; set; }
        public string? Comment { get; set; }
    }
}
