using Microsoft.AspNetCore.Identity;
using WebApp.Constants;
using WebApp.Constants.Validation;
using WebApp.DTO.Auth;
using WebApp.Services.JwtServices;

namespace WebApp.Services.AuthServices;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly IJwtService _jwtService;

    public AuthService(UserManager<User> userManager, IJwtService jwtService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
    }

    public async Task<RegisterDtoResult> RegisterUserAsync(RegisterDto dto, CancellationToken cancellationToken)
    {
        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errorMessage = string.Join("; ", result.Errors.Select(e => e.Description));
            return new RegisterDtoResult
            {
                Message = ValidationMessages.Failed("Registration", errorMessage),
                Token = string.Empty
            };
        }

        var addRoleResult = await _userManager.AddToRoleAsync(user, RoleConstants.User);
        if (!addRoleResult.Succeeded)
        {
            var errorMessage = string.Join("; ", addRoleResult.Errors.Select(e => e.Description));
            return new RegisterDtoResult
            {
                Message = ValidationMessages.Failed("Role assignment", errorMessage),
                Token = string.Empty
            };
        }

        var token = await _jwtService.GenerateTokenAsync(user);

        return new RegisterDtoResult
        {
            Message = ValidationMessages.Successful("Registration"),
            Token = token
        };
    }

    public async Task<LoginDtoResult?> LoginUserAsync(LoginDto dto, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByNameAsync(dto.Username);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            return null;
        }

        var token = await _jwtService.GenerateTokenAsync(user);

        return new LoginDtoResult
        {
            Message = ValidationMessages.Successful("Login"),
            Token = token
        };
    }
}