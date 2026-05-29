using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Users.Commands.Update
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);

            RuleFor(x => x.Email)
                .EmailAddress()
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.CenterID)
                .GreaterThan(0)
                .When(x => x.CenterID.HasValue);

            RuleFor(x => x.RoleID)
                .InclusiveBetween(1, 3)
                .When(x => x.RoleID.HasValue);

            RuleFor(x => x.Status)
                .Must(x => x is "Active" or "Inactive" or "Suspended")
                .When(x => !string.IsNullOrWhiteSpace(x.Status))
                .WithMessage("Status is invalid.");

            RuleFor(x => x.BadgeID)
                .GreaterThan(0)
                .When(x => x.BadgeID.HasValue);

            RuleFor(x => x.Weight)
                .GreaterThan(0)
                .When(x => x.Weight.HasValue);

            RuleFor(x => x.Height)
                .GreaterThan(0)
                .When(x => x.Height.HasValue);

            RuleFor(x => x.FitnessPlanTypeID)
                .GreaterThan(0)
                .When(x => x.FitnessPlanTypeID.HasValue);
        }
    }
}
