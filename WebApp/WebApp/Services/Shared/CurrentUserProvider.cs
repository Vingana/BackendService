using Microsoft.AspNetCore.Identity;

namespace WebApp.Services.Shared;

public class CurrentUserProvider : ICurrentUserProvider
{
    private readonly IUserContextService _userContextService;
    private readonly UserManager<User> _userManager;

    public CurrentUserProvider(IUserContextService userContextService, UserManager<User> userManager)
    {
        _userContextService = userContextService;
        _userManager = userManager;
    }

    public async Task<User?> GetCurrentUserEntityAsync()
    {
        var userId = _userContextService.GetUserId();
        if (userId == null) return null;

        return await _userManager.FindByIdAsync(userId.ToString());
    }
}