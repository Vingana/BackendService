using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTO.Auth;
using WebApp.Services.AuthServices;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("sign-up")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterUserAsync([FromBody] RegisterDto dto, CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterUserAsync(dto, cancellationToken);
        return Created(string.Empty, result);
    }

    [HttpPost("sign-in")]
    [AllowAnonymous]
    public async Task<IActionResult> LoginUserAsync([FromBody] LoginDto dto, CancellationToken cancellationToken)
    {
        var result = await _authService.LoginUserAsync(dto, cancellationToken);
        if (result == null)
            return Unauthorized();

        return Ok(result);
    }
}