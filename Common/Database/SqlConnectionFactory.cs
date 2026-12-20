using Microsoft.Data.SqlClient;

namespace booking_app.Common.Database;

public class SqlConnectionFactory(IConfiguration configuration)
{
    private readonly string _connectionString =
        configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "Database connection string is not configured."
        );

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}