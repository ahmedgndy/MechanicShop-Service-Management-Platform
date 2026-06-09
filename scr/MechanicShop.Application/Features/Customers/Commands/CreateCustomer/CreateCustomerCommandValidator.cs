using FluentValidation;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;


public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(50);



        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(100);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"^\+?[1-9]\d{1,14}$") // E.164 format
            .WithMessage("Phone number must be in a valid format.");
            
        RuleForEach(x => x.Vehicles).SetValidator(new CreateVehicleCommandValidator());

    }

}