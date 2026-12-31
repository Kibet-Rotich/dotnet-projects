using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

public class CustomApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the real EfProductService registration
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IProductService));
            if (descriptor is not null) services.Remove(descriptor);

            // Swap in an isolated InMemoryProductService for tests
            services.AddSingleton<IProductService, InMemoryProductService>();
        });
    }
}

public class ProductsApiTests : IClassFixture<CustomApiFactory>
{
    private readonly HttpClient _client;

    public ProductsApiTests(CustomApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PostProduct_WithEmptyName_ReturnsBadRequest()
    {
        var invalid = new CreateProductRequest("", 100m, "electronics", 5);

        var response = await _client.PostAsJsonAsync("/api/products", invalid);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostThenGetAndDelete_FullLifecycle_Works()
    {
        // Create
        var request = new CreateProductRequest("Keyboard", 3500m, "electronics", 8);
        var createRes = await _client.PostAsJsonAsync("/api/products", request);
        Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);

        var created = await createRes.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);

        // Read
        var getRes = await _client.GetAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getRes.StatusCode);

        // Delete
        var deleteRes = await _client.DeleteAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteRes.StatusCode);

        // Confirm 404 after delete
        var afterDeleteRes = await _client.GetAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, afterDeleteRes.StatusCode);
    }
}


