namespace backend.Data.Models.Communication
{
    public class Notifications
    {
        public int NotificationID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool? IsRead { get; set; }
        public int CenterID { get; set; }
        public int UserSenderID { get; set; }
    }
}
