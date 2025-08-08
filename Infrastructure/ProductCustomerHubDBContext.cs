using Microsoft.EntityFrameworkCore;
using ProductClientHub.API.Entities;

namespace ProductClientHub.API.Infrastructure;

public class ProductCustomerHubDBContext : DbContext
{
  public DbSet<Customer> Customers { get; set; }
  public DbSet<Product> Products { get; set; }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.UseSqlite("Data Source=E:\\www\\web\\rocketseat\\product-client-hub\\ProductClientHub\\1737062251373-attachment.octet-stream");
  }
}