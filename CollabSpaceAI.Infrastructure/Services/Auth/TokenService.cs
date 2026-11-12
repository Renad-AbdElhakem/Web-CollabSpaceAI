using CollabSpaceAI.Application.DTOs.Auth;
using CollabSpaceAI.Application.Interfaces.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CollabSpaceAI.Infrastructure.Services.Auth
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration configuration;

        public TokenService(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public TokenDto GenerateTokens(ApplicationUser user)
        {
            // 1. Get Secret Key
            var secretKey = configuration["SecretKey"];

            if (string.IsNullOrWhiteSpace(secretKey) || Encoding.UTF8.GetByteCount(secretKey) < 32)
                throw new InvalidOperationException("JWT SecretKey must be at least 32 bytes.");

            // 2. Create Security Key
            var secretKeyBytes = Encoding.UTF8.GetBytes(secretKey);
            var securityKey = new SymmetricSecurityKey(secretKeyBytes);

            // 3. Create Signing Credentials
            var sign = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // 4. Create Claims
            var claimsList = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // 5. Set Expiration
            var accessTokenExpire = DateTime.UtcNow.AddMinutes(15);
            var refreshTokenExpire = DateTime.UtcNow.AddDays(7);

            // 6. Create Access Token
            var token = new JwtSecurityToken(
                claims: claimsList,
                expires: accessTokenExpire,
                signingCredentials: sign
            );

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenString = tokenHandler.WriteToken(token);

            // 7. Generate Refresh Token
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            var refreshToken = Convert.ToBase64String(randomBytes);

            // 8. Return Tokens
            return new TokenDto
            {
                AccessToken = tokenString,
                RefreshToken = refreshToken,
                AccessTokenExpiresAt = accessTokenExpire,
                RefreshTokenExpiresAt = refreshTokenExpire
            };
        }
    }
}