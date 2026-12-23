using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Models;
namespace FleetManagement.WebAPI.Services;
public sealed class VehicleService(IVehicleRepository repository) : IVehicleService
{
    public Task<IReadOnlyList<Vehicle>> ListAsync(int offset, int pageSize, CancellationToken ct) =>
        repository.ListAsync(offset, pageSize, ct);
    public Task<Vehicle?> GetAsync(int id, CancellationToken ct) => repository.GetAsync(id, ct);
    public Task<Vehicle> CreateAsync(VehicleRequest request, CancellationToken ct) =>
        repository.CreateAsync(Normalize(request), ct);
    public Task<Vehicle?> UpdateAsync(int id, VehicleRequest request, CancellationToken ct) =>
        repository.UpdateAsync(id, Normalize(request), ct);
    public Task<bool> DeleteAsync(int id, CancellationToken ct) => repository.DeleteAsync(id, ct);
    private static VehicleRequest Normalize(VehicleRequest request) => request with
    {
        RegistrationNumber = request.RegistrationNumber.Trim().ToUpperInvariant(),
        MakeModel = request.MakeModel.Trim()
    };
}
