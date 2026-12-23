using Microsoft.Data.SqlClient;
namespace FleetManagement.WebAPI.Data;
public sealed class SqlConnectionFactory(IConfiguration configuration)
{
    private readonly string _connectionString = configuration.GetConnectionString("FleetDb")
        ?? throw new InvalidOperationException("ConnectionStrings:FleetDb is missing.");
    public SqlConnection Create() => new(_connectionString);
}
