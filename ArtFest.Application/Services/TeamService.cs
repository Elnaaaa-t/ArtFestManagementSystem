using ArtFest.Infrastructure.Repositories;
namespace ArtFest.Application.Services;

public class TeamService
{
    private readonly ITeamRepository _repository;

    public TeamService(ITeamRepository repository)

    {
        _repository = repository;
    }

    public async Task<(bool Success, string Message, int? TeamId)> CreateTeam(
        string teamName, List<int> studentIds)
    {
        if (string.IsNullOrWhiteSpace(teamName))
            return (false, "Team name is required.", null);

        if (studentIds == null || studentIds.Count == 0)
            return (false, "At least one student is required.", null);

        if (studentIds.Count > 4)
            return (false, "Maximum 4 students allowed in a team.", null);

        if (studentIds.Distinct().Count() != studentIds.Count)
            return (false, "Students must be unique.", null);

        // Check duplicate team name
        var teamId = await _repository.CreateTeam(teamName);

        if (teamId == null)
            return (false, "Team name already exists.", null);

        foreach (var studentId in studentIds)
        {
            var alreadyInTeam = await _repository.IsStudentInAnyTeam(studentId);

            if (alreadyInTeam)
                return (false, $"Student {studentId} is already in another team.", null);

            await _repository.AssignStudentToTeam(studentId, teamId.Value);
        }

        return (true, "Team created successfully.", teamId);
    }
}
