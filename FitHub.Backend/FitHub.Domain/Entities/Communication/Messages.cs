using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Communication
{
    public class Messages
    {
        [Key]
        public required int MessageID { get; set; }
        public required int ChatID { get; set; }
        public required Chats Chat { get; set; }
        public required int UserSenderID { get; set; }
        public required Users User { get; set; }
        public required string Content { get; set; }
        public required DateTime SentAt { get; set; }
        public required string Status { get; set; }
    }
}
