using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Identity.Api.Services;

public class JwtTokenService
{
    private readonly IConfiguration _config;
    public JwtTokenService(IConfiguration config) => _config = config;

    public (string token, int expiresInSeconds) CreateAccessToken(int userId, string mobile, IEnumerable<string> roles)
    {
        var issuer = _config["Jwt:Issuer"]!;
        var audience = _config["Jwt:Audience"]!;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var minutes = int.Parse(_config["Jwt:AccessTokenMinutes"]!);
        var expires = DateTime.UtcNow.AddMinutes(minutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new("mobile", mobile),
        };

        foreach (var r in roles)
            claims.Add(new(ClaimTypes.Role, r));

        var token = new JwtSecurityToken(issuer, audience, claims, DateTime.UtcNow, expires, creds);
        return (new JwtSecurityTokenHandler().WriteToken(token), minutes * 60);
    }

    public int RefreshExpiresInSeconds()
    {
        var days = int.Parse(_config["Jwt:RefreshTokenDays"]!);
        return days * 24 * 60 * 60;
    }
}
