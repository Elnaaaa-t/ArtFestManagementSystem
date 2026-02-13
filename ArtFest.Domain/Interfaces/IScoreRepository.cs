public interface IScoreRepository
{
    Task AddScore(int participationId, int judge1, int judge2, int judge3);
    Task<bool> ParticipationExists(int participationId);
    Task<bool> IsScoreAlreadyAdded(int participationId);
}
