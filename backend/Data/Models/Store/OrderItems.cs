namespace backend.Data.Models.Store
{
    public class OrderItems
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int FitnessPlanID { get; set; }
        public int Quantity { get; set; }
        public float? Discount { get; set; }
    }
}
