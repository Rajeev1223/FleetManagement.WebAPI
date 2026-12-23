using System.ComponentModel.DataAnnotations;
namespace FleetManagement.WebAPI.DTOs;
public sealed record LoginRequest(
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128)] string Password);
public sealed record TokenResponse(string AccessToken, string TokenType, DateTime ExpiresAtUtc, string Role);
