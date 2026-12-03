using Microsoft.AspNetCore.Hosting;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ProductCatalog.Api.Data;
using ProductCatalog.Api.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
namespace ProductCatalog.Tests;

public class ProductUnitTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProductUnitTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
  {
      // Supprimer la configuration SQL Server de l'API
      services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
      services.RemoveAll<DbContextOptions<AppDbContext>>();
      services.RemoveAll<AppDbContext>();

      // Utiliser uniquement la base InMemory pour les tests
      services.AddDbContext<AppDbContext>(options =>
          options.UseInMemoryDatabase("ProductTestDb"));
  });
        });
    }

    [Fact]
    public async Task GetAllProducts_ReturnsSuccessStatusCode()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/get-all-products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_ReturnsCreatedStatusCode()
    {
        var client = _factory.CreateClient();

        var product = new Product
        {
            Name = "Test Product",
            Price = 99.99m
        };

        var response = await client.PostAsJsonAsync(
            "/api/create-product", product);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
