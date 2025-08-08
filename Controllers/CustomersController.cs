using Microsoft.AspNetCore.Mvc;
using ProductClientHub.API.UseCases.Customers.Delete;
using ProductClientHub.API.UseCases.Customers.Get;
using ProductClientHub.API.UseCases.Customers.GetAll;
using ProductClientHub.API.UseCases.Customers.Register;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class CustomersController : ControllerBase
  {
    [HttpPost]
    [ProducesResponseType(typeof(ResponseShortCustomerJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status400BadRequest)]
    public IActionResult Register([FromBody] RequestCustomerJson request)
    {
      var useCase = new RegisterCustomerUseCase();
      var result = useCase.Execute(request);
      return Created(string.Empty, result);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    public IActionResult Update([FromRoute] Guid id, [FromBody] RequestCustomerJson request)
    {
      var useCase = new UpdateCustomerUseCase();
      useCase.Execute(id, request);
      return NoContent();
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResponseAllCustomersJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult GetAll()
    {
      var useCase = new GetAllCustomersUseCase();
      var result = useCase.Execute();
      if (result.Customers.Count == 0) return NoContent();
      return Ok(result);
    }

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseShortCustomerJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    public IActionResult GetById([FromRoute] Guid id)
    {
      var useCase = new GetCustomerUseCase();
      var result = useCase.Execute(id);
      return Ok(result);
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    public IActionResult Delete(Guid id)
    {
      var useCase = new DeleteCustomerUseCase();
      useCase.Execute(id);
      return NoContent();
    }
  }
}