using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Models;
using FleetManagement.WebAPI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace FleetManagement.WebAPI.Tests;

public sealed class AuthTests
{
    private readonly JwtOptions _options = new()
    {
        Issuer = "test-issuer", Audience = "test-audience",
        SigningKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)), AccessTokenMinutes = 30
    };

    [Fact]
    public void Token_has_valid_signature_issuer_audience_and_role()
    {
        var token = new TokenService(_options).Create(new AppUser(7, "test@example.invalid", "", "Admin"));
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var principal = handler.ValidateToken(token.AccessToken, new TokenValidationParameters
        {
            ValidateIssuer = true, ValidIssuer = _options.Issuer,
            ValidateAudience = true, ValidAudience = _options.Audience,
            ValidateLifetime = true, ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey)),
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            RoleClaimType = "role"
        }, out _);
        Assert.Equal("7", principal.FindFirst("sub")?.Value);
        Assert.True(principal.IsInRole("Admin"));
        Assert.Equal("Bearer", token.TokenType);
        Assert.True(token.ExpiresAtUtc > DateTime.UtcNow);
    }

    [Fact]
    public void Short_signing_key_is_rejected()
    {
        _options.SigningKey = "too-short";
        Assert.Throws<InvalidOperationException>(_options.Validate);
    }

    [Fact]
    public async Task Login_valid_credentials_returns_token()
    {
        var service = CreateAuthService();
        var token = await service.LoginAsync(new(" TEST@example.invalid ", "Demo-test-password!"), default);
        Assert.NotNull(token);
        Assert.Equal("Reader", token!.Role);
    }

    [Theory]
    [InlineData("test@example.invalid", "wrong-password")]
    [InlineData("missing@example.invalid", "Demo-test-password!")]
    public async Task Login_invalid_credentials_returns_null(string email, string password)
    {
        Assert.Null(await CreateAuthService().LoginAsync(new(email, password), default));
    }

    private AuthService CreateAuthService()
    {
        var hasher = new PasswordHasher<AppUser>();
        var user = new AppUser(1, "test@example.invalid", "", "Reader");
        user = user with { PasswordHash = hasher.HashPassword(user, "Demo-test-password!") };
        return new AuthService(new FakeUsers(user), hasher, new TokenService(_options));
    }

    private sealed class FakeUsers(AppUser user) : IUserRepository
    {
        public Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct) =>
            Task.FromResult<AppUser?>(email == user.Email ? user : null);
        public Task UpsertAsync(string email, string hash, string role, CancellationToken ct) =>
            throw new NotSupportedException();
    }
}
