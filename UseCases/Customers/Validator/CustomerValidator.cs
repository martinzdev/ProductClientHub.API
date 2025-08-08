using FluentValidation;
using ProductClientHub.Communication.Requests;

namespace ProductClientHub.API.UseCases.Customers.Validator;

public class CustomerValidator : AbstractValidator<RequestCustomerJson>
{
  public CustomerValidator()
  {
    RuleFor(customer => customer.Name).NotEmpty().WithMessage("Name is required");
    RuleFor(customer => customer.Email).EmailAddress().WithMessage("Email is invalid");
  }
}