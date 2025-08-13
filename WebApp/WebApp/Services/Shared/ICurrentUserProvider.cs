namespace WebApp.Services.Shared;

public interface ICurrentUserProvider
{
    Task<User?> GetCurrentUserEntityAsync();
}