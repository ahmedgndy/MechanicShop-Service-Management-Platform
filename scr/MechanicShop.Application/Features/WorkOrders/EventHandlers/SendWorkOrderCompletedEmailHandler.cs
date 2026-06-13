using MechanicShop.Domain.WorkOrders.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public sealed class SendWorkOrderCompletedEmailHandler(INotificationService notificationService, IAppDbContext context, ILogger<SendWorkOrderCompletedEmailHandler> logger) : INotificationHandler<WorkOrderCompleted>
{
    private readonly INotificationService _notificationService = notificationService;
    private readonly ILogger<SendWorkOrderCompletedEmailHandler> _logger = logger;

    private readonly IAppDbContext _context = context;

    public async Task Handle(WorkOrderCompleted notification, CancellationToken cancellationToken)
    {
        var workOrder = await _context.WorkOrders
                        .Include(w => w.Vehicle!).ThenInclude(v => v.Customer)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(w => w.Id == notification.WorkOrderId, cancellationToken);

        if (workOrder is null)
        {
            _logger.LogError("WorkOrder with Id '{WorkOrderId}' does not exist.", notification.WorkOrderId);
            return;
        }

        await _notificationService.SendEmailAsync(workOrder.Vehicle?.Customer?.Email!, cancellationToken);
        await _notificationService.SendSmsAsync(workOrder.Vehicle?.Customer?.PhoneNumber!, cancellationToken);
    }
}