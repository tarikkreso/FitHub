using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Communication
{
    public class ChatsUsers
    {
        [Key]
        public required int ChatsUsersID { get; set; }
        public required int ChatID { get; set; }
        public required Chats Chat { get; set; }
        
        public required int UserID { get; set; }
        public required Users User { get; set; }
    }
}
