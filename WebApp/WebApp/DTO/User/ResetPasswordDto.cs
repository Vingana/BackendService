namespace WebApp.DTO.User;

public class ResetPasswordDto
{
    public int UserId { get; set; }
    public string Token { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
}