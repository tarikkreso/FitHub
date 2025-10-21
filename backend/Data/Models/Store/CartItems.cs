using backend.Data.Models.Training;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Store
{
    public class CartItems
    {
        [Key]
        public int CartItemID { get; set; }
        public int CartID { get; set; }
        public Carts Cart { get; set; }
        public int FitnessPlanID { get; set; }
        public FitnessPlans FitnessPlan { get; set; }
        public int Quantity { get; set; }
    }
}
