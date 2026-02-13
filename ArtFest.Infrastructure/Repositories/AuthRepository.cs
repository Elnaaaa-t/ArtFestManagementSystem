using System.Data;
using ArtFest.Domain.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

public class AuthRepository
{
    private readonly string _connectionString;

    public AuthRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public async Task<Student?> StudentLogin(string email, string password)
    {
        using var connection = new SqlConnection(_connectionString);

        return await connection.QueryFirstOrDefaultAsync<Student>(
            "sp_ArtFestOperations",
            new { Action = "StudentLogin", Email = email, Password = password },
            commandType: CommandType.StoredProcedure);
    }


    public async Task<Admin?> AdminLogin(string email, string password)
    {
        using var connection = new SqlConnection(_connectionString);

        return await connection.QueryFirstOrDefaultAsync<Admin>(
            "sp_ArtFestOperations",
            new { Action = "AdminLogin", Email = email, Password = password },
            commandType: CommandType.StoredProcedure);
    }

}
