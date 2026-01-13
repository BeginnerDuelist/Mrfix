namespace MrFix.Shared.Models.Dto.Auth;

public class RegisterDto
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
}
