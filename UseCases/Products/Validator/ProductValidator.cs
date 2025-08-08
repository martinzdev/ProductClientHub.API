using FluentValidation;
using ProductClientHub.Communication.Requests;

namespace ProductClientHub.API.UseCases.Products.Validator;

public class ProductValidator : AbstractValidator<RequestProductJson>
{
  public ProductValidator()
  {
    RuleFor(customer => customer.Name).NotEmpty().WithMessage("Name is required");
    RuleFor(customer => customer.Brand).NotEmpty().WithMessage("Brand is required");
    RuleFor(customer => customer.Price).GreaterThan(0).WithMessage("Price must be greater than 0");
  }
}