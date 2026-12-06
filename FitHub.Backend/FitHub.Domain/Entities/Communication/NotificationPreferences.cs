using FitHub.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Communication
{
    public class NotificationPreferences
    {
        [Key]
        public int NotificationPreferenceID { get; set; }
        public required int UserID { get; set; }
        public Users? User { get; set; }
        public string MutedCategories { get; set; } = string.Empty;
        public string MinPriority { get; set; } = "Low";
        public bool HighlightHighPriority { get; set; } = true;
    }
}
