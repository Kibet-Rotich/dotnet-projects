using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

public class OrderApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public OrderApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task StockDecrements()
    {
        // Given
        var response = await _client.GetAsync($"/api/products/{1}");
        var before = await response.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(before);
        var stock_before = before.StockQuantity;
        // When

        var orderItem = new OrderItemRequest(1,2);
        List<OrderItemRequest> orderitems = [orderItem];
        var request = new CreateOrderRequest(1,orderitems);

        var post_response = await _client.PostAsJsonAsync("/api/orders", request);
        var product_response_after = await _client.GetAsync($"/api/products/{1}");
        
    
        // Then

        var product_after = await product_response_after.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(product_after);
        var stock_after = product_after.StockQuantity;
        var post_response_json = await post_response.Content.ReadFromJsonAsync<OrderResponse>();
        
        Assert.NotNull(post_response_json);
        Assert.Equal(stock_before-2, stock_after);
        Assert.Equal(before.Price * 2, post_response_json.TotalAmount);
        Assert.Equal(HttpStatusCode.Created, post_response.StatusCode);

    }
    [Fact]
    public async Task InsufficientStockReturnsConflict()
    {
        // Given
        var current_response = await _client.GetAsync("/api/products/1");
        var product = await current_response.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(product);
        var stock_before = product.StockQuantity;
    
        // When

        var orderItem = new OrderItemRequest(1,stock_before+1);
        var orderitems = new List<OrderItemRequest>(){orderItem};
        var request = new CreateOrderRequest(1,orderitems);

        var order_response = await _client.PostAsJsonAsync("/api/orders/",request);

        // Then

        Assert.Equal(HttpStatusCode.Conflict,order_response.StatusCode);

        var product_response_after = await _client.GetAsync("/api/products/1");
        var product_after = await product_response_after.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(product_after);
        var stock_after = product_after.StockQuantity;
        Assert.Equal(stock_before,stock_after);
    }

    [Fact]
    public void TrueConcurrencyConflict()
    {
        // Given
        
    
        // When
    
        // Then
    }
}