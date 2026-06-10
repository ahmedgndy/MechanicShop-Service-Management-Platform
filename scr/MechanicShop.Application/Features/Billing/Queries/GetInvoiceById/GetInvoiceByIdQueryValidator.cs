


using FluentValidation;

namespace MechanicShop.Application.Features.Billing.Queries.GetInvoiceById;

public sealed class GetCustomerByIdQueryValidator : AbstractValidator<GetInvoiceByIdQuery>
{
    public GetCustomerByIdQueryValidator()
    {
        RuleFor(request => request.InvoiceId)
            .NotEmpty()
            .WithErrorCode("InvoiceId_Is_Required")
            .WithMessage("InvoiceId is required.");
    }
}