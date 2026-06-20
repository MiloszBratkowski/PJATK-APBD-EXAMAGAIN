namespace Caas1.Entities;

public class Washing_Machine
{
    public int Washing_MachineId;
    public double MaxWeight;
    public string SerialNumber = null!;
    
    public virtual ICollection<Available_Program> AvailablePrograms { get; set; } = new HashSet<Available_Program>();
}