using FleetManagement.WebAPI.Data;
using FleetManagement.WebAPI.Interfaces;
using FleetManagement.WebAPI.Models;
using static FleetManagement.WebAPI.Data.SqlExecutor;
namespace FleetManagement.WebAPI.Repositories;
public sealed class UserRepository(SqlExecutor sql) : IUserRepository
{
    public async Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct) =>
        (await sql.QueryAsync("dbo.User_FindByEmail", r =>
            new AppUser(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3)),
            ct, Text("@Email", 254, email))).SingleOrDefault();
    public Task UpsertAsync(string email, string hash, string role, CancellationToken ct) =>
        sql.ExecuteAsync("dbo.User_Upsert", ct, Text("@Email", 254, email),
            Text("@PasswordHash", 512, hash), Text("@Role", 20, role));
}
