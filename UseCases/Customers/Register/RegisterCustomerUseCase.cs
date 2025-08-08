using ProductClientHub.API.Entities;
using ProductClientHub.API.Infrastructure;
using ProductClientHub.API.UseCases.Customers.Validator;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Customers.Register;

public class RegisterCustomerUseCase
{
  public ResponseShortCustomerJson Execute(RequestCustomerJson request)
  {
    Validate(request);

    var dbContext = new ProductCustomerHubDBContext();
    var customer = new Customer
    {
      Name = request.Name,
      Email = request.Email
    };
    dbContext.Customers.Add(customer);
    dbContext.SaveChanges();

    return new ResponseShortCustomerJson
    {
      Id = customer.Id,
      Name = customer.Name
    };
  }

  private void Validate(RequestCustomerJson request)
  {
    var validator = new CustomerValidator();
    var result = validator.Validate(request);
    if (!result.IsValid)
    {
      var errors = result.Errors.Select(failure => failure.ErrorMessage).ToList();
      throw new ErrorOnValidateException(errors);
    }
  }
}