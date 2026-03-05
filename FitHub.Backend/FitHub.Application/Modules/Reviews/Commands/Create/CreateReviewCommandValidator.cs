using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Reviews.Commands.Create
{
    public sealed class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
    {
        public CreateReviewCommandValidator()
        {
            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5).WithMessage("Ocjena mora biti između 1 i 5.");

            RuleFor(x => x.Comment)
                .MaximumLength(500).WithMessage("Komentar ne može biti duži od 500 karaktera.");

            RuleFor(x => x.FitnessPlanID)
                .GreaterThan(0).WithMessage("FitnessPlanID je obavezan.");

        }
    }
}
