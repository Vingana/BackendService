using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using NSubstitute;
using WebApp.Constants;
using WebApp.DTO.User;
using WebApp.Services.AccountServices;
using WebApp.Services.FileServices;
using WebApp.Services.Shared;
using WebApp.Tests.TestBases;

namespace WebApp.Tests.ServiceTests;

public class AccountServiceTests : UserManagerTestBase
{
    private readonly UserManager<User> _userManager;
    private readonly ILogger<AccountService> _logger;
    private readonly IFileHandler _fileHandler;
    private readonly ICurrentUserProvider _currentUserProvider;
    private readonly AccountService _service;

    private const string newName = "newName";
    private const string newEmail = "new@mail.com";
    private const string expectedToken = "token123";

    private User CreateUser() => new()
    {
        Id = 1,
        UserName = "user1",
        Email = "user1@mail.com",
        CreatedAt = System.DateTime.UtcNow,
        ProfilePictureUrl = "pic-url"
    };

    public AccountServiceTests()
    {
        _userManager = GetUserManager<User>();
        _logger = Substitute.For<ILogger<AccountService>>();
        _fileHandler = Substitute.For<IFileHandler>();
        _currentUserProvider = Substitute.For<ICurrentUserProvider>();

        _service = new AccountService(_userManager, _logger, _fileHandler, _currentUserProvider);
    }
    private ChangePasswordDto CreateChangePasswordDto() => new() { CurrentPassword = "oldPass", NewPassword = "newPass123" };

    private ForgotPasswordDto CreateForgotPasswordDto() => new() { Email = "user@mail.com" };

    private ResetPasswordDto CreateResetPasswordDto(int userId) => new() { UserId = userId, Token = "token", NewPassword = "newPass" };

    [Fact]
    public async Task GetCurrentUserAsync_ShouldReturnUserDto_WhenUserExists()
    {
        // Arrange
        var user = CreateUser();
        _currentUserProvider.GetCurrentUserEntityAsync().Returns(user);

        // Act
        var result = await _service.GetCurrentUserAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
        Assert.Equal(user.UserName, result.Username);
        Assert.Equal(user.Email, result.Email);
        Assert.Equal(user.CreatedAt, result.CreatedAt);
        Assert.Equal(user.ProfilePictureUrl, result.ProfilePictureUrl);
    }

    [Fact]
    public async Task GetCurrentUserAsync_ShouldReturnNull_WhenUserNotFound()
    {
        // Arrange
        _currentUserProvider.GetCurrentUserEntityAsync().Returns(Task.FromResult<User?>(null));

        // Act
        var result = await _service.GetCurrentUserAsync(CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateCurrentUsernameAsync_ShouldReturnFailed_WhenUserNotFound()
    {
        // Arrange
        _currentUserProvider.GetCurrentUserEntityAsync().Returns(Task.FromResult<User?>(null));

        // Act
        var result = await _service.UpdateCurrentUsernameAsync(newName, CancellationToken.None);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Code == ErrorCodeConstants.UserNotFound);
    }

    [Fact]
    public async Task UpdateCurrentUsernameAsync_ShouldUpdateUsername_WhenUserExists()
    {
        // Arrange
        var user = CreateUser();
        _currentUserProvider.GetCurrentUserEntityAsync().Returns(user);
        _userManager.UpdateAsync(user).Returns(Task.FromResult(IdentityResult.Success));

        // Act
        var result = await _service.UpdateCurrentUsernameAsync(newName, CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);
        Assert.Equal("newName", user.UserName);
        await _userManager.Received(1).UpdateAsync(user);
    }

    [Fact]
    public async Task DeleteCurrentUserAsync_ShouldDeleteProfilePicAndUser_WhenUserExists()
    {
        // Arrange
        var user = CreateUser();
        _currentUserProvider.GetCurrentUserEntityAsync().Returns(user);
        _userManager.DeleteAsync(user).Returns(Task.FromResult(IdentityResult.Success));

        // Act
        var result = await _service.DeleteCurrentUserAsync(CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);
        await _fileHandler.Received(1).DeleteProfilePicAsync(user.ProfilePictureUrl);
        await _userManager.Received(1).DeleteAsync(user);
    }

    [Fact]
    public async Task DeleteCurrentUserAsync_ShouldLogError_WhenDeleteProfilePicThrows()
    {
        // Arrange
        var user = CreateUser();
        _currentUserProvider.GetCurrentUserEntityAsync().Returns(user);
        _fileHandler.DeleteProfilePicAsync(user.ProfilePictureUrl).Returns<Task>(x => throw new System.Exception("fail"));
        _userManager.DeleteAsync(user).Returns(Task.FromResult(IdentityResult.Success));

        // Act
        var result = await _service.DeleteCurrentUserAsync(CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);
        await _userManager.Received(1).DeleteAsync(user);

        _logger.Received().Log(
            LogLevel.Error,
            Arg.Any<EventId>(),
            Arg.Is<object>(state => state.ToString().Contains("Error deleting profile picture")),
            Arg.Any<Exception>(),
            Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task UpdateCurrentUserProfilePictureAsync_ShouldReturnFailed_WhenFileIsNullOrEmpty()
    {
        // Arrange
        IFormFile? file = null;

        // Act
        var result = await _service.UpdateCurrentUserProfilePictureAsync(file!, CancellationToken.None);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Code == ErrorCodeConstants.EmptyFile);
    }

    [Fact]
    public async Task ChangeCurrentUserPasswordAsync_ShouldReturnFailed_WhenUserNotFound()
    {
        // Arrange
        _currentUserProvider.GetCurrentUserEntityAsync().Returns((User?)null);
        var dto = CreateChangePasswordDto();

        // Act
        var result = await _service.ChangeCurrentUserPasswordAsync(dto, CancellationToken.None);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Code == ErrorCodeConstants.UserNotFound);
    }

    [Fact]
    public async Task ChangeCurrentUserPasswordAsync_ShouldChangePassword_WhenUserExists()
    {
        // Arrange
        var user = CreateUser();
        _currentUserProvider.GetCurrentUserEntityAsync().Returns(user);
        var dto = CreateChangePasswordDto();

        _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword)
            .Returns(IdentityResult.Success);

        // Act
        var result = await _service.ChangeCurrentUserPasswordAsync(dto, CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);
        await _userManager.Received(1).ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
    }


