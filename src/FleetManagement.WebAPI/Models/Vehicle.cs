namespace FleetManagement.WebAPI.Models;
public sealed record Vehicle(int Id, string RegistrationNumber, string MakeModel, bool IsActive);
