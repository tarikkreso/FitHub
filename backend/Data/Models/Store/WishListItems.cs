using backend.Data.Models.Training;
using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Store
{
    public class WishListItems
    {
        [Key]
        public int WishListItemID { get; set; }
        public int WishListID { get; set; }
        public WishLists WishList { get; set; }
        public int FitnessPlanID { get; set; }
        public FitnessPlans FitnessPlan { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
