using Microsoft.AspNetCore.SignalR;

namespace LogAnalysis.API.Hubs;

public class LogStreamHub : Hub
{
    public async Task JoinSource(string sourceId)
        => await Groups.AddToGroupAsync(Context.ConnectionId, $"source_{sourceId}");

    public async Task LeaveSource(string sourceId)
        => await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"source_{sourceId}");
}
