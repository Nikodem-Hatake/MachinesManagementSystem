using MachinesManagementSystem.Shared.HubClients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MachinesManagementSystem.Core.Hubs;

[Authorize]
public class LatestAggregatedMachineDatasHub : Hub<ILatestAggregatedMachineDatasHubClient>
{

}