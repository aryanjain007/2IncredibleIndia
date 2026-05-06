using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IncredibleIndia.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace IncredibleIndia.API.Common;

public class JwtTokenGenerator(IConfiguration configuration)
{
    public (string token, DateTime expiresAtUtc) Generate(User user)
    {
        string secret = configuration["Jwt:Secret"] ?? throw new InvalidOperationException("Missing Jwt:Secret.");
        string issuer = configuration["Jwt:Issuer"] ?? "IncredibleIndia";
        string audience = configuration["Jwt:Audience"] ?? "IncredibleIndiaClients";
        int expiryMinutes = int.TryParse(configuration["Jwt:ExpiryMinutes"], out int parsedMinutes) ? parsedMinutes : 120;

        DateTime expiresAtUtc = DateTime.UtcNow.AddMinutes(expiryMinutes);
        byte[] keyBytes = Encoding.UTF8.GetBytes(secret);

        List<Claim> claims =
        [
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("referral_code", user.ReferralCode)
        ];

        var credentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