    [Fact]
    public async Task RequestCurrentUserEmailChangeAsync_ShouldReturnNull_WhenUserNotFound()
    {
        // Arrange
        _currentUserProvider.GetCurrentUserEntityAsync().Returns(Task.FromResult<User?>(null));

        // Act
        var token = await _service.RequestCurrentUserEmailChangeAsync(newEmail, CancellationToken.None);

        // Assert
        Assert.Null(token);
    }

    [Fact]
    public async Task RequestCurrentUserEmailChangeAsync_ShouldReturnToken_WhenUserExists()
    {
        // Arrange
        var user = CreateUser();
        _currentUserProvider.GetCurrentUserEntityAsync().Returns(user);

        _userManager.GenerateChangeEmailTokenAsync(user, newEmail)
            .Returns(Task.FromResult(expectedToken));

        // Act
        var token = await _service.RequestCurrentUserEmailChangeAsync(newEmail, CancellationToken.None);

        // Assert
        Assert.Equal(expectedToken, token);
    }

    [Fact]
    public async Task ConfirmUserEmailChangeAsync_ShouldReturnFailed_WhenUserNotFound()
    {
        // Arrange
        int userId = 1;
        _userManager.FindByIdAsync(userId.ToString()).Returns(Task.FromResult<User?>(null));

        // Act
        var result = await _service.ConfirmUserEmailChangeAsync(userId, "email@mail.com", "token", CancellationToken.None);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Code == ErrorCodeConstants.UserNotFound);
    }

    [Fact]
    public async Task ConfirmUserEmailChangeAsync_ShouldChangeEmail_WhenUserExists()
    {
        // Arrange
        var user = CreateUser();
        int userId = user.Id;

        _userManager.FindByIdAsync(userId.ToString()).Returns(Task.FromResult<User?>(user));
        _userManager.ChangeEmailAsync(user, newEmail, expectedToken).Returns(Task.FromResult(IdentityResult.Success));

        // Act
        var result = await _service.ConfirmUserEmailChangeAsync(userId, newEmail, expectedToken, CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);
        await _userManager.Received(1).ChangeEmailAsync(user, newEmail, expectedToken);
    }

    [Fact]
    public async Task RequestUserPasswordResetAsync_ShouldReturnNull_WhenUserNotFound()
    {
        // Arrange
        var dto = CreateForgotPasswordDto();
        _userManager.FindByEmailAsync(dto.Email).Returns((User?)null);

        // Act
        var token = await _service.RequestUserPasswordResetAsync(dto, CancellationToken.None);

        // Assert
        Assert.Null(token);
    }


    [Fact]
    public async Task RequestUserPasswordResetAsync_ShouldReturnToken_WhenUserExists()
    {
        // Arrange
        var user = CreateUser();
        var dto = CreateForgotPasswordDto();

        _userManager.FindByEmailAsync(dto.Email).Returns(user);
        _userManager.GeneratePasswordResetTokenAsync(user).Returns(expectedToken);

        // Act
        var token = await _service.RequestUserPasswordResetAsync(dto, CancellationToken.None);

        // Assert
        Assert.Equal(expectedToken, token);
    }

    [Fact]
    public async Task ResetUserPasswordAsync_ShouldReturnFailed_WhenUserNotFound()
    {
        // Arrange
        var dto = CreateResetPasswordDto(1);

        _userManager.FindByIdAsync(dto.UserId.ToString()).Returns(Task.FromResult<User?>(null));

        // Act
        var result = await _service.ResetUserPasswordAsync(dto, CancellationToken.None);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Code == ErrorCodeConstants.UserNotFound);
    }

    [Fact]
    public async Task ResetUserPasswordAsync_ShouldResetPassword_WhenUserExists()
    {
        // Arrange
        var user = CreateUser();
        var dto = CreateResetPasswordDto(1);

        _userManager.FindByIdAsync(dto.UserId.ToString()).Returns(Task.FromResult<User?>(user));
        _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword).Returns(Task.FromResult(IdentityResult.Success));

        // Act
        var result = await _service.ResetUserPasswordAsync(dto, CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);
        await _userManager.Received(1).ResetPasswordAsync(user, dto.Token, dto.NewPassword);
    }
}