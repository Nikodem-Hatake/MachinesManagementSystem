using Microsoft.AspNetCore.SignalR.Client;

namespace MachinesManagementSystem.WebApp.Client.Services;

public class RetryLoopPolicy : IRetryPolicy
{
    private const int RECONNECTION_WAIT_SECONDS = 5;

    public TimeSpan? NextRetryDelay(RetryContext retryContext)
    {
        return TimeSpan.FromSeconds(RECONNECTION_WAIT_SECONDS);
    }
}