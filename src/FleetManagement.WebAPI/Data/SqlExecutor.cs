using System.Data;
using Microsoft.Data.SqlClient;
namespace FleetManagement.WebAPI.Data;
public sealed class SqlExecutor(SqlConnectionFactory factory)
{
    public async Task<List<T>> QueryAsync<T>(string procedure, Func<SqlDataReader,T> map,
        CancellationToken ct, params SqlParameter[] parameters)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(ct);
        await using var cmd = CreateCommand(connection, procedure, parameters);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var rows = new List<T>();
        while (await reader.ReadAsync(ct)) rows.Add(map(reader));
        return rows;
    }
    public async Task<int> ScalarIntAsync(string procedure, CancellationToken ct,
        params SqlParameter[] parameters)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(ct);
        await using var cmd = CreateCommand(connection, procedure, parameters);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
    }
    public async Task ExecuteAsync(string procedure, CancellationToken ct, params SqlParameter[] parameters)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(ct);
        await using var cmd = CreateCommand(connection, procedure, parameters);
        await cmd.ExecuteNonQueryAsync(ct);
    }
    private static SqlCommand CreateCommand(SqlConnection connection, string procedure, SqlParameter[] parameters)
    {
        var cmd = new SqlCommand(procedure, connection)
        { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
        cmd.Parameters.AddRange(parameters);
        return cmd;
    }
    public static SqlParameter Int(string name, int value) => new(name, SqlDbType.Int) { Value = value };
    public static SqlParameter Text(string name, int length, string value) =>
        new(name, SqlDbType.NVarChar, length) { Value = value };
    public static SqlParameter Bit(string name, bool value) => new(name, SqlDbType.Bit) { Value = value };
}
