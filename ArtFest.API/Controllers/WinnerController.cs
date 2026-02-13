using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using ArtFest.Application.Services;
using ArtFest.Domain.DTOs;

namespace ArtFest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Student")]
public class WinnerController : ControllerBase
{
    private readonly WinnerService _service;

    public WinnerController(WinnerService service)
    {
        _service = service;
    }

    [HttpGet("items")]
    public async Task<IActionResult> ItemWinners()
    {
        Log.Information("Fetching item winners");

        var result = await _service.GetItemWinners();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Item winners fetched successfully",
            Data = result,
            CorrelationId = HttpContext.TraceIdentifier
        });
    }

    [HttpGet("kalaprathibha")]
    public async Task<IActionResult> Kalaprathibha()
    {
        Log.Information("Fetching Kalaprathibha");

        var result = await _service.GetKalaprathibha();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Kalaprathibha fetched successfully",
            Data = result,
            CorrelationId = HttpContext.TraceIdentifier
        });
    }

    [HttpGet("kalathilakam")]
    public async Task<IActionResult> Kalathilakam()
    {
        Log.Information("Fetching Kalathilakam");

        var result = await _service.GetKalathilakam();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Kalathilakam fetched successfully",
            Data = result,
            CorrelationId = HttpContext.TraceIdentifier
        });
    }
}
