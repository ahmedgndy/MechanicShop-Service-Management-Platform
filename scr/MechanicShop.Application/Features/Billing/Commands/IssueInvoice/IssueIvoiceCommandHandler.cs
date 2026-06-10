using System.Reflection.Metadata.Ecma335;
using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Features.Billing.Dtos;
using MechanicShop.Domain.Common.Constants;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.WorkOrders.Billing;
using MechanicShop.Domain.WorkOrders.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.Billing.Commands.IssueInvoice;


public class IssueInvoiceCommandHandler(ILogger<IssueInvoiceCommandHandler> logger, IAppDbContext context, HybridCache hybridCache, TimeProvider dateTime) : IRequestHandler<IssueInvoiceCommand, Result<InvoiceDto>>
{
    private readonly ILogger<IssueInvoiceCommandHandler> _logger = logger;
    private readonly HybridCache _hybridCache = hybridCache;

    public IAppDbContext _context { get; } = context;
    public TimeProvider _datetime { get; } = dateTime;

    public async Task<Result<InvoiceDto>> Handle(IssueInvoiceCommand request, CancellationToken cancellationToken)
    {
        var workOrder = await _context.WorkOrders
                        .Include(w => w.Vehicle!)
                             .ThenInclude(v => v.Customer)
                        .Include(W => W.RepairTasks).ThenInclude(rt => rt.Parts)
                        .FirstOrDefaultAsync(w => w.Id == request.WorkOrderID, cancellationToken);
        if (workOrder is null)
        {

            _logger.LogWarning("Attempt to issue invoice for non-existing work order with ID: {WorkOrderID}", request.WorkOrderID);
            return ApplicationErrors.WorkOrderNotFound;
        }


        if (workOrder.State != WorkOrderState.Completed)
        {
            _logger.LogWarning("Attempt to issue invoice for work order with ID: {WorkOrderID} that is not completed", request.WorkOrderID);
            return ApplicationErrors.WorkOrderMustBeCompletedForInvoicing;
        }

        //CREATE INVOICE TO SAVE IT IN THE DATABASE

        Guid invoiceId = Guid.NewGuid();

        var lineItems = new List<InvoiceLineItem>();
        var lineNumber = 1;

        foreach (var (task, taskIndex) in workOrder.RepairTasks.Select((value, index) => (value, index + 1)))
        {
            var partsSummary = task.Parts.Any()
            ? String.Join(Environment.NewLine, task.Parts.Select(p => $".     • {p.Name} (x{p.Quantity}) - {p.Cost:C} each")) : "No parts used";

            var lineDescription =
                   $"{taskIndex}: {task.Name}{Environment.NewLine}" +
                   $"  Labor = {task.LaborCost:C}{Environment.NewLine}" +
                   $"  Parts:{Environment.NewLine}{partsSummary}";

            var totalPartsCost = task.Parts.Sum(p => p.Cost * p.Quantity);
            var totalTaskCost = task.LaborCost + totalPartsCost;

            var lineItemResult = InvoiceLineItem.Create(
                      invoiceId: invoiceId,
                      lineNumber: lineNumber++,
                      description: lineDescription,
                      quantity: 1,
                      unitPrice: totalTaskCost);
            if (lineItemResult.IsError)
            {
                return lineItemResult.Errors;
            }
            lineItems.Add(lineItemResult.Value);
        }

        var subtotal = lineItems.Sum(li => li.Quantity * li.UnitPrice);
        var taxAmount = subtotal * MechanicShopConstants.TaxRate;
        var discountAmount = workOrder.Discount ?? 0m;


        var createInvoiceResult = Invoice.Create(
                 id: invoiceId,
                 workOrderId: workOrder.Id,
                 items: lineItems,
                 discountAmount: discountAmount,
                 taxAmount: taxAmount,
                 datetime: _datetime);

        if (createInvoiceResult.IsError)
        {
            _logger.LogWarning("Invoice creation failed for WorkOrderId: {WorkOrderId}. Errors: {@Errors}", request.WorkOrderID, createInvoiceResult.Errors);
            return createInvoiceResult.Errors;
        }

        var invoice = createInvoiceResult.Value;
        await _context.Invoices.AddAsync(invoice, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await _hybridCache.RemoveByTagAsync("invoice", cancellationToken);
        _logger.LogInformation("Invoice {InvoiceId} issued for WorkOrder {WorkOrderId}.", invoice.Id, workOrder.Id);

        return invoice.ToDto();


    }

}



