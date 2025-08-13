using NSubstitute;
using WebApp.Services.Shared;

namespace WebApp.Tests.TestBases;

public static class UserContextTestBase
{
    public static IUserContextService Create(int userId)
    {
        var userContextService = Substitute.For<IUserContextService>();
        userContextService.GetUserIdOrThrow().Returns(userId);
        return userContextService;
    }
}