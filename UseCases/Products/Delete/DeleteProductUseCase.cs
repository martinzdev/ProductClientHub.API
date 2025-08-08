using ProductClientHub.API.Infrastructure;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Products.Delete;

public class DeleteProductUseCase
{
  public void Execute(Guid productId)
  {
    var dbContext = new ProductCustomerHubDBContext();
    var product = dbContext.Products.FirstOrDefault(product => product.Id == productId);
    if (product == null)
      throw new NotFoundException("Product not found.");

    dbContext.Products.Remove(product);
    dbContext.SaveChanges();
  }
}