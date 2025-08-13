using Microsoft.AspNetCore.Identity;
using WebApp.DTO.User;
using WebApp.Services.FileServices;
using WebApp.Constants;
using WebApp.Services.Shared;

namespace WebApp.Services.AccountServices;

public class AccountService : IAccountService
{
    private readonly UserManager<User> _userManager;
    private readonly ILogger<AccountService> _logger;
    private readonly IFileHandler _fileHandler;
    private readonly ICurrentUserProvider _currentUserProvider;

    public AccountService(
        UserManager<User> userManager,
        ILogger<AccountService> logger,
        IFileHandler fileHandler,
        ICurrentUserProvider currentUserProvider)
    {
        _userManager = userManager;
        _logger = logger;
        _fileHandler = fileHandler;
        _currentUserProvider = currentUserProvider;
    }

    public async Task<UserDto?> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        var user = await _currentUserProvider.GetCurrentUserEntityAsync();
        if (user == null) return null;

        return new UserDto
        {
            Id = user.Id,
            Username = user.UserName!,
            Email = user.Email!,
            CreatedAt = user.CreatedAt,
            ProfilePictureUrl = user.ProfilePictureUrl
        };
    }

    public async Task<IdentityResult> UpdateCurrentUsernameAsync(string newUsername, CancellationToken cancellationToken)
    {
        var user = await _currentUserProvider.GetCurrentUserEntityAsync();
        if (user == null)
            return IdentityResult.Failed(new IdentityError { Code = ErrorCodeConstants.UserNotFound });

        user.UserName = newUsername.Trim();

        return await _userManager.UpdateAsync(user);
    }

    public async Task<IdentityResult> DeleteCurrentUserAsync(CancellationToken cancellationToken)
    {
        var user = await _currentUserProvider.GetCurrentUserEntityAsync();
        if (user == null)
            return IdentityResult.Failed(new IdentityError { Code = ErrorCodeConstants.UserNotFound });

        if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
        {
            try
            {
                await _fileHandler.DeleteProfilePicAsync(user.ProfilePictureUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting profile picture at URL {FileUrl}", user.ProfilePictureUrl);
            }
        }

        return await _userManager.DeleteAsync(user);
    }

    public async Task<IdentityResult> ChangeCurrentUserPasswordAsync(ChangePasswordDto dto, CancellationToken cancellationToken)
    {
        var user = await _currentUserProvider.GetCurrentUserEntityAsync();
        if (user == null)
            return IdentityResult.Failed(new IdentityError { Code = ErrorCodeConstants.UserNotFound });

        return await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
    }

    public async Task<string?> RequestCurrentUserEmailChangeAsync(string newEmail, CancellationToken cancellationToken)
    {
        var user = await _currentUserProvider.GetCurrentUserEntityAsync();
        if (user == null) return null;

        var token = await _userManager.GenerateChangeEmailTokenAsync(user, newEmail);
        return token;
    }

    public async Task<IdentityResult> ConfirmUserEmailChangeAsync(int userId, string newEmail, string token, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return IdentityResult.Failed(new IdentityError { Code = ErrorCodeConstants.UserNotFound });

        return await _userManager.ChangeEmailAsync(user, newEmail, token);
    }

    public async Task<string?> RequestUserPasswordResetAsync(ForgotPasswordDto dto, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null) return null;

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        return token;
    }

    public async Task<IdentityResult> ResetUserPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(dto.UserId.ToString());
        if (user == null)
            return IdentityResult.Failed(new IdentityError { Code = ErrorCodeConstants.UserNotFound });

        return await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
    }

    public async Task<IdentityResult> UpdateCurrentUserProfilePictureAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return IdentityResult.Failed(new IdentityError { Code = ErrorCodeConstants.EmptyFile });

        var user = await _currentUserProvider.GetCurrentUserEntityAsync();
        if (user == null)
            return IdentityResult.Failed(new IdentityError { Code = ErrorCodeConstants.UserNotFound });

        if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
        {
            try
            {
                await _fileHandler.DeleteProfilePicAsync(user.ProfilePictureUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting previous profile picture at URL {FileUrl}", user.ProfilePictureUrl);
            }
        }

        var url = await _fileHandler.SaveProfilePicAsync(file);
        user.ProfilePictureUrl = url;

        return await _userManager.UpdateAsync(user);
    }
}