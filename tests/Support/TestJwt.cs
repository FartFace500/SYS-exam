using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace EventApp.Tests.Support;

public static class TestJwt
{
    public const string SigningKey = "local-eventapp-demo-key-only-change-before-any-real-deployment-2026";

    public static string Create(params Claim[] claims)
    {
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static string Attendee(string subject = "mobile-user")
        => Create(new Claim("sub", subject), new Claim("role", "attendee"));
}
