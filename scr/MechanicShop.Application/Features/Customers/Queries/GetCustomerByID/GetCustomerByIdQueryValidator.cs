using System.Data;
using FluentValidation;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomerByID;




public sealed class GetCustomerByIdQueryValidator : AbstractValidator<GetCustomerByIdQuery>
{
    public GetCustomerByIdQueryValidator()
    {
        RuleFor(request => request.CustomerId)
            .NotEmpty()
            .WithErrorCode("Customer_ID_is_required.")
            .WithMessage("CustomerId is required..");
    }
}