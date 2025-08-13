using FluentValidation;
using WebApp.DTO.Faction;
using WebApp.Constants.Validation;

namespace WebApp.Validators.Faction;

public class FactionCreateDtoValidator : AbstractValidator<FactionCreateDto>
{
    public FactionCreateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.Required("Faction name"))
            .Length(2, 50).WithMessage(ValidationMessages.LengthBetween("Faction name", 2, 50));

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage(ValidationMessages.MaxLength("Description", 1000));
    }
}

public class FactionUpdateDtoValidator : AbstractValidator<FactionUpdateDto>
{
    public FactionUpdateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.Required("Faction name"))
            .Length(2, 50).WithMessage(ValidationMessages.LengthBetween("Faction name", 2, 50));

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage(ValidationMessages.MaxLength("Description", 1000));
    }
}