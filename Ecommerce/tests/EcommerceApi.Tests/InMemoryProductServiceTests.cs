namespace EcommerceApi.Tests;

public class InMemoryProductServiceTests
{
    [Fact]
    public async Task CreateAsync_ValidRequest_AssignsIdAndPersists()
    {
        // Arrange
        var service = new InMemoryProductService();
        var request = new CreateProductRequest("Mouse", 1500m, "electronics", 10);

        // Act
        var created = await service.CreateAsync(request);
        var fetched = await service.GetByIdAsync(created.Id);

        // Assert
        Assert.True(created.Id > 0);
        Assert.NotNull(fetched);
        Assert.Equal("Mouse", fetched.Name);
        Assert.Equal(1500m, fetched.Price);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        // Arrange
        var service = new InMemoryProductService();

        // Act
        var result = await service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData("electronics", 20000, 1)]
    [InlineData("ELECTRONICS", 20000, 1)]
    [InlineData("electronics", 500, 0)]
    public async Task GetAllAsync_FiltersByCategoryAndMaxPrice(string category, decimal maxPrice, int expectedCount)
    {
        // Arrange
        var service = new InMemoryProductService();

        // Act
        var results = await service.GetAllAsync(category, maxPrice);

        // Assert
        Assert.Equal(expectedCount, results.Count);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductExists_UpdatesFieldsAndReturnsUpdatedProduct()
    {
        // Given

        var service = new InMemoryProductService();
        var product = new CreateProductRequest("samsung", 51000m, "mobile", 65);
        var created = await service.CreateAsync(product);

        var id = created.Id;
        var newproduct = new UpdateProductRequest("Samsung s24+", 65000m, "mobile", 65);
    
        // When

        

        var updated = await service.UpdateAsync(id, newproduct);

        var currentproduct = await service.GetByIdAsync(id);


    
        // Then
        Assert.NotNull(updated);
        Assert.NotNull(currentproduct);

        Assert.Equal(newproduct.Name, updated.Name);
        Assert.Equal(newproduct.Price, updated.Price);
        Assert.Equal(newproduct.Category, updated.Category);
        Assert.Equal(newproduct.StockQuantity, updated.StockQuantity);

        Assert.Equal(newproduct.Name, currentproduct.Name);
        Assert.Equal(newproduct.Price, currentproduct.Price);
        Assert.Equal(newproduct.Category, currentproduct.Category);
        Assert.Equal(newproduct.StockQuantity, currentproduct.StockQuantity);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductMissing_ReturnsNull()
    {
        // Given
        var service = new InMemoryProductService();
        var newproduct = new UpdateProductRequest("Samsung s24+", 65000m, "mobile", 65);
    
        // When

        var updated  = await service.UpdateAsync(999, newproduct);

    
        // Then
        Assert.Null(updated);
    }


    [Fact]
    public async Task DeleteAsync_WhenProductExists_RemovesProductAndReturnsTrue()
    {
        // Given

        var service = new InMemoryProductService();
        var product = new CreateProductRequest("samsung", 51000m, "mobile", 65);
        var created = await service.CreateAsync(product);

        var id = created.Id;
    
        // When

        var deleted = await service.DeleteAsync(id);
        var delproduct = await service.GetByIdAsync(id);
    
        // Then

        Assert.True(deleted);
        Assert.Null(delproduct);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductMissing_ReturnsFalse()
    {
        // Given
        var service = new InMemoryProductService();
    
        // When

        var deleted = await service.DeleteAsync(999);
    
        // Then
        Assert.False(deleted);
    }

    [Fact]
    public async Task GetAllAsync_WithNoFilters_ReturnsAllSeededProducts()
    {
        // Given

        var service = new InMemoryProductService();
    
        // When

        var products = await service.GetAllAsync(null, null);

    
        // Then
        Assert.Equal(3, products.Count);
    }
}
