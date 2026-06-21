namespace PJATKZMIANANAZWY.Entities;

public class Program
{
    public int ProgramId{ get; set; }
    public string Name { get; set; } = null!;
    public int DurationMinutes { get; set; }
    public int TemperatureCelsius { get; set; }
    
    public virtual ICollection<Available_Program> AvailablePrograms { get; set; } = new HashSet<Available_Program>();
}