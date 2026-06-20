using Caas1.Data;
using Caas1.DTOs;
using Caas1.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Caas1.Services;

public class ItemService : IItemService
{
    private readonly AppDbcontext dbContext;

    public ItemService(AppDbcontext dbContext)
    {
        this.dbContext = dbContext;
    }
    
    
    public async Task AddWashingMachine(CreateWashingMachineDto dto)
    {
        var newWashingMachine = new Washing_Machine()
        {
            MaxWeight = dto.WashingMachine.MaxWeight,
            SerialNumber = dto.WashingMachine.SerialNumber
        };
        dbContext.WashingMachines.Add(newWashingMachine);
        foreach (var program in dto.AvailablePrograms)
        {
            var newProgram = new Entities.Program()
            {
                Name = program.ProgramName,
                DurationMinutes = 0,
                TemperatureCelsius = 12
            };
            dbContext.Programs.Add(newProgram);
            var newAvailableProgram = new Available_Program()
            {
                WashingMachine = newWashingMachine,
                Program = newProgram,
                Price = program.Price,
            };
            dbContext.AvailablePrograms.Add(newAvailableProgram);
        }
        await dbContext.SaveChangesAsync();
    }

    public async Task<GetPurchasesDto> GetPurchasesByIDAsync(int id)
    {
        var record = await dbContext.Customers
            .Where(e => e.CustomerId == id)
            .Include(e => e.PurchaseHistories)
                .ThenInclude(e => e.AvailableProgram)
                    .ThenInclude(e => e.Program)
            .Include(e => e.PurchaseHistories)
                .ThenInclude(e => e.AvailableProgram)
                    .ThenInclude(e => e.WashingMachine)
            .FirstOrDefaultAsync();
        if (record == null)
        {
            return null;
        }
        var result = new GetPurchasesDto()
        {
            FirstName = record.FirstName,
            LastName = record.LastName,
            PhoneNumber = record.PhoneNumber,
            Purchases = record.PurchaseHistories.Select(a => new PurchaseDto()
            {
                PurchaseDate = a.PurchaseDate,
                Rating =  a.Rating,
                Price = a.AvailableProgram.Price,
                WashingMachine = new WashingMachineDto()
                {
                    SerialNumber = a.AvailableProgram.WashingMachine.SerialNumber,
                    maxWeight = a.AvailableProgram.WashingMachine.MaxWeight
                },
                Program = new ProgramDto()
                {
                    Name = a.AvailableProgram.Program.Name,
                    DurationMinutes = a.AvailableProgram.Program.DurationMinutes,
                }
            }).ToList(),
        };
        return result;
    }

    public Task<IActionResult> AddWashingMachine()
    {
        throw new NotImplementedException();
    }
}