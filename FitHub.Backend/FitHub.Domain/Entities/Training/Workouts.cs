using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Training
{
    public class Workouts
    {
        [Key]
        public required int WorkoutID { get; set; }
        public required string Name { get; set; }
        public required int DurationinMinutes { get; set; }
        public required string? Description { get; set; }
        public required float? Difficulty { get; set; }
        public required DateTime CreatedAtUTC { get; set; }
        public DateTime? UpdatedAtUTC { get; set; }
        public required int CenterID { get; set; }
        public required FitnessCenters Center { get; set; }
        public required int UserID { get; set; }
        public required Users User { get; set; }
        public required int? NumberOfRepetitions { get; set; }
        public required int? NumberOfSeries { get; set; }
    }
}
