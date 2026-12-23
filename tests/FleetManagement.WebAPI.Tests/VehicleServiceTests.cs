using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Models;
using FleetManagement.WebAPI.Services;
using Xunit;

namespace FleetManagement.WebAPI.Tests;

public sealed class VehicleServiceTests
{
    private readonly FakeVehicles _repo = new();

    [Fact]
    public async Task Create_normalizes_registration_and_model()
    {
        var service = new VehicleService(_repo);
        var result = await service.CreateAsync(new(" ka01ab1234 ", " Demo van ", true), default);
        Assert.Equal("KA01AB1234", result.RegistrationNumber);
        Assert.Equal("Demo van", result.MakeModel);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task Get_missing_returns_null()
    {
        Assert.Null(await new VehicleService(_repo).GetAsync(99, default));
    }

    [Fact]
    public async Task Update_normalizes_and_preserves_id_and_status()
    {
        var service = new VehicleService(_repo);
        var item = await service.CreateAsync(new("TEST-01", "Van", true), default);
        var updated = await service.UpdateAsync(item.Id, new(" test-02 ", " Truck ", false), default);
        Assert.NotNull(updated);
        Assert.Equal(item.Id, updated!.Id);
        Assert.Equal("TEST-02", updated.RegistrationNumber);
        Assert.False(updated.IsActive);
    }

    [Fact]
    public async Task Delete_reports_missing_on_second_attempt()
    {
        var service = new VehicleService(_repo);
        var item = await service.CreateAsync(new("TEST-01", "Van"), default);
        Assert.True(await service.DeleteAsync(item.Id, default));
        Assert.False(await service.DeleteAsync(item.Id, default));
    }

    [Fact]
    public async Task List_forwards_pagination()
    {
        var service = new VehicleService(_repo);
        for (var i = 0; i < 4; i++) await service.CreateAsync(new($"TEST-{i}", "Van"), default);
        var result = await service.ListAsync(1, 2, default);
        Assert.Equal(new[] { 2, 3 }, result.Select(v => v.Id).ToArray());
    }

    private sealed class FakeVehicles : IVehicleRepository
    {
        private readonly Dictionary<int, Vehicle> _data = new();
        private int _id;
        public Task<IReadOnlyList<Vehicle>> ListAsync(int offset, int size, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Vehicle>>(_data.Values.OrderBy(v => v.Id).Skip(offset).Take(size).ToList());
        public Task<Vehicle?> GetAsync(int id, CancellationToken ct) =>
            Task.FromResult(_data.GetValueOrDefault(id));
        public Task<Vehicle> CreateAsync(VehicleRequest request, CancellationToken ct)
        {
            var item = new Vehicle(++_id, request.RegistrationNumber, request.MakeModel, request.IsActive);
            _data.Add(item.Id, item);
            return Task.FromResult(item);
        }
        public Task<Vehicle?> UpdateAsync(int id, VehicleRequest request, CancellationToken ct)
        {
            if (!_data.ContainsKey(id)) return Task.FromResult<Vehicle?>(null);
            var item = new Vehicle(id, request.RegistrationNumber, request.MakeModel, request.IsActive);
            _data[id] = item;
            return Task.FromResult<Vehicle?>(item);
        }
        public Task<bool> DeleteAsync(int id, CancellationToken ct) => Task.FromResult(_data.Remove(id));
    }
}
