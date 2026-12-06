using FitHub.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Communication
{
    public class UserNotifications
    {
        [Key]
        public int UserNotificationID { get; set; }
        public required int NotificationID { get; set; }
        public Notifications? Notification { get; set; }
        public required int UserID { get; set; }
        public Users? User { get; set; }
        public required bool IsRead { get; set; }
        public DateTime? ReadAtUtc { get; set; }
        public required bool IsDeleted { get; set; }
    }
}
