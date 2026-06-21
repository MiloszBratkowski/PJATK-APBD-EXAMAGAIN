namespace PJATKZMIANANAZWY.Entities;

public class Washing_Machine
{
    public int Washing_MachineId { get; set; }
    public double MaxWeight { get; set; }
    public string SerialNumber { get; set; } = null!;
    
    public virtual ICollection<Available_Program> AvailablePrograms { get; set; } = new HashSet<Available_Program>();
}