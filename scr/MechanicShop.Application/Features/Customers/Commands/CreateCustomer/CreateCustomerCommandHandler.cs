

using System.Security.Principal;
using MechanicShop.Application.Features.Customers.Commands.CreateCustomer;
using MechanicShop.Application.Features.Customers.Commands.Dtos;
using MechanicShop.Application.Features.Customers.Commands.Mapper;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Customers;
using MechanicShop.Domain.Customers.Vehicles;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

public sealed class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Result<CustomerDto>>
{
    private readonly IAppDbContext _context;

    private readonly HybridCache _cache;

    private readonly ILogger<CreateCustomerCommandHandler> _logger;

    public CreateCustomerCommandHandler(IAppDbContext context, HybridCache cache, ILogger<CreateCustomerCommandHandler> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }

    public async Task<Result<CustomerDto>> Handle(CreateCustomerCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim().ToLower();

        var existingCustomer = await _context.Customers.AnyAsync(c => c.Email!.ToLower() == email, ct);

        if (existingCustomer)
        {
            _logger.LogWarning("Attempt to create a customer with an existing email: {Email}", email);
            return CustomerErrors.CustomerExists;

        }

        List<Vehicle> vehicles = [];

        foreach (var v in command.Vehicles)
        {
            var vehicleResult = Vehicle.Create(Guid.NewGuid(), v.Make, v.Model, v.Year, v.LicensePlate);

            if (vehicleResult.IsError)
            {
                return vehicleResult.Errors;
            }

            vehicles.Add(vehicleResult.Value);

        }

        var createCustomerResult = Customer.Create(
       Guid.NewGuid(),
       command.Name.Trim(),
       command.PhoneNumber.Trim(),
       command.Email.Trim(),
       vehicles);

        if (createCustomerResult.IsError)
        {
            return createCustomerResult.Errors;
        }

        _context.Customers.Add(createCustomerResult.Value);
        await _context.SaveChangesAsync(ct);
        await _cache.RemoveByTagAsync("customer", ct);
        var customer = createCustomerResult.Value;

        _logger.LogInformation("Customer created successfully. Id: {CustomerId}", createCustomerResult.Value.Id);

        return customer.ToDto();

    }
}