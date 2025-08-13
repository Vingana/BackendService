using NSubstitute;
using WebApp.Constants.Validation;
using WebApp.DTO.Auth;
using WebApp.Services.AuthServices;
using WebApp.Services.JwtServices;
using WebApp.Tests.TestBases;
using Microsoft.AspNetCore.Identity;

namespace WebApp.Tests.ServiceTests;

public class LoginTests : UserManagerTestBase
{
    private const string Username = "Tester";
    private const string Password = "Test_123";
    private const string Email = "test@test.com";
    private const string AccessToken = "access_token";

    [Fact]
    public async Task LoginUserAsync_ShouldReturnToken_WhenCredentialsAreValid()
    {
        // Arrange
        var user = new User { UserName = Username, Email = Email };
        var userManager = GetUserManager<User>();

        userManager.FindByNameAsync(Username)
            .Returns(user);

        userManager.CheckPasswordAsync(user, Password)
            .Returns(true);

        var jwtService = Substitute.For<IJwtService>();
        jwtService.GenerateTokenAsync(user)
            .Returns(AccessToken);

        var authService = new AuthService(userManager, jwtService);

        // Act
        var response = await authService.LoginUserAsync(new LoginDto
        {
            Username = Username,
            Password = Password
        }, CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(AccessToken, response!.Token);
        Assert.Equal(ValidationMessages.Successful("Login"), response.Message);
    }
    
    [Fact]
    public async Task LoginUserAsync_ShouldReturnNull_WhenUserNotFound()
    {
        // Arrange
        var userManager = GetUserManager<User>();

        userManager.FindByNameAsync(Username)
            .Returns((User?)null);

        var jwtService = Substitute.For<IJwtService>();

        var authService = new AuthService(userManager, jwtService);

        // Act
        var response = await authService.LoginUserAsync(new LoginDto
        {
            Username = Username,
            Password = Password
        }, CancellationToken.None);

        // Assert
        Assert.Null(response);
    }

    [Fact]
    public async Task LoginUserAsync_ShouldReturnNull_WhenPasswordIsIncorrect()
    {
        // Arrange
        var user = new User { UserName = Username };
        var userManager = GetUserManager<User>();

        userManager.FindByNameAsync(Username)
            .Returns(user);

        userManager.CheckPasswordAsync(user, Password)
            .Returns(false);

        var jwtService = Substitute.For<IJwtService>();

        var authService = new AuthService(userManager, jwtService);

        // Act
        var response = await authService.LoginUserAsync(new LoginDto
        {
            Username = Username,
            Password = Password
        }, CancellationToken.None);

        // Assert
        Assert.Null(response);
    }
    [Fact]
    public async Task RegisterUserAsync_ShouldRunSuccessfully()
    {
        // Arrange
        var userManager = GetUserManager<User>();

        userManager.CreateAsync(Arg.Any<User>(), Arg.Any<string>())
            .Returns(IdentityResult.Success);

        userManager.AddToRoleAsync(Arg.Any<User>(), Arg.Any<string>())
            .Returns(IdentityResult.Success);

        var jwtService = Substitute.For<IJwtService>();
        jwtService.GenerateTokenAsync(Arg.Any<User>())
            .Returns(AccessToken);

        var authService = new AuthService(userManager, jwtService);

        // Act
        var response = await authService.RegisterUserAsync(new RegisterDto
        {
            Email = Email,
            Password = Password,
            UserName = Username
        }, CancellationToken.None);

        // Assert
        Assert.Equal(AccessToken, response.Token);
        Assert.Equal(
            ValidationMessages.Successful("Registration"),
            response.Message);
    }

    [Fact]
    public async Task RegisterUserAsync_ShouldReturnError_WhenCreateFails()
    {
        // Arrange
        var errorMessage = "Email already exists";
        var userManager = GetUserManager<User>();

        userManager.CreateAsync(Arg.Any<User>(), Arg.Any<string>())
            .Returns(IdentityResult.Failed(new IdentityError { Description = errorMessage }));

        var jwtService = Substitute.For<IJwtService>();
        var authService = new AuthService(userManager, jwtService);

        // Act
        var response = await authService.RegisterUserAsync(new RegisterDto
        {
            Email = Email,
            Password = Password,
            UserName = Username
        }, CancellationToken.None);

        // Assert
        Assert.Equal(string.Empty, response.Token);
        Assert.Equal(
            ValidationMessages.Failed("Registration", errorMessage),
            response.Message);
    }

    [Fact]
    public async Task RegisterUserAsync_ShouldReturnError_WhenAddToRoleFails()
    {
        // Arrange
        var errorMessage = "Role assignment failed";
        var userManager = GetUserManager<User>();

        userManager.CreateAsync(Arg.Any<User>(), Arg.Any<string>())
            .Returns(IdentityResult.Success);

        userManager.AddToRoleAsync(Arg.Any<User>(), Arg.Any<string>())
            .Returns(IdentityResult.Failed(new IdentityError { Description = errorMessage }));

        var jwtService = Substitute.For<IJwtService>();
        var authService = new AuthService(userManager, jwtService);

        // Act
        var response = await authService.RegisterUserAsync(new RegisterDto
        {
            Email = Email,
            Password = Password,
            UserName = Username
        }, CancellationToken.None);

        // Assert
        Assert.Equal(string.Empty, response.Token);
        Assert.Equal(
            ValidationMessages.Failed("Role assignment", errorMessage),
            response.Message);
    }
}