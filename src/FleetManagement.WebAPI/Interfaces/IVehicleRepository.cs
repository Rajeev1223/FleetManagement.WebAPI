using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Models;
namespace FleetManagement.WebAPI.Interfaces;
public interface IVehicleRepository
{
    Task<IReadOnlyList<Vehicle>> ListAsync(int offset, int pageSize, CancellationToken ct);
    Task<Vehicle?> GetAsync(int id, CancellationToken ct);
    Task<Vehicle> CreateAsync(VehicleRequest request, CancellationToken ct);
    Task<Vehicle?> UpdateAsync(int id, VehicleRequest request, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
