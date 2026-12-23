using System.ComponentModel.DataAnnotations;
namespace FleetManagement.WebAPI.DTOs;
public sealed record VehicleRequest(
    [Required, StringLength(20), RegularExpression(@"[A-Za-z0-9 -]+")] string RegistrationNumber,
    [Required, StringLength(80)] string MakeModel,
    bool IsActive = true);
