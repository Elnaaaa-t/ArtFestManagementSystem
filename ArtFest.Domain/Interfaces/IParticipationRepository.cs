using ArtFest.Domain.Models;
using ArtFest.Domain.DTOs;
public interface IParticipationRepository
{
    Task<List<StudentParticipationDto>> GetStudentParticipations(int studentId);

    Task RegisterParticipation(int studentId, int itemId, int? teamId);
}
