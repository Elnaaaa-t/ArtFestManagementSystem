using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ArtFest.Domain.DTOs;


public class ParticipationRepository : IParticipationRepository
{
    private readonly string _connectionString;

    public ParticipationRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public async Task<List<StudentParticipationDto>> GetStudentParticipations(int studentId)
    {
        using var connection = new SqlConnection(_connectionString);

        var result = await connection.QueryAsync<StudentParticipationDto>(
            "sp_ArtFestOperations",
            new { Action = "GetStudentParticipations", StudentId = studentId },
            commandType: CommandType.StoredProcedure);

        return result.ToList();
    }
    public async Task RegisterParticipation(int studentId, int itemId, int? teamId)
    {
        using var connection = new SqlConnection(_connectionString);

        await connection.ExecuteAsync(
            "sp_ArtFestOperations",
            new
            {
                Action = "RegisterParticipation",
                StudentId = studentId,
                ItemId = itemId,
                TeamId = teamId
            },
            commandType: CommandType.StoredProcedure);
    }

}
