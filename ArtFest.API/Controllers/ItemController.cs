using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArtFest.Infrastructure.Repositories;
using ArtFest.Domain.Models;

namespace ArtFest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly ItemRepository _repository;

    public ItemsController(ItemRepository repository)
    {
        _repository = repository;
    }

    // Admin Only
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult CreateItem(Item item)
    {
        _repository.CreateItem(item.ItemName, item.ItemType);
        return Ok("Item Created Successfully");
    }

    // Student + Admin can view
    [Authorize]
    [HttpGet]
    [HttpGet]
    public async Task<IActionResult> GetItems()
    {
        var items = await _repository.GetItems();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Items fetched successfully",
            Data = items,
            CorrelationId = HttpContext.TraceIdentifier
        });
    }

}
