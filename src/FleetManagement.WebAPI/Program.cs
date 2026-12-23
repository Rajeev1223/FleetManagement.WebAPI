using System.Text;
using System.Threading.RateLimiting;
using FleetManagement.WebAPI.Data;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Middleware;
using FleetManagement.WebAPI.Models;
using FleetManagement.WebAPI.Repositories;
using FleetManagement.WebAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;

var seedDemoUser = args.Contains("--seed-demo-user", StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(a => a != "--seed-demo-user").ToArray());
builder.Host.UseSerilog((context, services, config) =>
    config.ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext().WriteTo.Console());

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt configuration is missing.");
jwt.Validate();
builder.Services.AddSingleton(jwt);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Fleet Management API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization", Type = SecuritySchemeType.Http, Scheme = "bearer",
        BearerFormat = "JWT", In = ParameterLocation.Header,
        Description = "Paste the raw access token (no Bearer prefix)."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference
            { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = Array.Empty<string>()
    });
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, ValidIssuer = jwt.Issuer,
            ValidateAudience = true, ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ValidateLifetime = true, RequireExpirationTime = true,
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            NameClaimType = "sub", RoleClaimType = "role",
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
builder.Services.AddSingleton<SqlConnectionFactory>();
builder.Services.AddScoped<SqlExecutor>();
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IDriverRepository, DriverRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IVehicleService, VehicleService>();
builder.Services.AddScoped<IDriverService, DriverService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddSingleton<ITokenService, TokenService>();

var app = builder.Build();
// Explicit local provisioning command; does not start the HTTP server.
if (seedDemoUser)
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("Demo provisioning is Development-only.");
    using var scope = app.Services.CreateScope();
    var email = builder.Configuration["DemoUser:Email"]?.Trim().ToLowerInvariant();
    var password = builder.Configuration["DemoUser:Password"];
    var role = builder.Configuration["DemoUser:Role"] ?? "Admin";
    if (string.IsNullOrWhiteSpace(email) || email.Length > 254 ||
        !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email) ||
        string.IsNullOrWhiteSpace(password) || password.Length < 12 || password.Length > 128 ||
        role is not ("Admin" or "Reader"))
        throw new InvalidOperationException("Set DemoUser:Email, a 12-128 character password and Admin/Reader role.");
    var user = new AppUser(0, email, "", role);
    var hash = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>()
        .HashPassword(user, password);
    await scope.ServiceProvider.GetRequiredService<IUserRepository>()
        .UpsertAsync(email, hash, role, CancellationToken.None);
    app.Logger.LogInformation("Demo account provisioned. Remove the provisioning password from user secrets.");
    return;
}
app.UseSerilogRequestLogging();
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "alive" })).AllowAnonymous();
app.Run();
