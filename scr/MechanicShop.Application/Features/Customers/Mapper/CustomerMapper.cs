using MechanicShop.Application.Features.Customers.Commands.Dtos;
using MechanicShop.Domain.Customers;
using MechanicShop.Domain.Customers.Vehicles;

namespace MechanicShop.Application.Features.Customers.Commands.Mapper;



public static class CustomerMapper
{

    public static CustomerDto ToDto(this Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        return new CustomerDto
        {
            CustomerId = customer.Id,
            Name = customer.Name!,
            Email = customer.Email!,
            PhoneNumber = customer.PhoneNumber!,
            Vehicles = customer.Vehicles?.Select(v => v.ToDto()).ToList() ?? []
        };
    }

    public static List<CustomerDto> ToDtos(this IEnumerable<Customer> customers)
    {
        ArgumentNullException.ThrowIfNull(customers);

        return customers.Select(ToDto).ToList() ?? [];
    }

    public static VehicleDto ToDto(this Vehicle entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new VehicleDto(entity.Id, entity.Make!, entity.Model!, entity.Year, entity.LicensePlate!);
    }

    public static List<VehicleDto> ToDtos(this IEnumerable<Vehicle> entities)
    {
        return [.. entities.Select(e => e.ToDto())];
    }
}

