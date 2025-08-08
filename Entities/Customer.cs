namespace ProductClientHub.API.Entities;

public class Customer : EntityBase
{
  public string Name { get; set; } = string.Empty;
  public string Email { get; set; } =  string.Empty;
}