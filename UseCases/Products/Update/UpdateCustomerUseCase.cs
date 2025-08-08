using ProductClientHub.API.Infrastructure;
using ProductClientHub.API.UseCases.Products.Validator;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Products.Register;

public class UpdateProductUseCase
{
  public void Execute(Guid productId, RequestProductJson request)
  {
    Validate(request);

    var dbContext = new ProductCustomerHubDBContext();
    var product = dbContext.Products.FirstOrDefault(product => product.Id == productId);
    if (product == null)
      throw new NotFoundException("Product not found.");
    
    product.Name = request.Name;
    product.Brand = request.Brand;
    product.Price = request.Price;

    dbContext.Products.Update(product);
    dbContext.SaveChanges();
  }

  private void Validate(RequestProductJson request)
  {
    var validator = new ProductValidator();
    var result = validator.Validate(request);
    if (!result.IsValid)
    {
      var errors = result.Errors.Select(failure => failure.ErrorMessage).ToList();
      throw new ErrorOnValidateException(errors);
    }
  }
}