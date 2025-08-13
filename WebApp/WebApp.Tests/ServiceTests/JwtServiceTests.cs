using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using NSubstitute;
using System.IdentityModel.Tokens.Jwt;
using WebApp.Options;
using WebApp.Services.JwtServices;

namespace WebApp.Tests.ServiceTests;

public class JwtServiceTests
{
    private readonly JwtOptions _jwtOptions = new()
    {
        Key = "SuperSecretKeyForTestingPurposesOnly!",
        Issuer = "TestIssuer",
        Audience = "TestAudience",
        ExpirationMinutes = 60
    };

    private User CreateUser(int id, string email, string username) => new()
    {
        Id = id,
        Email = email,
        UserName = username
    };

    private UserManager<User> CreateUserManager(User user, params string[] roles)
    {
        var userManager = Substitute.For<UserManager<User>>(
            Substitute.For<IUserStore<User>>(),
            null, null, null, null, null, null, null, null);

        userManager.GetRolesAsync(user).Returns(Task.FromResult((IList<string>)roles.ToList()));
        return userManager;
    }

    private IOptions<JwtOptions> CreateOptions()
    {
        var options = Substitute.For<IOptions<JwtOptions>>();
        options.Value.Returns(_jwtOptions);
        return options;
    }

    [Fact]
    public async Task GenerateTokenAsync_ShouldIncludeAllClaims_WhenUserHasRoles()
    {
        var user = CreateUser(123, "user@example.com", "testuser");
        var userManager = CreateUserManager(user, "Admin", "User");
        var jwtService = new JwtService(CreateOptions(), userManager);

        var tokenString = await jwtService.GenerateTokenAsync(user);
        var token = new JwtSecurityTokenHandler().ReadJwtToken(tokenString);

        Assert.Equal(_jwtOptions.Issuer, token.Issuer);
        Assert.Equal(_jwtOptions.Audience, token.Audiences.First());

        Assert.Contains(token.Claims, c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == user.Id.ToString());
        Assert.Contains(token.Claims, c => c.Type == JwtRegisteredClaimNames.Email && c.Value == user.Email);
        Assert.Contains(token.Claims, c => c.Type == JwtRegisteredClaimNames.UniqueName && c.Value == user.UserName);
        Assert.Contains(token.Claims, c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier && c.Value == user.Id.ToString());

        var roles = token.Claims.Where(c => c.Type == System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToList();
        Assert.Contains("Admin", roles);
        Assert.Contains("User", roles);

        Assert.True(token.ValidTo > DateTime.UtcNow);
    }

    [Fact]
    public async Task GenerateTokenAsync_ShouldNotIncludeRoles_WhenUserHasNoRoles()
    {
        var user = CreateUser(456, "noroles@example.com", "norolesuser");
        var userManager = CreateUserManager(user);
        var jwtService = new JwtService(CreateOptions(), userManager);

        var tokenString = await jwtService.GenerateTokenAsync(user);
        var token = new JwtSecurityTokenHandler().ReadJwtToken(tokenString);

        Assert.DoesNotContain(token.Claims, c => c.Type == System.Security.Claims.ClaimTypes.Role);
        Assert.Contains(token.Claims, c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == user.Id.ToString());
    }

    [Fact]
    public async Task GenerateTokenAsync_ShouldIncludeIatClaim()
    {
        var user = CreateUser(789, "iat@example.com", "iatuser");
        var userManager = CreateUserManager(user, "User");
        var jwtService = new JwtService(CreateOptions(), userManager);

        var tokenString = await jwtService.GenerateTokenAsync(user);
        var token = new JwtSecurityTokenHandler().ReadJwtToken(tokenString);

        var iatClaim = token.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Iat);
        Assert.NotNull(iatClaim);

        var parsed = long.TryParse(iatClaim!.Value, out var iatUnix);
        Assert.True(parsed);

        var iatTime = DateTimeOffset.FromUnixTimeSeconds(iatUnix).UtcDateTime;
        var diff = DateTime.UtcNow - iatTime;

        Assert.True(diff.TotalMinutes < 5);
    }
}