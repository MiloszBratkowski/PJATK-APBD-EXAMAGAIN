using Caas1.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Caas1.Services;

public interface IItemService
{
    Task<GetPurchasesDto> GetPurchasesByIDAsync(int id);
    
    Task<IActionResult> AddWashingMachine();
}