using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Extensions.Configuration;
using Dapper;
namespace ArtFest.Infrastructure.Repositories;

public class ScoreRepository: IScoreRepository
{
    private readonly string _connectionString;

    public ScoreRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public async Task AddScore(int participationId, int judge1, int judge2, int judge3)
    {
        using var connection = new SqlConnection(_connectionString);

        await connection.ExecuteAsync(
            "sp_ArtFestOperations",
            new
            {
                Action = "AddScore",
                ParticipationId = participationId,
                Judge1 = judge1,
                Judge2 = judge2,
                Judge3 = judge3
            },
            commandType: CommandType.StoredProcedure);
    }
    public async Task<bool> ParticipationExists(int participationId)
    {
        using var connection = new SqlConnection(_connectionString);

        var count = await connection.QueryFirstOrDefaultAsync<int>(
            "SELECT COUNT(1) FROM Participations WHERE ParticipationId = @ParticipationId",
            new { ParticipationId = participationId });

        return count > 0;
    }
    public async Task<bool> IsScoreAlreadyAdded(int participationId)
    {
        using var connection = new SqlConnection(_connectionString);

        var count = await connection.QueryFirstOrDefaultAsync<int>(
            "SELECT COUNT(1) FROM Scores WHERE ParticipationId = @ParticipationId",
            new { ParticipationId = participationId });

        return count > 0;
    }

}
