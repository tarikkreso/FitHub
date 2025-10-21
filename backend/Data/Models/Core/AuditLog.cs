using System.ComponentModel.DataAnnotations;

namespace backend.Data.Models.Core
{
    public class AuditLog
    {
        [Key]
        public int LogID { get; set; }
        public string Content { get; set; }
        public DateTime DatumVrijeme { get; set; }
        public int UserID { get; set; }
        public Users User { get; set; }
        public string Type { get; set; }
        public int CenterID { get; set; }
        public FitnessCenters FitnessCenter { get; set; }
    }
}
