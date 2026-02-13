using System.Data;
using ArtFest.Domain.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ArtFest.Infrastructure.Repositories;

public class TeamRepository : ITeamRepository
{
    private readonly string _connectionString;

    public TeamRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task<int?> CreateTeam(string teamName)
    {
        using var connection = new SqlConnection(_connectionString);

        var existing = await connection.QueryFirstOrDefaultAsync<int>(
            "SELECT COUNT(1) FROM Teams WHERE TeamName = @TeamName",
            new { TeamName = teamName });

        if (existing > 0)
            return null;

        var teamId = await connection.QueryFirstOrDefaultAsync<int>(
            "INSERT INTO Teams (TeamName) OUTPUT INSERTED.TeamId VALUES (@TeamName)",
            new { TeamName = teamName });

        return teamId;
    }

    public async Task AssignStudentToTeam(int studentId, int teamId)
    {
        using var connection = new SqlConnection(_connectionString);

        await connection.ExecuteAsync(
            "INSERT INTO TeamMembers (StudentId, TeamId) VALUES (@StudentId, @TeamId)",
            new { StudentId = studentId, TeamId = teamId });
    }

    public async Task<string> AddStudentToTeam(int teamId, int studentId)
    {
        using var connection = new SqlConnection(_connectionString);

        var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
            "sp_ArtFestOperations",
            new
            {
                Action = "AddStudentToTeam",
                TeamId = teamId,
                StudentId = studentId
            },
            commandType: CommandType.StoredProcedure);

        return result?.Message;
    }

    public async Task<bool> IsStudentInTeam(int studentId, int teamId)
    {
        using var connection = new SqlConnection(_connectionString);

        var count = await connection.QueryFirstOrDefaultAsync<int>(
     "SELECT COUNT(1) FROM TeamMembers WHERE StudentId = @StudentId AND TeamId = @TeamId",
     new { StudentId = studentId, TeamId = teamId });


        return count > 0;
    }

    // ✅ MISSING METHOD — NOW ADDED
    public async Task<bool> IsStudentInAnyTeam(int studentId)
    {
        using var connection = new SqlConnection(_connectionString);

        var count = await connection.QueryFirstOrDefaultAsync<int>(
            "SELECT COUNT(1) FROM TeamMembers WHERE StudentId = @StudentId",
            new { StudentId = studentId });

        return count > 0;
    }
}
