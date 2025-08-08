using Microsoft.EntityFrameworkCore;
using ProductClientHub.API.Infrastructure;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Customers.Delete;

public class DeleteCustomerUseCase
{
  public void Execute(Guid customerId)
  {
    var dbContext = new ProductCustomerHubDBContext();
    var customer = dbContext.Customers.FirstOrDefault(customer => customer.Id == customerId);
    if (customer == null)
      throw new NotFoundException("Customer not found.");

    dbContext.Customers.Remove(customer);
    dbContext.SaveChanges();
  }
}