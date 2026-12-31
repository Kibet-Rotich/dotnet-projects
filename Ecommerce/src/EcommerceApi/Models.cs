public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public int StockQuantity { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = [];
}

public record CreateProductRequest(string Name, decimal Price, string Category, int StockQuantity);
public record UpdateProductRequest(string Name, decimal Price, string Category, int StockQuantity);

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public ICollection<Order> Orders { get; set; } = [];
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public string Status { get; set; } = "Pending";
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = [];
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

// Request DTOs
public record OrderItemRequest(int ProductId, int Quantity);
public record CreateOrderRequest(int CustomerId, IReadOnlyList<OrderItemRequest> Items);
public record UpdateOrderRequest(IReadOnlyList<OrderItemRequest> Items);

// Response DTOs (prevents circular JSON & N+1)
public record OrderItemResponse(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);
public record OrderResponse(
    int Id,
    int CustomerId,
    string CustomerName,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemResponse> Items
);