namespace FleetManagement.WebAPI.Models;
public sealed record AppUser(int Id, string Email, string PasswordHash, string Role);
