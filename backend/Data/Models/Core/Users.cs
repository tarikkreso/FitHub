namespace backend.Data.Models.Core
{
    public class Users
    {
        public int UserID { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int CenterID { get; set; }
        public bool Gender { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool Status { get; set; }
        public float? Weight { get; set; }
        public float? Height { get; set; }
        public string? Address { get; set; }
        public string PhoneNumber { get; set; }
        public int FitnessPlanTypeID { get; set; }
    }
}
