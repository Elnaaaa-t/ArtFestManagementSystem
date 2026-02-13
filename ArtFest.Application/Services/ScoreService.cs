using ArtFest.Infrastructure.Repositories;
namespace ArtFest.Application.Services;

public class ScoreService
{
    private readonly IScoreRepository _repository;

    public ScoreService(IScoreRepository repository)

    {
        _repository = repository;
    }

    public async Task<string> AddScore(
        int participationId,
        int judge1,
        int judge2,
        int judge3)
    {
        if (participationId <= 0)
            return "Invalid participation ID.";

        // Judge max validation
        if (judge1 < 0 || judge2 < 0 || judge3 < 0)
            return "Score cannot be negative.";

        if (judge1 > 10 || judge2 > 10 || judge3 > 10)
            return "Each judge score must be <= 10.";

        var total = judge1 + judge2 + judge3;

        if (total > 30)
            return "Total score cannot exceed 30.";

        // Check participation exists
        var exists = await _repository.ParticipationExists(participationId);
        if (!exists)
            return "Participation not found.";

        // Prevent duplicate scoring
        var alreadyScored = await _repository.IsScoreAlreadyAdded(participationId);
        if (alreadyScored)
            return "Score already added for this participation.";

        await _repository.AddScore(participationId, judge1, judge2, judge3);

        return "Success";
    }
}
