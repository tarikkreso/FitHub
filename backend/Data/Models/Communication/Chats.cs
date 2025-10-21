using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Communication
{
    public class Chats
    {
        [Key]
        public int ChatID { get; set; }
        public DateTime StartedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
