using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Auth.Commands.Registration
{
    public sealed class RegistrationCommandDto
    {
        public string Name { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public int CenterID { get; set; }              
        public bool Gender { get; set; }              
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!; 
        public string PhoneNumber { get; set; } = null!;
        public string? Address { get; set; }
        public int RoleID { get; set; }

        public string CaptchaToken { get; set; } 
    }
}
