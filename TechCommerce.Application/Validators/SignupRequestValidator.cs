using FluentValidation;
using TechCommerce.Application.Dtos;

namespace TechCommerce.Application.Validators;

public class SignupRequestValidator
    : AbstractValidator<SignupRequest>
{
    public SignupRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First Name is required.")
            .MaximumLength(50)
            .WithMessage("First Name field cannot exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Last Name is required.")
            .MaximumLength(50)
            .WithMessage("Last Name field cannot exceed 50 characters.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(8)
            .WithMessage("Password length must be equal or greater than 8.");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .WithMessage("Date Of Birth is required.")
            .Must(BeAValidAge)
            .WithMessage("Age must be 18 or greater.");
    }

    private bool BeAValidAge(DateTime date)
    {
        int currentYear = DateTime.Now.Year;
        int dobYear = date.Year;

        if (dobYear <= (currentYear - 18))
        {
            return true;
        }
        return false;
    }
}
