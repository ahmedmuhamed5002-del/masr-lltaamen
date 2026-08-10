using Microsoft.Data.SqlClient;

namespace MyInternProject.Data;

public class DatabaseConnection
{
    private readonly string _connectionString;



    // ASP.NET core gives The class all Configuration 
    // class Allocates As it needs
    public DatabaseConnection(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string not found.");
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}