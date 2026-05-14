using System.Security.Claims;
using Ecommerce.Api.Domain.Entities;

namespace Ecommerce.Api.Application.Interfaces
{
    public interface ITokenService
    {
        TokenResponse GenerateToken(User user, IList<string> roles);
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
        Task<string> GenerateRefreshTokenAsync();
    }

    public class TokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public string TokenType { get; set; } = "Bearer";
    }
}
