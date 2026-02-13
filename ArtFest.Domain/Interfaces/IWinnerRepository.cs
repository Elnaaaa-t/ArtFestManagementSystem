using ArtFest.Domain.DTOs;

public interface IWinnerRepository
{
    Task<IEnumerable<ItemWinnerDto>> GetItemWinners();
    Task<KalaprathibhaDto?> GetKalaprathibha();
    Task<KalathilakamDto?> GetKalathilakam();
}
