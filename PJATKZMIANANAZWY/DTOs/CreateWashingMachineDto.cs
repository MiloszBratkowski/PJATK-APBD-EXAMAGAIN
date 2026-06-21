namespace PJATKZMIANANAZWY.DTOs;

public class CreateWashingMachineDto
{
    public InsertWashingMachineDto WashingMachine { get; set; } = null!;
    public List<InsertProgramDto> AvailablePrograms { get; set; } = new List<InsertProgramDto>();
}