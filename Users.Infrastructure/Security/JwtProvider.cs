using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Users.Application.Interfaces;

namespace Users.Infrastructure.Security;

public class JwtProvider : IJwtProvider
{
    private const string SecretKey = "THIS_IS_A_SUPER_SUPER_SECRET_KEY_KEY_123456789";

    public string GenerateToken(string phoneNumber)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, phoneNumber)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));

        var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(claims: claims,expires: DateTime.UtcNow.AddHours(1),signingCredentials: creds);
return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}
