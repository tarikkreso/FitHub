using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Training
{
    public class FitnessPlanTypes
    {
        [Key]
        public int TypeID { get; set; }
        public string Title { get; set; }
    }
}
