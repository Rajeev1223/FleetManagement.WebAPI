using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Models;
namespace FleetManagement.WebAPI.Interfaces;
public interface IDriverRepository
{
    Task<IReadOnlyList<Driver>> ListAsync(int offset, int pageSize, CancellationToken ct);
    Task<Driver?> GetAsync(int id, CancellationToken ct);
    Task<Driver> CreateAsync(DriverRequest request, CancellationToken ct);
    Task<Driver?> UpdateAsync(int id, DriverRequest request, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
