public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
}

public record CreateProductRequest(string Name, decimal Price, string Category, int StockQuantity);
public record UpdateProductRequest(string Name, decimal Price, string Category, int StockQuantity);