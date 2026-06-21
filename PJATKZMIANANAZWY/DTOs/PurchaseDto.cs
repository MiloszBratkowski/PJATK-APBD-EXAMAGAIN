namespace PJATKZMIANANAZWY.DTOs;

public class PurchaseDto
{
    public DateTime PurchaseDate { get; set; }
    public int Rating { get; set; }
    public double Price { get; set; }
    
    public WashingMachineDto WashingMachine { get; set; }
    public ProgramDto Program { get; set; }
    
}