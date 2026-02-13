using ArtFest.Infrastructure.Repositories;
using ArtFest.Domain.Models;
namespace ArtFest.Application.Services;

public class ParticipationService
{
    private readonly IParticipationRepository _repository;
    private readonly ITeamRepository _teamRepository;
    private readonly ItemRepository _itemRepository; // only if no interface exists

    public ParticipationService(
        IParticipationRepository repository,
        ItemRepository itemRepository,
        ITeamRepository teamRepository)
    {
        _repository = repository;
        _itemRepository = itemRepository;
        _teamRepository = teamRepository;
    }


    public async Task<string> RegisterParticipation(int studentId, int itemId, int? teamId)
    {
        // Get existing participations
        var existing = await _repository.GetStudentParticipations(studentId);

        // Get item details
        var items = await _itemRepository.GetItems();
        var item = items.FirstOrDefault(x => x.ItemId == itemId);

        if (item == null)
            return "Invalid item.";

        // Duplicate check FIRST
        if (existing.Any(x => x.ItemId == itemId))
            return "Already registered for this item.";

        // Max 5 total
        if (existing.Count >= 5)
            return "Maximum 5 participations allowed.";

        var individualCount = existing.Count(x =>
    string.Equals(x.ItemType, "Individual", StringComparison.OrdinalIgnoreCase));

        var groupCount = existing.Count(x =>
            string.Equals(x.ItemType, "Group", StringComparison.OrdinalIgnoreCase));


        var isIndividual = string.Equals(item.ItemType, "Individual", StringComparison.OrdinalIgnoreCase);
        var isGroup = string.Equals(item.ItemType, "Group", StringComparison.OrdinalIgnoreCase);

        // Individual limit
        if (isIndividual && individualCount >= 3)
            return "Maximum 3 individual items allowed.";

        // Group limit
        if (isGroup && groupCount >= 2)
            return "Maximum 2 group items allowed.";

        // Individual must NOT have team
        if (isIndividual && teamId != null)
            return "Individual event should not have a team.";

        // Group must have team
        if (isGroup && teamId == null)
            return "Group event requires a team.";

        // Validate team membership
        if (isGroup)
        {
            var validTeamId = teamId.Value;

            var isMember = await _teamRepository
                .IsStudentInTeam(studentId, validTeamId);

            if (!isMember)
                return "You are not a member of this team.";
        }

        await _repository.RegisterParticipation(studentId, itemId, teamId);

        return "Success";
    }
}
