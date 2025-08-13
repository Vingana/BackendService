namespace WebApp.Services.Shared;

public interface IUserContextService
{
    int? GetUserId();
    int GetUserIdOrThrow();
}