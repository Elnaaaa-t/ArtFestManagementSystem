using ArtFest.Infrastructure.Repositories;
namespace ArtFest.Application.Services;

public class WinnerService
{
    private readonly IWinnerRepository _repository;

    public WinnerService(IWinnerRepository repository)

    {
        _repository = repository;
    }

    public async Task<object> GetItemWinners()
    {
        return await _repository.GetItemWinners();
    }

    public async Task<object> GetKalaprathibha()
    {
        return await _repository.GetKalaprathibha();
    }

    public async Task<object> GetKalathilakam()
    {
        return await _repository.GetKalathilakam();
    }
}
