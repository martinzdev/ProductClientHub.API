using ProductClientHub.API.Infrastructure;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Customers.Get;

public class GetCustomerUseCase
{
  public ResponseShortCustomerJson Execute(Guid customerId)
  {
    var dbContext = new ProductCustomerHubDBContext();
    var customer = dbContext.Customers.FirstOrDefault(customer => customer.Id == customerId);
    if (customer == null)
      throw new NotFoundException("Customer not found.");

    return new ResponseShortCustomerJson
    {
      Id = customer.Id,
      Name = customer.Name,
    };
  }
}