namespace PJATKZMIANANAZWY.Entities;

public class Available_Program
{
    public int AvailableProgramId { get; set; }
    public int WashingMachineId { get; set; }
    public int ProgramId { get; set; }
    public double Price { get; set; }

    public virtual Washing_Machine WashingMachine { get; set; } = null!;
    public virtual Program Program { get; set; } = null!;
    public virtual ICollection<Purchase_History> PurchaseHistories { get; set; } =   new HashSet<Purchase_History>();
}