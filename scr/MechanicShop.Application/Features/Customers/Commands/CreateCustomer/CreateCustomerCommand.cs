using MechanicShop.Application.Features.Customers.Commands.Dtos;
using MechanicShop.Domain.Common.Results;
using MediatR;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

/// <summary>
/// Command to create a new customer in the system.
/// </summary> 
public sealed record CreateCustomerCommand(
    string Name,
    string PhoneNumber,
    string Email,
    List<CreateVehicleCommand> Vehicles

    ) : IRequest<Result<CustomerDto>>;

