namespace backend.Data.Models.Store
{
    public class WishListItems
    {
        public int WishListItemID { get; set; }
        public int WishListID { get; set; }
        public int FitnessPlanID { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
