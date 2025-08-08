using ProductClientHub.API.Entities;
using ProductClientHub.API.Infrastructure;
using ProductClientHub.API.UseCases.Customers.Validator;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Customers.Register;

public class UpdateCustomerUseCase
{
  public void Execute(Guid customerId, RequestCustomerJson request)
  {
    Validate(request);

    var dbContext = new ProductCustomerHubDBContext();
    var customer = dbContext.Customers.FirstOrDefault(customer => customer.Id == customerId);
    if (customer == null)
      throw new NotFoundException("Customer not found.");
    
    customer.Name = request.Name;
    customer.Email = request.Email;

    dbContext.Customers.Update(customer);
    dbContext.SaveChanges();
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