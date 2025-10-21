using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Communication
{
    public class Notifications
    {
        [Key]
        public int NotificationID { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool? IsRead { get; set; }
        public int CenterID { get; set; }
        public FitnessCenters FitnessCenter { get; set; }
        public int UserSenderID { get; set; }
        public Users UserSender { get; set; }
    }
}
