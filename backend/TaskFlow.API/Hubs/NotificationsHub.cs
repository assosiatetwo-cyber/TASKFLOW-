using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TaskFlow.API.Hubs;

[Authorize]
public sealed class NotificationsHub : Hub
{
    public Task JoinOrganization(string organizationId)
    {
        return Groups.AddToGroupAsync(Context.ConnectionId, $"organization:{organizationId}");
    }

    public Task LeaveOrganization(string organizationId)
    {
        return Groups.RemoveFromGroupAsync(Context.ConnectionId, $"organization:{organizationId}");
    }
}
