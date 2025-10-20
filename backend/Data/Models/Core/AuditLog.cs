namespace backend.Data.Models.Core
{
    public class AuditLog
    {
        public int LogID { get; set; }
        public string Content { get; set; }
        public DateTime DatumVrijeme { get; set; }
        public int UserID { get; set; }
        public string Type { get; set; }
        public int CenterID { get; set; }
    }
}
