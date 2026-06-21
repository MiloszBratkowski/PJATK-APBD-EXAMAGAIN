using Microsoft.EntityFrameworkCore;
using PJATKZMIANANAZWY.Entities;

namespace PJATKZMIANANAZWY.Data;

public class AppDbcontext : DbContext
{
    protected AppDbcontext() { }
    
    public AppDbcontext(DbContextOptions<AppDbcontext> options) : base(options) { }
    
    public DbSet<Washing_Machine> WashingMachines { get; set; }
    public DbSet<Available_Program> AvailablePrograms { get; set; }
    public DbSet<Entities.Program>  Programs { get; set; }
    public DbSet<Purchase_History> PurchaseHistories { get; set; }
    public DbSet<Customer> Customers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Washing_Machine>().ToTable("Washing_Machine");
        modelBuilder.Entity<Available_Program>().ToTable("Available_Program");
        modelBuilder.Entity<Entities.Program>().ToTable("Program");
        modelBuilder.Entity<Purchase_History>().ToTable("Purchase_History");
        modelBuilder.Entity<Customer>().ToTable("Customer");
        
        modelBuilder.Entity<Washing_Machine>().HasKey(e => e.Washing_MachineId);
        modelBuilder.Entity<Available_Program>().HasKey(e => e.AvailableProgramId);
        modelBuilder.Entity<Entities.Program>().HasKey(e => e.ProgramId);
        modelBuilder.Entity<Purchase_History>().HasKey(e => new {e.AvailableProgramId, e.CustomerId});
        modelBuilder.Entity<Customer>().HasKey(e => e.CustomerId);
        
        modelBuilder.Entity<Washing_Machine>()
            .HasMany(p => p.AvailablePrograms)
            .WithOne(f => f.WashingMachine)
            .HasForeignKey(f => f.WashingMachineId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Entities.Program>()
            .HasMany(p => p.AvailablePrograms)
            .WithOne(f => f.Program)
            .HasForeignKey(f => f.ProgramId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Available_Program>()
            .HasMany(p => p.PurchaseHistories)
            .WithOne(f => f.AvailableProgram)
            .HasForeignKey(f => f.AvailableProgramId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Customer>()
            .HasMany(p => p.PurchaseHistories)
            .WithOne(f => f.Customer)
            .HasForeignKey(f => f.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Washing_Machine>(i =>
        {
            i.Property(e => e.Washing_MachineId).IsRequired();
            i.Property(e => e.MaxWeight).HasColumnType("decimal(10,2)").IsRequired();
            i.Property(e => e.SerialNumber).HasColumnType("varchar(100)").HasMaxLength(100).IsRequired();
        });
        
        modelBuilder.Entity<Available_Program>(i =>
        {
            i.Property(e => e.AvailableProgramId).IsRequired();
            i.Property(e => e.WashingMachineId).IsRequired();
            i.Property(e => e.ProgramId).IsRequired();
            i.Property(e => e.Price).HasColumnType("decimal(10,2)").IsRequired();
        });
        
        modelBuilder.Entity<Entities.Program>(i =>
        {
            i.Property(e => e.ProgramId).IsRequired();
            i.Property(e => e.Name).HasColumnType("nvarchar(50)").HasMaxLength(50).IsRequired();
            i.Property(e => e.DurationMinutes).IsRequired();
            i.Property(e => e.TemperatureCelsius).IsRequired();
        });
        
        modelBuilder.Entity<Purchase_History>(i =>
        {
            i.Property(e => e.AvailableProgramId).IsRequired();
            i.Property(e => e.CustomerId).IsRequired();
            i.Property(e => e.PurchaseDate).HasColumnType("datetime").HasMaxLength(50);
        });
        
        modelBuilder.Entity<Customer>(i =>
        {
            i.Property(e => e.CustomerId).IsRequired();
            i.Property(e => e.FirstName).HasColumnType("nvarchar(50)").HasMaxLength(50).IsRequired();
            i.Property(e => e.LastName).HasColumnType("nvarchar(100)").HasMaxLength(100).IsRequired();
            i.Property(e => e.PhoneNumber).HasColumnType("nvarchar(100)").HasMaxLength(100);
        });
        
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasData(new Customer[]
        {
            new Customer
            {
                CustomerId = 1,
                FirstName = "John",
                LastName = "Doe"
            }
        });
        modelBuilder.Entity<Washing_Machine>().HasData(new Washing_Machine[]
        {
            new Washing_Machine
            {
                Washing_MachineId = 1,
                SerialNumber = "WM2012/S431/12",
                MaxWeight = 32.23
            },
            new Washing_Machine
            {
                Washing_MachineId = 2,
                SerialNumber = "WM2014/S491/28",
                MaxWeight = 52.23
            }
        });
        modelBuilder.Entity<Entities.Program>().HasData(new Entities.Program[]
        {
            new Entities.Program
            {
                ProgramId = 1,
                Name =  "Quick Wash",
                DurationMinutes = 69,
                TemperatureCelsius = 12
            },
            new Entities.Program
            {
                ProgramId = 2,
                Name =  "Cotton Cycle",
                DurationMinutes = 143,
                TemperatureCelsius = 12
            }
        });
        modelBuilder.Entity<Available_Program>().HasData(new Available_Program[]
        {
            new Available_Program
            {
                AvailableProgramId = 1,
                WashingMachineId = 1,
                ProgramId = 1,
                Price = 33.4
            }, 
            new Available_Program
            {
                AvailableProgramId = 2,
                WashingMachineId = 2,
                ProgramId = 2,
                Price = 48.7
            }
        });
        modelBuilder.Entity<Purchase_History>().HasData(new Purchase_History[]
        {
            new Purchase_History
            {
                PurchaseDate = new DateTime(2025, 6, 3, 9, 0, 0),
                AvailableProgramId = 1,
                CustomerId = 1,
                Rating = 4
            },
            
            new Purchase_History
            {
                PurchaseDate = new DateTime(2025, 6, 3, 9, 0, 0),
                AvailableProgramId = 2,
                CustomerId = 1
            }
        });
    }
}