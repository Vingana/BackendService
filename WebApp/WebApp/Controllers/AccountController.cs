using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTO.User;
using WebApp.Services.AccountServices;

[ApiController]
[Authorize]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _service;

    public AccountController(IAccountService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<UserDto>> GetAsync(CancellationToken cancellationToken)
    {
        var user = await _service.GetCurrentUserAsync(cancellationToken);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpPatch("username")]
    public async Task<IActionResult> UpdateUsernameAsync([FromBody] UserUpdateDto dto, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateCurrentUsernameAsync(dto.Username, cancellationToken);
        if (result.Succeeded)
            return NoContent();

        return BadRequest(result.Errors);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAsync(CancellationToken cancellationToken)
    {
        var result = await _service.DeleteCurrentUserAsync(cancellationToken);
        if (result.Succeeded)
            return NoContent();

        return BadRequest(result.Errors);
    }

    [HttpPatch("change-password")]
    public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePasswordDto dto, CancellationToken cancellationToken)
    {
        var result = await _service.ChangeCurrentUserPasswordAsync(dto, cancellationToken);
        if (result.Succeeded)
            return NoContent();

        return BadRequest(result.Errors);
    }

    [HttpPost("request-email-change")]
    public async Task<IActionResult> RequestEmailChangeAsync([FromBody] ChangeEmailDto dto, CancellationToken cancellationToken)
    {
        var token = await _service.RequestCurrentUserEmailChangeAsync(dto.NewEmail, cancellationToken);
        if (token == null)
            return NotFound();

        return Ok(new { Token = token });
    }

    [AllowAnonymous]
    [HttpGet("confirm-email-change")]
    public async Task<IActionResult> ConfirmEmailChangeAsync([FromQuery] int userId, [FromQuery] string newEmail, [FromQuery] string token, CancellationToken cancellationToken)
    {
        var result = await _service.ConfirmUserEmailChangeAsync(userId, newEmail, token, cancellationToken);
        if (result.Succeeded)
            return NoContent();

        return BadRequest(result.Errors);
    }

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPasswordAsync([FromBody] ForgotPasswordDto dto, CancellationToken cancellationToken)
    {
        var token = await _service.RequestUserPasswordResetAsync(dto, cancellationToken);
        return Ok(new { Token = token });
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordDto dto, CancellationToken cancellationToken)
    {
        var result = await _service.ResetUserPasswordAsync(dto, cancellationToken);
        if (result.Succeeded)
            return NoContent();

        return BadRequest(result.Errors);
    }

    [HttpPatch("avatar")]
    public async Task<IActionResult> UpdateProfilePictureAsync([FromForm] ProfilePicUploadDto dto, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateCurrentUserProfilePictureAsync(dto.File, cancellationToken);
        if (result.Succeeded)
            return NoContent();

        return BadRequest(result.Errors);
    }
}