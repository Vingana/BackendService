using FluentValidation;
using WebApp.Constants.Validation;
using WebApp.DTO.CharacterClass;

namespace WebApp.Constants.Validators;

public class CharacterClassCreateDtoValidator : AbstractValidator<CharacterClassCreateDto>
{
    public CharacterClassCreateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.Required("Class name"))
            .Length(2, 50).WithMessage(ValidationMessages.LengthBetween("Class name", 2, 50));

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage(ValidationMessages.MaxLength("Description", 1000));
    }
}

public class CharacterClassUpdateDtoValidator : AbstractValidator<CharacterClassUpdateDto>
{
    public CharacterClassUpdateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.Required("Class name"))
            .Length(2, 50).WithMessage(ValidationMessages.LengthBetween("Class name", 2, 50));

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage(ValidationMessages.MaxLength("Description", 1000));
    }
}