using backend.Data.Models.Training;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Store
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
    }
}
