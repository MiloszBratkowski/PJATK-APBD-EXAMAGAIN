using Microsoft.AspNetCore.Mvc;
using PJATKZMIANANAZWY.DTOs;

namespace PJATKZMIANANAZWY.Services;

public interface IItemService
{
    Task<GetPurchasesDto> GetPurchasesByIDAsync(int id);
    
    Task<Entities.Washing_Machine> AddWashingMachine(CreateWashingMachineDto dto);
}