using FitHub.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Training
{
    public class ProgressPhotos
    {
        [Key]
        public int ProgressPhotoID { get; set; }
        public required int UserID { get; set; }
        public Users? User { get; set; }
        public required string StorageKey { get; set; }
        public required DateTime TakenAt { get; set; }
        public required string Pose { get; set; }
        public decimal? WeightKg { get; set; }
        public string? Note { get; set; }
        public required DateTime UploadedAtUtc { get; set; }
        public required bool IsDeleted { get; set; }
    }
}
