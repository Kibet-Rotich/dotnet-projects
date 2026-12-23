public class InMemoryProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "poppuy", Price = 200m, Category = "drugs", StockQuantity = 56 },
        new Product { Id = 2, Name = "laptop", Price = 20000m, Category = "electronics", StockQuantity = 41 },
        new Product { Id = 3, Name = "Bread", Price = 65m, Category = "food", StockQuantity = 89 }
    };

    private int _nextId = 4;

    public Task<IReadOnlyList<Product>> GetAllAsync(string? category, decimal? maxPrice, CancellationToken ct = default)
    {
        IEnumerable<Product> query = _products;

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category.Equals(category.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (maxPrice is not null)
        {
            query = query.Where(p => p.Price <= maxPrice);
        }

        return Task.FromResult<IReadOnlyList<Product>>(query.ToList());
    }

    public Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var product = _products.SingleOrDefault(p => p.Id == id);
        return Task.FromResult(product);
    }

    public Task<Product> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        var product = new Product
        {
            Id = _nextId++,
            Name = request.Name,
            Price = request.Price,
            Category = request.Category,
            StockQuantity = request.StockQuantity
        };

        _products.Add(product);
        return Task.FromResult(product);
    }

    public Task<Product?> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default)
    {
        var product = _products.SingleOrDefault(p => p.Id == id);
        if (product is null) return Task.FromResult<Product?>(null);

        product.Name = request.Name;
        product.Category = request.Category;
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;

        return Task.FromResult<Product?>(product);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var product = _products.SingleOrDefault(p => p.Id == id);
        if (product is null) return Task.FromResult(false);

        _products.Remove(product);
        return Task.FromResult(true);
    }
}