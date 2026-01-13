namespace MrFix.Shared.Models.Dto.RefreshToken
{
    public class RefreshTokenResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public DateTime AccessTokenExpires { get; set; }
    }
}
