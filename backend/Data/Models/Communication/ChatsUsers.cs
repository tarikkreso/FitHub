using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Communication
{
    public class ChatsUsers
    {
        [Key]
        public int ChatsUsersID { get; set; }
        public int ChatID { get; set; }
        public Chats Chat { get; set; }
        
        public int UserID { get; set; }
        public Users User { get; set; }
    }
}
