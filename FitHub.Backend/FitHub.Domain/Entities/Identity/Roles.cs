using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Identity
{
    public class Roles
    {
        [Key]
        public required int RoleID { get; set; }
        public required string Name { get; set; }
    }
}
