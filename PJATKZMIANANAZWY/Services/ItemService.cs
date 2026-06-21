using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PJATKZMIANANAZWY.Data;
using PJATKZMIANANAZWY.DTOs;
using PJATKZMIANANAZWY.Entities;

namespace PJATKZMIANANAZWY.Services;

public class ItemService : IItemService
{
    private readonly AppDbcontext dbContext;

    public ItemService(AppDbcontext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<Washing_Machine> AddWashingMachine(CreateWashingMachineDto dto)
    {
        if (dto.WashingMachine.MaxWeight < 8)
        {
            throw new ArgumentException("Maksymalna dopuszczalna waga nie może być mniejsza niż 8.");
        }

        var alreadyExists = await dbContext.WashingMachines
            .AnyAsync(w => w.SerialNumber == dto.WashingMachine.SerialNumber);
        if (alreadyExists)
        {
            throw new InvalidOperationException("Pralka o podanym numerze seryjnym już istnieje.");
        }

        using var transaction = await dbContext.Database.BeginTransactionAsync();
        try
        {
            var newWashingMachine = new Washing_Machine()
            {
                MaxWeight = dto.WashingMachine.MaxWeight,
                SerialNumber = dto.WashingMachine.SerialNumber
            };
            dbContext.WashingMachines.Add(newWashingMachine);

            foreach (var programDto in dto.AvailablePrograms)
            {
                if (programDto.Price > 25)
                {
                    throw new ArgumentException("Cena programu nie może przekraczać 25.");
                }

                var existingProgram = await dbContext.Programs
                    .FirstOrDefaultAsync(p => p.Name == programDto.ProgramName);
                
                if (existingProgram == null)
                {
                    throw new KeyNotFoundException($"Program o nazwie '{programDto.ProgramName}' nie istnieje.");
                }

                var newAvailableProgram = new Available_Program()
                {
                    WashingMachine = newWashingMachine,
                    Program = existingProgram,
                    Price = programDto.Price,
                };
                dbContext.AvailablePrograms.Add(newAvailableProgram);
            }

            await dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return newWashingMachine;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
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
                Rating = a.Rating,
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
}