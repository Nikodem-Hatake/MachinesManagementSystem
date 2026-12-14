using MachinesManagementSystem.DataAdder.Enums;

namespace MachinesManagementSystem.DataAdder.SqLite;

public class UnsendedRequest
{
    public Endpoint Endpoint { get; set; }
    public Guid Id { get; set; }
    public string JSONObject { get;set; }
}