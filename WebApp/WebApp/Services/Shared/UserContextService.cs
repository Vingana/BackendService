using System.Security.Claims;

namespace WebApp.Services.Shared;

public class UserContextService : IUserContextService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContextService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? GetUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        var userIdStr = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userIdStr, out var id) ? id : null;
    }

    public int GetUserIdOrThrow()
    {
        var userId = GetUserId();
        if (userId == null)
            throw new UnauthorizedAccessException();

        return userId.Value;
    }
}