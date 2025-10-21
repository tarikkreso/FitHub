using backend.Data.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Store
{
    public class Carts
    {
        [Key]
        public int CartID { get; set; }
        public int UserID { get; set; }
        public Users User { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CenterID { get; set; }
        public FitnessCenters Center { get; set; }
    }
}
