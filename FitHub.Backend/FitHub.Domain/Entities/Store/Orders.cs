using FitHub.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Store
{
    public class Orders
    {
        [Key]
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public Users User { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PaidAtUtc { get; set; }
        public int CenterID { get; set; }
        public FitnessCenters Center { get; set; }
        public float Total { get; set; }
        public string Status { get; set; }
        public required bool IsDeleted { get; set; }
        public ICollection<OrderItems> Items { get; set; } = new List<OrderItems>();
    }
}
