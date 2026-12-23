using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Models;
using Microsoft.AspNetCore.Identity;
namespace FleetManagement.WebAPI.Services;
public sealed class AuthService(IUserRepository users, IPasswordHasher<AppUser> hasher,
    ITokenService tokens) : IAuthService
{
    public async Task<TokenResponse?> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await users.FindByEmailAsync(email, ct);
        if (user is null) return null;
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed) return null;
        return tokens.Create(user);
    }
}
