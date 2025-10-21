using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Core
{
    public class Roles
    {
        [Key]
        public int RoleID { get; set; }
        public string Name { get; set; }
    }
}
