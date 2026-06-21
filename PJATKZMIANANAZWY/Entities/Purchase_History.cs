namespace PJATKZMIANANAZWY.Entities;

public class Purchase_History
{
    public int AvailableProgramId;
    public int CustomerId;
    public DateTime PurchaseDate;
    public int Rating;

    public virtual Customer Customer { get; set; } = null!;
    public virtual Available_Program AvailableProgram { get; set; } = null!;
}