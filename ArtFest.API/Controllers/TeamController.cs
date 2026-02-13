using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using ArtFest.Application.Services;
using ArtFest.Domain.DTOs;

namespace ArtFest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Student")]
public class TeamController : ControllerBase
{
    private readonly TeamService _service;

    public TeamController(TeamService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTeam([FromBody] CreateTeamDto dto)
    {
        if (dto == null ||
            string.IsNullOrWhiteSpace(dto.TeamName) ||
            dto.StudentIds == null ||
            dto.StudentIds.Count == 0)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Invalid team data.",
                CorrelationId = HttpContext.TraceIdentifier
            });
        }

        Log.Information("Team creation attempt for TeamName: {TeamName}", dto.TeamName);

        var result = await _service.CreateTeam(dto.TeamName, dto.StudentIds);

        if (!result.Success)
        {
            Log.Warning("Team creation failed. Reason: {Reason}", result.Message);

            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = result.Message,
                CorrelationId = HttpContext.TraceIdentifier
            });
        }

        Log.Information("Team created successfully with TeamId: {TeamId}", result.TeamId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = result.Message,
            Data = new { TeamId = result.TeamId },
            CorrelationId = HttpContext.TraceIdentifier
        });
    }
}
