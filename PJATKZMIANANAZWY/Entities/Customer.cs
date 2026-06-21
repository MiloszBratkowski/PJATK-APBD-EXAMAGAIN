namespace PJATKZMIANANAZWY.Entities;

public class Customer
{
    public int CustomerId;
    public string FirstName = null!;
    public string LastName = null!;
    public string? PhoneNumber;
    
    public virtual ICollection<Purchase_History> PurchaseHistories { get; set; } =  new HashSet<Purchase_History>();
}