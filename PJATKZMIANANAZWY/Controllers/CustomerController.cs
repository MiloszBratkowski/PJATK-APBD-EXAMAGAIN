using PJATKZMIANANAZWY.DTOs;
using Microsoft.AspNetCore.Mvc;
using PJATKZMIANANAZWY.Services;

namespace PJATKZMIANANAZWY.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomerController : ControllerBase
{
    private readonly ItemService itemService;
    public CustomerController(ItemService itemService)
    {
        this.itemService = itemService;
    }

    [HttpGet("{id}/purchases")]
    public async Task<IActionResult> GetPurchases(int id)
    {
        var itms = await itemService.GetPurchasesByIDAsync(id);
        if (itms == null) return NotFound();
        return Ok(itms);
    }
    
}