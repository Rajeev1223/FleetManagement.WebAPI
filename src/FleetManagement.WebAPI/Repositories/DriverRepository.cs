using FleetManagement.WebAPI.Data;
using FleetManagement.WebAPI.DTOs;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Models;
using Microsoft.Data.SqlClient;
using static FleetManagement.WebAPI.Data.SqlExecutor;
namespace FleetManagement.WebAPI.Repositories;
public sealed class DriverRepository(SqlExecutor sql) : IDriverRepository
{
    private static Driver Map(SqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetBoolean(3));
    private static SqlParameter[] Fields(DriverRequest request) =>
        new[] { Text("@LicenseNumber", 30, request.LicenseNumber), Text("@FullName", 100, request.FullName),
            Bit("@IsActive", request.IsActive) };
    public async Task<IReadOnlyList<Driver>> ListAsync(int offset, int pageSize, CancellationToken ct) =>
        await sql.QueryAsync("dbo.Driver_List", Map, ct, Int("@Offset", offset), Int("@PageSize", pageSize));
    public async Task<Driver?> GetAsync(int id, CancellationToken ct) =>
        (await sql.QueryAsync("dbo.Driver_Get", Map, ct, Int("@Id", id))).SingleOrDefault();
    public async Task<Driver> CreateAsync(DriverRequest request, CancellationToken ct) =>
        (await sql.QueryAsync("dbo.Driver_Create", Map, ct, Fields(request))).Single();
    public async Task<Driver?> UpdateAsync(int id, DriverRequest request, CancellationToken ct) =>
        (await sql.QueryAsync("dbo.Driver_Update", Map, ct,
            new[] { Int("@Id", id) }.Concat(Fields(request)).ToArray())).SingleOrDefault();
    public async Task<bool> DeleteAsync(int id, CancellationToken ct) =>
        await sql.ScalarIntAsync("dbo.Driver_Delete", ct, Int("@Id", id)) == 1;
}
