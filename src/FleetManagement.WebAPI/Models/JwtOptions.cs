using System.Text;
namespace FleetManagement.WebAPI.Models;
public sealed class JwtOptions
{
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string SigningKey { get; set; } = "";
    public int AccessTokenMinutes { get; set; } = 30;
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Issuer) || string.IsNullOrWhiteSpace(Audience) ||
            Encoding.UTF8.GetByteCount(SigningKey) < 32 || AccessTokenMinutes is < 1 or > 60)
            throw new InvalidOperationException("Configure Jwt:SigningKey (32+ random bytes), issuer, audience and 1-60 minute expiry.");
    }
}
