namespace backend.Data.Models.Store
{
    public class WishLists
    {
        public int WishListID { get; set; }
        public int UserID { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Title { get; set; }
        public string? Status { get; set; }
        public int CenterID { get; set; }
    }
}
