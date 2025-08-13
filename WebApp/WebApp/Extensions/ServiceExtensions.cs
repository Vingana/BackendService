using WebApp.Services.CharacterServices;
using WebApp.Services.CharacterClassServices;
using WebApp.Services.RaceServices;
using WebApp.Services.FactionServices;
using WebApp.Services.AccountServices;
using WebApp.Services.FileServices;
using WebApp.Services.Shared;
using WebApp.Filters;

namespace WebApp.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddCustomFluentValidation();
        services.AddControllers(options =>
        {
            options.Filters.Add<WrapResponseAttribute>();
        });

        services.AddScoped<ICharacterService, CharacterService>();
        services.AddScoped<ICharacterClassService, CharacterClassService>();
        services.AddScoped<IRaceService, RaceService>();
        services.AddScoped<IFactionService, FactionService>();
        services.AddScoped<IAccountService, AccountService>();
        //services.AddScoped<IFileHandler, FileHandler>();
        services.AddScoped<IFileHandler, BlobFileHandler>();
        services.AddScoped<IUserContextService, UserContextService>();
        services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();
        services.AddScoped<WrapResponseAttribute>();

        return services;
    }
}