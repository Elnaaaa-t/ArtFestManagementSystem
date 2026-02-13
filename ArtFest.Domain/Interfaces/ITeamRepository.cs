public interface ITeamRepository
{
    Task<int?> CreateTeam(string teamName);
    Task<bool> IsStudentInAnyTeam(int studentId);
    Task<bool> IsStudentInTeam(int studentId, int teamId);
    Task<string> AddStudentToTeam(int teamId, int studentId);

    
    Task AssignStudentToTeam(int studentId, int teamId);
}
