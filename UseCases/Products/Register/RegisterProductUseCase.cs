using ProductClientHub.API.Entities;
using ProductClientHub.API.Infrastructure;
using ProductClientHub.API.UseCases.Products.Validator;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Products.Register;

public class RegisterProductUseCase
{
  public ResponseShortProductJson Execute(Guid customerId, RequestProductJson request)
  {
    var dbContext = new ProductCustomerHubDBContext();
    
    Validate(dbContext, customerId, request);
    
    var product = new Product
    {
      Brand = request.Brand,
      CustomerId = customerId,
      Name = request.Name,
      Price = request.Price
    };
    dbContext.Products.Add(product);
    dbContext.SaveChanges();

    return new ResponseShortProductJson
    {
      Id = product.Id,
      Name = product.Name,
      Brand = product.Brand,
      Price = product.Price
    };
  }

  private void Validate(ProductCustomerHubDBContext dbContext, Guid customerId, RequestProductJson request)
  {
    var customerExists = dbContext.Customers.Any(customer => customer.Id == customerId);
    if (!customerExists)
      throw new NotFoundException("Customer not found");
    
    var validator = new ProductValidator();
    var result = validator.Validate(request);
    if (!result.IsValid)
    {
      var errors = result.Errors.Select(failure => failure.ErrorMessage).ToList();
      throw new ErrorOnValidateException(errors);
    }
  }
}