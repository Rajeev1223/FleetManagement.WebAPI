using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
namespace FleetManagement.WebAPI.Controllers;
[ApiController, Route("api/auth")]
public sealed class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("login"), AllowAnonymous, EnableRateLimiting("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var token = await auth.LoginAsync(request, ct);
        if (token is null) return Unauthorized(new ProblemDetails
        { Status = 401, Title = "Invalid credentials." });
        return Ok(token);
    }
}
