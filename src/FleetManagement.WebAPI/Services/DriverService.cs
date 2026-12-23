using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Models;
namespace FleetManagement.WebAPI.Services;
public sealed class DriverService(IDriverRepository repository) : IDriverService
{
    public Task<IReadOnlyList<Driver>> ListAsync(int offset, int pageSize, CancellationToken ct) =>
        repository.ListAsync(offset, pageSize, ct);
    public Task<Driver?> GetAsync(int id, CancellationToken ct) => repository.GetAsync(id, ct);
    public Task<Driver> CreateAsync(DriverRequest request, CancellationToken ct) =>
        repository.CreateAsync(Normalize(request), ct);
    public Task<Driver?> UpdateAsync(int id, DriverRequest request, CancellationToken ct) =>
        repository.UpdateAsync(id, Normalize(request), ct);
    public Task<bool> DeleteAsync(int id, CancellationToken ct) => repository.DeleteAsync(id, ct);
    private static DriverRequest Normalize(DriverRequest request) => request with
    {
        LicenseNumber = request.LicenseNumber.Trim().ToUpperInvariant(),
        FullName = request.FullName.Trim()
    };
}
