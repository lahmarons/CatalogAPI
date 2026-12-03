using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Json;
using ProductCatalog.Api.Models;

namespace ProductCatalog.Tests;

public class ProductIntegrationTests
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProductIntegrationTests()
    {
        var connectionString =
            Environment.GetEnvironmentVariable("TEST_SQL_CONNECTION");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "La variable TEST_SQL_CONNECTION n'est pas définie.");
        }

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((context, config) =>
                {
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["ConnectionStrings:CatalogDbConnection"] =
                                connectionString
                        });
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
            Name = "Integration Test",
            Price = 49.99m
        };

        var response = await client.PostAsJsonAsync(
            "/api/create-product", product);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}