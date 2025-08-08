using ProductClientHub.API.Infrastructure;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.UseCases.Products.GetAll;

public class GetAllProductsUseCase
{
  public ResponseAllProductsJson Execute()
  {
    var dbContext = new ProductCustomerHubDBContext();
    var products = dbContext.Products.ToList();

    return new ResponseAllProductsJson
    {
      Products = products.Select(product => new ResponseShortProductJson
      {
        Id = product.Id,
        Name = product.Name
      }).ToList()
    };
  }
}