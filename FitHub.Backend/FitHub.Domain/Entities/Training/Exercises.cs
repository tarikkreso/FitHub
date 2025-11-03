using FitHub.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Training
{
    public class Exercises
    {
        [Key]
        public required int ExerciseID { get; set; }
        public required string Title { get; set; }
        public required string? Description { get; set; }
        public required string? ImageURL { get; set; }
        public required string? VideoURL { get; set; }
        public required int CenterID { get; set; }
        public required FitnessCenters Center { get; set; }
        public required int UserID { get; set; } //trener
        public required Users User { get; set; }
    }
}
