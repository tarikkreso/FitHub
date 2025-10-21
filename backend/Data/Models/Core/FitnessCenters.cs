using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Core
{
    public class FitnessCenters
    {
        [Key]
        public int CenterID { get; set; }
        public string Name { get; set; }
        public string? Location { get; set; }
        public int? Capacity { get; set; }
    }
}
