namespace backend.Data.Models.Store
{
    public class Carts
    {
        public int CartID { get; set; }
        public int UserID { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CenterID { get; set; }
    }
}
