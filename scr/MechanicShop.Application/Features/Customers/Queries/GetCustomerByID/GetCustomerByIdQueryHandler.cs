using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Application.Features.Customers.Mapper;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace MechanicShop.Application.Features.Customers.Queries.GetCustomerByID;

public class GetCustomerByIdQueryHandler(IAppDbContext context, ILogger<GetCustomerByIdQuery> logger) : IRequestHandler<GetCustomerByIdQuery, Result<CustomerDto>>
{
    private readonly IAppDbContext _context = context;

    public ILogger<GetCustomerByIdQuery> _Logger { get; } = logger;

    public async Task<Result<CustomerDto>> Handle(GetCustomerByIdQuery query, CancellationToken ct)
    {
        var customer = await _context.Customers.AsNoTracking().Include(c => c.Vehicles).FirstOrDefaultAsync(c => c.Id == query.CustomerId, ct);


        if (customer is null)
        {

            _Logger.LogWarning("Customer with id {CustomerId} was not found", query.CustomerId);

            return Error.NotFound(

                 code: "Customer_NotFound",
                description: $"Customer with id '{query.CustomerId}' was not found");


        }

        return customer.ToDto();
    }
}