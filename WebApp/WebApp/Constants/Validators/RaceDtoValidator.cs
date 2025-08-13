using FluentValidation;
using WebApp.DTO.Race;
using WebApp.Constants.Validation;

namespace WebApp.Validators.Race;

public class RaceCreateDtoValidator : AbstractValidator<RaceCreateDto>
{
    public RaceCreateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.Required("Race name"))
            .Length(2, 50).WithMessage(ValidationMessages.LengthBetween("Race name", 2, 50));

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage(ValidationMessages.MaxLength("Description", 1000));
    }
}

public class RaceUpdateDtoValidator : AbstractValidator<RaceUpdateDto>
{
    public RaceUpdateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.Required("Race name"))
            .Length(2, 50).WithMessage(ValidationMessages.LengthBetween("Race name", 2, 50));

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage(ValidationMessages.MaxLength("Description", 1000));
    }
}