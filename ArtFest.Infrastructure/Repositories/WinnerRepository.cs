using System.Data;
using ArtFest.Domain.DTOs;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

public class WinnerRepository : IWinnerRepository
{
    private readonly string _connectionString;

    public WinnerRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public async Task<IEnumerable<ItemWinnerDto>> GetItemWinners()
    {
        using var connection = new SqlConnection(_connectionString);

        return await connection.QueryAsync<ItemWinnerDto>(
            "sp_ArtFestOperations",
            new { Action = "GetItemWinners" },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<KalaprathibhaDto?> GetKalaprathibha()
    {
        using var connection = new SqlConnection(_connectionString);

        return await connection.QueryFirstOrDefaultAsync<KalaprathibhaDto>(
            "sp_ArtFestOperations",
            new { Action = "GetKalaprathibha" },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<KalathilakamDto?> GetKalathilakam()
    {
        using var connection = new SqlConnection(_connectionString);

        return await connection.QueryFirstOrDefaultAsync<KalathilakamDto>(
            "sp_ArtFestOperations",
            new { Action = "GetKalathilakam" },
            commandType: CommandType.StoredProcedure);
    }
}
