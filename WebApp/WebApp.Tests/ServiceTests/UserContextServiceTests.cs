using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using NSubstitute;
using WebApp.Services.Shared;

namespace WebApp.Tests.ServiceTests;

public class UserContextServiceTests
{
    private static IHttpContextAccessor CreateAccessor(ClaimsPrincipal user)
    {
        var context = new DefaultHttpContext { User = user };
        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns(context);
        return accessor;
    }

    [Fact]
    public void GetUserId_Should_Return_Id_When_Valid()
    {
        // Arrange
        var user = new ClaimsPrincipal(
            new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "42")])
        );
        var service = new UserContextService(CreateAccessor(user));

        // Act
        var result = service.GetUserId();

        // Assert
        Assert.Equal(42, result);
    }

    [Fact]
    public void GetUserId_Should_Return_Null_When_No_Claim()
    {
        // Arrange
        var user = new ClaimsPrincipal(new ClaimsIdentity());
        var service = new UserContextService(CreateAccessor(user));

        // Act
        var result = service.GetUserId();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetUserIdOrThrow_Should_Throw_If_No_Claim()
    {
        // Arrange
        var user = new ClaimsPrincipal(new ClaimsIdentity());
        var service = new UserContextService(CreateAccessor(user));

        // Act & Assert
        Assert.Throws<UnauthorizedAccessException>(() => service.GetUserIdOrThrow());
    }
}