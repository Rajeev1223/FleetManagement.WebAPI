using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Models;
namespace FleetManagement.WebAPI.Interfaces;
public interface IUserRepository
{
    Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct);
    Task UpsertAsync(string email, string hash, string role, CancellationToken ct);
}
public interface IAuthService
{
    Task<TokenResponse?> LoginAsync(LoginRequest request, CancellationToken ct);
}
public interface ITokenService
{
    TokenResponse Create(AppUser user);
}
