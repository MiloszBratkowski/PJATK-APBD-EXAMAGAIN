using Caas1.DTOs;
using Caas1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Caas1.Controllers;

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