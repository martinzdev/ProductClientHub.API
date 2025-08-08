using ProductClientHub.API.Infrastructure;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Products.Get;

public class GetProductUseCase
{
  public ResponseShortProductJson Execute(Guid productId)
  {
    var dbContext = new ProductCustomerHubDBContext();
    var product = dbContext.Products.FirstOrDefault(product => product.Id == productId);
    if (product == null)
      throw new NotFoundException("Product not found.");

    return new ResponseShortProductJson
    {
      Id = product.Id,
      Name = product.Name,
      Brand = product.Brand,
      Price = product.Price,
    };
  }
}