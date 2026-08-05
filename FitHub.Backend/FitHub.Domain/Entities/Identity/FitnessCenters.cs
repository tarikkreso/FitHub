using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitHub.Domain.Entities.Identity
{
    public class FitnessCenters
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CenterID { get; set; }
        public required string Name { get; set; }
        public required string? Location { get; set; }
        public required int? Capacity { get; set; }

        /// <summary>
        /// Whether the center is currently operating. Inactive centers stay in the
        /// catalog (unlike soft-deleted ones) but are marked as not taking members.
        /// </summary>
        public bool IsActive { get; set; } = true;

        public required bool IsDeleted { get; set; }
    }
}
