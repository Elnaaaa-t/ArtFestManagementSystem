using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ArtFest.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Serilog;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthRepository _repo;
    private readonly IConfiguration _configuration;

    public AuthController(AuthRepository repo, IConfiguration configuration)
    {
        _repo = repo;
        _configuration = configuration;
    }

    [HttpPost("student-login")]
    public async Task<IActionResult> StudentLogin([FromBody] LoginRequestDto dto)
    {
        if (dto == null || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Email and Password are required.",
                CorrelationId = HttpContext.TraceIdentifier
            });
        }

        Log.Information("Student login attempt for Email: {Email}", dto.Email);

        var user = await _repo.StudentLogin(dto.Email, dto.Password);

        if (user == null)
        {
            Log.Warning("Invalid student login attempt for Email: {Email}", dto.Email);

            return Unauthorized(new ApiResponse<object>
            {
                Success = false,
                Message = "Invalid credentials.",
                CorrelationId = HttpContext.TraceIdentifier
            });
        }

        var token = GenerateJwtToken(user.StudentId.ToString(), "Student");

        Log.Information("Student login successful. StudentId: {StudentId}", user.StudentId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Login successful.",
            Data = new { Token = token },
            CorrelationId = HttpContext.TraceIdentifier
        });
    }

    [HttpPost("admin-login")]
    public async Task<IActionResult> AdminLogin([FromBody] LoginRequestDto dto)
    {
        if (dto == null || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Email and Password are required.",
                CorrelationId = HttpContext.TraceIdentifier
            });
        }

        Log.Information("Admin login attempt for Email: {Email}", dto.Email);

        var admin = await _repo.AdminLogin(dto.Email, dto.Password);

        if (admin == null)
        {
            Log.Warning("Invalid admin login attempt for Email: {Email}", dto.Email);

            return Unauthorized(new ApiResponse<object>
            {
                Success = false,
                Message = "Invalid credentials.",
                CorrelationId = HttpContext.TraceIdentifier
            });
        }

        var token = GenerateJwtToken(admin.AdminId.ToString(), "Admin");

        Log.Information("Admin login successful. AdminId: {AdminId}", admin.AdminId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Login successful.",
            Data = new { Token = token },
            CorrelationId = HttpContext.TraceIdentifier
        });
    }

    private string GenerateJwtToken(string id, string role)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");

        var jwtKey = jwtSettings["Key"];
        if (string.IsNullOrEmpty(jwtKey))
            throw new Exception("JWT Key is not configured.");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, id),
            new Claim(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(jwtSettings["DurationInMinutes"])),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
