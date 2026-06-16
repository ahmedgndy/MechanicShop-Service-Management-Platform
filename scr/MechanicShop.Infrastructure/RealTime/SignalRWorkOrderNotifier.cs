using MechanicShop.Application.Common.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace MechanicShop.Infrastructure.RealTime;

public class SignalRWorkOrderNotifier : IWorkOrderNotifier
{
    private readonly IHubContext<WorkOrderHub> _hubContext;

    public SignalRWorkOrderNotifier(IHubContext<WorkOrderHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyWorkOrdersChangedAsync(CancellationToken ct = default)
    {
        await _hubContext.Clients.All.SendAsync("WorkOrdersChanged", cancellationToken: ct);
    }
}