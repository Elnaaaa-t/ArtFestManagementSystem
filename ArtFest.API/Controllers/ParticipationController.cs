using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ArtFest.Application.Services;
using ArtFest.Domain.DTOs;
using Microsoft.Extensions.Logging;

namespace ArtFest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Student")]
public class ParticipationController : ControllerBase
{
    private readonly ParticipationService _service;
    private readonly ILogger<ParticipationController> _logger;

    public ParticipationController(
        ParticipationService service,
        ILogger<ParticipationController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterParticipationDto dto)
    {
        // Validate request
        if (dto == null || dto.ItemId <= 0)
        {
            _logger.LogWarning("Invalid participation request received.");

            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Invalid request data.",
                CorrelationId = HttpContext.TraceIdentifier
            });
        }

        // Get StudentId from JWT Token
        var studentIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (studentIdClaim == null)
        {
            _logger.LogWarning("Token validation failed. NameIdentifier claim missing.");

            return Unauthorized(new ApiResponse<object>
            {
                Success = false,
                Message = "Invalid token.",
                CorrelationId = HttpContext.TraceIdentifier
            });
        }

        var studentId = int.Parse(studentIdClaim.Value);

        _logger.LogInformation(
            "Student {StudentId} attempting to register for Item {ItemId}",
            studentId, dto.ItemId);

        // Call service layer
        var result = await _service.RegisterParticipation(
            studentId,
            dto.ItemId,
            dto.TeamId);

        if (result != "Success")
        {
            _logger.LogWarning(
                "Participation failed for Student {StudentId}. Reason: {Reason}",
                studentId, result);

            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = result,
                CorrelationId = HttpContext.TraceIdentifier
            });
        }

        _logger.LogInformation(
            "Participation successful for Student {StudentId} in Item {ItemId}",
            studentId, dto.ItemId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Participation Registered Successfully",
            CorrelationId = HttpContext.TraceIdentifier
        });
    }
}
