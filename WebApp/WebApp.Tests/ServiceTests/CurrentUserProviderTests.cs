using Microsoft.AspNetCore.Identity;
using NSubstitute;
using WebApp.Services.Shared;

namespace WebApp.Tests.ServiceTests;

public class CurrentUserProviderTests
{
    [Fact]
    public async Task GetCurrentUserEntityAsync_Should_Return_User_When_Id_Exists()
    {
        // Arrange
        var userId = 123;
        var user = new User { Id = userId };

        var userContext = Substitute.For<IUserContextService>();
        userContext.GetUserId().Returns(userId);

        var userManager = Substitute.For<UserManager<User>>(
            Substitute.For<IUserStore<User>>(), null, null, null, null, null, null, null, null);

        userManager.FindByIdAsync(userId.ToString()).Returns(user);

        var provider = new CurrentUserProvider(userContext, userManager);

        // Act
        var result = await provider.GetCurrentUserEntityAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(userId, result!.Id);
    }

    [Fact]
    public async Task GetCurrentUserEntityAsync_Should_Return_Null_When_Id_Is_Null()
    {
        // Arrange
        var userContext = Substitute.For<IUserContextService>();
        userContext.GetUserId().Returns((int?)null);

        var userManager = Substitute.For<UserManager<User>>(
            Substitute.For<IUserStore<User>>(), null, null, null, null, null, null, null, null);

        var provider = new CurrentUserProvider(userContext, userManager);

        // Act
        var result = await provider.GetCurrentUserEntityAsync();

        // Assert
        Assert.Null(result);
    }
}