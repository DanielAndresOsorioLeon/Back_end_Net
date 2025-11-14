namespace Nps.Application.Features.Auth.DTOs
{
    public class AuthResponseDto
    {
        public string Username { get; set; }
        public string Role { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public int ExpiresInMinutes { get; set; }
    }
}
