using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Communication
{
    public class Messages
    {
        [Key]
        public int MessageID { get; set; }
        public int ChatID { get; set; }
        public Chats Chat { get; set; }
        public int UserSenderID { get; set; }
        public Users User { get; set; }
        public string Content { get; set; }
        public DateTime SentAt { get; set; }
        public string Status { get; set; }
    }
}
