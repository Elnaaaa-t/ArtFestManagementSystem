using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using ArtFest.Application.Services;
using ArtFest.Domain.DTOs;

namespace ArtFest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class ScoreController : ControllerBase
{
    private readonly ScoreService _service;

    public ScoreController(ScoreService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> AddScore([FromBody] AddScoreDto dto)
    {
        if (dto == null || dto.ParticipationId <= 0)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Invalid score request.",
                CorrelationId = HttpContext.TraceIdentifier
            });
        }

        Log.Information("Admin adding score for ParticipationId: {ParticipationId}",
            dto.ParticipationId);

        var result = await _service.AddScore(
            dto.ParticipationId,
            dto.Judge1,
            dto.Judge2,
            dto.Judge3);

        if (result != "Success")
        {
            Log.Warning("Score validation failed. Reason: {Reason}", result);

            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = result,
                CorrelationId = HttpContext.TraceIdentifier
            });
        }

        Log.Information("Score added successfully for ParticipationId: {ParticipationId}",
            dto.ParticipationId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Score added successfully",
            CorrelationId = HttpContext.TraceIdentifier
        });
    }
}
