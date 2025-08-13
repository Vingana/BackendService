using FluentValidation;
using WebApp.DTO.Character;
using WebApp.Constants.Validation;

namespace WebApp.Validators.Character;

public class CharacterCreateDtoValidator : AbstractValidator<CharacterCreateDto>
{
    public CharacterCreateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.Required("Character name"))
            .Length(2, 50).WithMessage(ValidationMessages.LengthBetween("Character name", 2, 50));

        RuleFor(x => x.CharacterClassId)
            .GreaterThan(0).WithMessage(ValidationMessages.SelectField("character class"));

        RuleFor(x => x.RaceId)
            .GreaterThan(0).WithMessage(ValidationMessages.SelectField("race"));

        RuleFor(x => x.FactionId)
            .GreaterThan(0).WithMessage(ValidationMessages.SelectField("faction"));

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage(ValidationMessages.MaxLength("Description", 1000));
    }
}

public class CharacterUpdateDtoValidator : AbstractValidator<CharacterUpdateDto>
{
    public CharacterUpdateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.Required("Character name"))
            .Length(2, 50).WithMessage(ValidationMessages.LengthBetween("Character name", 2, 50));

        RuleFor(x => x.CharacterClassId)
            .GreaterThan(0).WithMessage(ValidationMessages.SelectField("character class"));

        RuleFor(x => x.RaceId)
            .GreaterThan(0).WithMessage(ValidationMessages.SelectField("race"));

        RuleFor(x => x.FactionId)
            .GreaterThan(0).WithMessage(ValidationMessages.SelectField("faction"));

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage(ValidationMessages.MaxLength("Description", 1000));
    }
}