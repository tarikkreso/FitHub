namespace FitHub.Application.Modules.Users.Commands.Create
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.");

            RuleFor(x => x.Surname)
                    .NotEmpty().WithMessage("Surname is required.");

            RuleFor(x => x.Email)
                    .NotEmpty().WithMessage("Email is required.")
                    .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is requires")
                .MinimumLength(8).WithMessage("The password must be at least 8 characters long.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^\+?\d{9,15}$").WithMessage("Invalid phone number.");

            RuleFor(x => x.CenterID)
                .GreaterThan(0);

            RuleFor(x => x.RoleID)
                .InclusiveBetween(1, 3);

            RuleFor(x => x.Status)
                .NotEmpty()
                .Must(x => x is "Active" or "Inactive" or "Suspended")
                .WithMessage("Status is invalid.");
        }
    }
}
