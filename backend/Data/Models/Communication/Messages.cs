namespace backend.Data.Models.Communication
{
    public class Messages
    {
        public int MessageID { get; set; }
        public int ChatID { get; set; }
        public int UserSenderID { get; set; }
        public string Content { get; set; }
        public DateTime SentAt { get; set; }
        public string Status { get; set; }
    }
}
