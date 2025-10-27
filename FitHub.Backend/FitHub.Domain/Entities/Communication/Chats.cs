using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Communication
{
    public class Chats
    {
        [Key]
        public required int ChatID { get; set; }
        public required DateTime StartedAt { get; set; }
        public required bool IsActive { get; set; }
    }
}
