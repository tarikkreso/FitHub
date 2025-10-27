using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Core
{
    public class Roles
    {
        [Key]
        public required int RoleID { get; set; }
        public required string Name { get; set; }
    }
}
