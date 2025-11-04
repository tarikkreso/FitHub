using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Auth.Commands.Registration
{
    public class RegistrationCommandValidator : AbstractValidator<RegistrationCommandDto>
    {
        public RegistrationCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ime je obavezno.")
                .MaximumLength(100).WithMessage("Ime ne smije biti duže od 100 karaktera.");

            RuleFor(x => x.Surname)
                .NotEmpty().WithMessage("Prezime je obavezno.")
                .MaximumLength(100).WithMessage("Prezime ne smije biti duže od 100 karaktera.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email je obavezan.")
                .EmailAddress().WithMessage("Email nije validan.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Lozinka je obavezna.")
                .MinimumLength(8).WithMessage("Lozinka mora imati najmanje 8 karaktera.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Broj telefona je obavezan.")
                .Matches(@"^\+?\d{9,15}$").WithMessage("Broj telefona nije validan.");

            RuleFor(x => x.CenterID)
                .GreaterThan(0).WithMessage("Fitness centar mora biti odabran.");
        }
    }
}
