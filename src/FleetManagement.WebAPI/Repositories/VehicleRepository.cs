using FleetManagement.WebAPI.Data;
using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Models;
using Microsoft.Data.SqlClient;
using static FleetManagement.WebAPI.Data.SqlExecutor;
namespace FleetManagement.WebAPI.Repositories;
public sealed class VehicleRepository(SqlExecutor sql) : IVehicleRepository
{
    private static Vehicle Map(SqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetBoolean(3));
    private static SqlParameter[] Fields(VehicleRequest request) =>
        new[] { Text("@RegistrationNumber", 20, request.RegistrationNumber), Text("@MakeModel", 80, request.MakeModel),
            Bit("@IsActive", request.IsActive) };
    public async Task<IReadOnlyList<Vehicle>> ListAsync(int offset, int pageSize, CancellationToken ct) =>
        await sql.QueryAsync("dbo.Vehicle_List", Map, ct, Int("@Offset", offset), Int("@PageSize", pageSize));
    public async Task<Vehicle?> GetAsync(int id, CancellationToken ct) =>
        (await sql.QueryAsync("dbo.Vehicle_Get", Map, ct, Int("@Id", id))).SingleOrDefault();
    public async Task<Vehicle> CreateAsync(VehicleRequest request, CancellationToken ct) =>
        (await sql.QueryAsync("dbo.Vehicle_Create", Map, ct, Fields(request))).Single();
    public async Task<Vehicle?> UpdateAsync(int id, VehicleRequest request, CancellationToken ct) =>
        (await sql.QueryAsync("dbo.Vehicle_Update", Map, ct,
            new[] { Int("@Id", id) }.Concat(Fields(request)).ToArray())).SingleOrDefault();
    public async Task<bool> DeleteAsync(int id, CancellationToken ct) =>
        await sql.ScalarIntAsync("dbo.Vehicle_Delete", ct, Int("@Id", id)) == 1;
}
