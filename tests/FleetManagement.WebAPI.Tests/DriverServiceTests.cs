using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Models;
using FleetManagement.WebAPI.Services;
using Xunit;

namespace FleetManagement.WebAPI.Tests;
public sealed class DriverServiceTests
{
    [Fact]
    public async Task Create_normalizes_license_and_name()
    {
        var service = new DriverService(new FakeDrivers());
        var result = await service.CreateAsync(new(" demo-123 ", " Demo Driver ", true), default);
        Assert.Equal("DEMO-123", result.LicenseNumber);
        Assert.Equal("Demo Driver", result.FullName);
    }

    private sealed class FakeDrivers : IDriverRepository
    {
        public Task<Driver> CreateAsync(DriverRequest request, CancellationToken ct) =>
            Task.FromResult(new Driver(1, request.LicenseNumber, request.FullName, request.IsActive));
        public Task<IReadOnlyList<Driver>> ListAsync(int offset, int pageSize, CancellationToken ct) => throw new NotSupportedException();
        public Task<Driver?> GetAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public Task<Driver?> UpdateAsync(int id, DriverRequest request, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> DeleteAsync(int id, CancellationToken ct) => throw new NotSupportedException();
    }
}
