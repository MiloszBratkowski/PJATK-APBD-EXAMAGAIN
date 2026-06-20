namespace Caas1.Entities;

public class Available_Program
{
    public int AvailableProgramId;
    public int WashingMachineId;
    public int ProgramId;
    public double Price;

    public virtual Washing_Machine WashingMachine { get; set; } = null!;
    public virtual Program Program { get; set; } = null!;
    public virtual ICollection<Purchase_History> PurchaseHistories { get; set; } =   new HashSet<Purchase_History>();
}