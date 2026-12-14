namespace MachinesManagementSystem.DataAdder.ServiceContracts;

public interface ISqLiteDatabaseService
{
    Task AddUnsendedRequest(string endpoint, string JSONObject);
    void EnsureDatabaseCreated();
    Task SendUnsendedRequests();
}