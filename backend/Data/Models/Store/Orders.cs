namespace backend.Data.Models.Store
{
    public class Orders
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CenterID { get; set; }
        public float Total { get; set; }
        public string Status { get; set; }
    }
}
