using FluentValidation;
using WebApp.DTO.Auth;
using WebApp.Constants.Validation;

namespace WebApp.Validators.Auth;

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage(ValidationMessages.Required("Username"));

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage(ValidationMessages.Required("Password"));
    }
}

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage(ValidationMessages.Required("Username"))
            .Length(3, 50).WithMessage(ValidationMessages.LengthBetween("Username", 3, 50));

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage(ValidationMessages.Required("Email"))
            .EmailAddress().WithMessage(ValidationMessages.Invalid("email"));

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage(ValidationMessages.Required("Password"))
            .MinimumLength(6).WithMessage(ValidationMessages.MinLength("Password", 6));
    }
}