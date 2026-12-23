using System.ComponentModel.DataAnnotations;
namespace FleetManagement.WebAPI.DTOs;
public sealed record DriverRequest(
    [Required, StringLength(30), RegularExpression(@"[A-Za-z0-9 -]+")] string LicenseNumber,
    [Required, StringLength(100)] string FullName,
    bool IsActive = true);
