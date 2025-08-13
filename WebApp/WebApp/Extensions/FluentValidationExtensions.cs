using FluentValidation;
using FluentValidation.AspNetCore;
using WebApp.Constants.Validators;

namespace WebApp.Extensions;

public static class FluentValidationExtensions
{
    public static IServiceCollection AddCustomFluentValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CharacterClassCreateDtoValidator>();
        services.AddFluentValidationAutoValidation();
        return services;
    }
}