namespace backend.Data.Models.Store
{
    public class CartItems
    {
        public int CartItemID { get; set; }
        public int CartID { get; set; }
        public int FitnessPlanID { get; set; }
        public int Quantity { get; set; }
    }
}
