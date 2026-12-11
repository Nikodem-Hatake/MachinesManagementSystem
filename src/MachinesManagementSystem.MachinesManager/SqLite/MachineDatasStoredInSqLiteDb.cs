using MachinesManagementSystem.Shared.DTO.MachineDatas;

namespace MachinesManagementSystem.MachinesManager.SqLite;

public class MachineDatasStoredInSqLiteDb
{
    public Guid Id { get; set; }
    public string MachineDataJSON { get; set; }
}