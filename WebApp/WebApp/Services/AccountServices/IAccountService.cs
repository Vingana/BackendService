using Microsoft.AspNetCore.Identity;
using WebApp.DTO.User;

namespace WebApp.Services.AccountServices;

public interface IAccountService
{
    Task<UserDto?> GetCurrentUserAsync(CancellationToken cancellationToken);
    Task<IdentityResult> UpdateCurrentUsernameAsync(string newUsername, CancellationToken cancellationToken);
    Task<IdentityResult> DeleteCurrentUserAsync(CancellationToken cancellationToken);
    Task<IdentityResult> ChangeCurrentUserPasswordAsync(ChangePasswordDto dto, CancellationToken cancellationToken);
    Task<string?> RequestCurrentUserEmailChangeAsync(string newEmail, CancellationToken cancellationToken);
    Task<IdentityResult> ConfirmUserEmailChangeAsync(int userId, string newEmail, string token, CancellationToken cancellationToken);
    Task<string?> RequestUserPasswordResetAsync(ForgotPasswordDto dto, CancellationToken cancellationToken);
    Task<IdentityResult> ResetUserPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken);
    Task<IdentityResult> UpdateCurrentUserProfilePictureAsync(IFormFile file, CancellationToken cancellationToken);
}