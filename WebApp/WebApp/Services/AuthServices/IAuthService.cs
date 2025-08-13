using WebApp.DTO.Auth;

namespace WebApp.Services.AuthServices;

public interface IAuthService
{
    Task<RegisterDtoResult> RegisterUserAsync(RegisterDto dto, CancellationToken cancellationToken);
    Task<LoginDtoResult?> LoginUserAsync(LoginDto dto, CancellationToken cancellationToken);
}