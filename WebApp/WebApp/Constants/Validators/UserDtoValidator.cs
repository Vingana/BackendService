using FluentValidation;
using WebApp.DTO.User;
using WebApp.Constants.Validation;

namespace WebApp.Validators;

public class ChangeEmailDtoValidator : AbstractValidator<ChangeEmailDto>
{
    public ChangeEmailDtoValidator()
    {
        RuleFor(x => x.NewEmail)
            .NotEmpty().WithMessage(ValidationMessages.Required("New email"))
            .EmailAddress().WithMessage(ValidationMessages.Invalid("email"));
    }
}

public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordDtoValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage(ValidationMessages.Required("Current password"));

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage(ValidationMessages.Required("New password"))
            .MinimumLength(6).WithMessage(ValidationMessages.MinLength("New password", 6));
    }
}

public class ForgotPasswordDtoValidator : AbstractValidator<ForgotPasswordDto>
{
    public ForgotPasswordDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage(ValidationMessages.Required("Email"))
            .EmailAddress().WithMessage(ValidationMessages.Invalid("email"));
    }
}

public class ProfilePicUploadDtoValidator : AbstractValidator<ProfilePicUploadDto>
{
    public ProfilePicUploadDtoValidator()
    {
        RuleFor(x => x.File)
            .NotNull().WithMessage(ValidationMessages.Required("Profile picture"));
    }
}

public class ResetPasswordDtoValidator : AbstractValidator<ResetPasswordDto>
{
    public ResetPasswordDtoValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(ValidationMessages.Required("User ID"));

        RuleFor(x => x.Token)
            .NotEmpty().WithMessage(ValidationMessages.Required("Token"));

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage(ValidationMessages.Required("Password"))
            .MinimumLength(6).WithMessage(ValidationMessages.MinLength("Password", 6));
    }
}

public class UserUpdateDtoValidator : AbstractValidator<UserUpdateDto>
{
    public UserUpdateDtoValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage(ValidationMessages.Required("Username"))
            .Length(2, 50).WithMessage(ValidationMessages.LengthBetween("Username", 2, 50));
    }
}