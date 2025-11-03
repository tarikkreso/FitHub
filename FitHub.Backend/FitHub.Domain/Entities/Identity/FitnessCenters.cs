using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Identity
{
    public class FitnessCenters
    {
        [Key]
        public required int CenterID { get; set; }
        public required string Name { get; set; }
        public required string? Location { get; set; }
        public required int? Capacity { get; set; }
    }
}
