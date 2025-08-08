using ProductClientHub.API.Infrastructure;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.UseCases.Customers.GetAll;

public class GetAllCustomersUseCase
{
  public ResponseAllCustomersJson Execute()
  {
    var dbContext = new ProductCustomerHubDBContext();
    var customers = dbContext.Customers.ToList();

    return new ResponseAllCustomersJson
    {
      Customers = customers.Select(customer => new ResponseShortCustomerJson
      {
        Id = customer.Id,
        Name = customer.Name
      }).ToList()
    };
  }
}