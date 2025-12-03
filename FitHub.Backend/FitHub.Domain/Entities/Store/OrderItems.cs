using FitHub.Domain.Entities.Training;
using System.ComponentModel.DataAnnotations;

namespace FitHub.Domain.Entities.Store
{
    public class OrderItems
    {
        [Key]
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public Orders Order { get; set; }
        public int FitnessPlanID { get; set; }
        public FitnessPlans FitnessPlan { get; set; }
        public int Quantity { get; set; }
        public float? Discount { get; set; }
        public required bool IsDeleted { get; set; }
    }
}
