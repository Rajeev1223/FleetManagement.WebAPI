using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Models;
using Microsoft.IdentityModel.Tokens;
namespace FleetManagement.WebAPI.Services;
public sealed class TokenService(JwtOptions options) : ITokenService
{
    public TokenResponse Create(AppUser user)
    {
        var now = DateTime.UtcNow;
        var expiry = now.AddMinutes(options.AccessTokenMinutes);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new Claim("role", user.Role)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey));
        var token = new JwtSecurityToken(options.Issuer, options.Audience, claims,
            notBefore: now, expires: expiry,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new TokenResponse(new JwtSecurityTokenHandler().WriteToken(token), "Bearer", expiry, user.Role);
    }
}
