namespace MechanicShop.Domain.WorkOrders.Events;

using MechanicShop.Domain.Common;

public sealed class WorkOrderCompleted : DomainEvent
{
    public Guid WorkOrderId { get; set; }
}