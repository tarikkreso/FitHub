using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Commands.Create
{
    public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {

        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ime je obavezno.")
                .MaximumLength(50).WithMessage("Ime ne može biti duže od 50 karaktera.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Prezime je obavezno.")
                .MaximumLength(50).WithMessage("Prezime ne može biti duže od 50 karaktera.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email je obavezan.")
                .EmailAddress().WithMessage("Unesite ispravan format email adrese.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Adresa je obavezna.")
                .MaximumLength(100).WithMessage("Adresa je preduga.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("Grad je obavezan.");

            RuleFor(x => x.ZipCode)
                .NotEmpty().WithMessage("Poštanski broj je obavezan.");

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Država je obavezna.");
        }

      
    }
}
