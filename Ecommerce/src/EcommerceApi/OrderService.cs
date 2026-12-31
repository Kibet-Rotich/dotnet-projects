using Microsoft.EntityFrameworkCore;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<OrderResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Orders
            .AsNoTracking()
            .Select(o => new OrderResponse(
                o.Id,
                o.CustomerId,
                o.Customer.FullName,
                o.Status,
                o.TotalAmount,
                o.CreatedAt,
                o.OrderItems.Select(i => new OrderItemResponse(
                    i.ProductId,
                    i.Product.Name,
                    i.Quantity,
                    i.UnitPrice,
                    i.Quantity * i.UnitPrice
                )).ToList()
            ))
            .ToListAsync(ct);
    }

    public async Task<OrderResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _db.Orders
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new OrderResponse(
                o.Id,
                o.CustomerId,
                o.Customer.FullName,
                o.Status,
                o.TotalAmount,
                o.CreatedAt,
                o.OrderItems.Select(i => new OrderItemResponse(
                    i.ProductId,
                    i.Product.Name,
                    i.Quantity,
                    i.UnitPrice,
                    i.Quantity * i.UnitPrice
                )).ToList()
            ))
            .SingleOrDefaultAsync(ct);
    }

    public async Task<OrderServiceResult> CreateAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        if (request.Items.Count == 0)
            return new OrderServiceResult(null, "Order must contain at least one item.", 400);

        if (request.Items.Any(i => i.Quantity <= 0))
            return new OrderServiceResult(null, "Item quantity must be greater than zero.", 400);

        var customerExists = await _db.Customers.AnyAsync(c => c.Id == request.CustomerId, ct);
        if (!customerExists)
            return new OrderServiceResult(null, $"Customer ID {request.CustomerId} does not exist.", 404);

        // Group duplicate product IDs in case client sent the same ProductId twice
        var groupedItems = request.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var productIds = groupedItems.Select(i => i.ProductId).ToList();

        await using var transaction = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var products = await _db.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, ct);

            var orderItems = new List<OrderItem>();
            decimal totalAmount = 0m;

            foreach (var item in groupedItems)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                    return new OrderServiceResult(null, $"Product ID {item.ProductId} does not exist.", 404);

                if (product.StockQuantity < item.Quantity)
                    return new OrderServiceResult(null, $"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}.", 409);

                product.StockQuantity -= item.Quantity;

                var unitPrice = product.Price;
                totalAmount += unitPrice * item.Quantity;

                orderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice
                });
            }

            var order = new Order
            {
                CustomerId = request.CustomerId,
                Status = "Confirmed",
                TotalAmount = totalAmount,
                CreatedAt = DateTime.UtcNow,
                OrderItems = orderItems
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            var created = await GetByIdAsync(order.Id, ct);
            return new OrderServiceResult(created, null, 201);
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(ct);
            return new OrderServiceResult(null, "Stock was modified by another request. Please retry.", 409);
        }
    }

    public async Task<OrderServiceResult> UpdateAsync(int id, UpdateOrderRequest request, CancellationToken ct = default)
    {
        if (request.Items.Count == 0)
            return new OrderServiceResult(null, "Order must contain at least one item.", 400);

        if (request.Items.Any(i => i.Quantity <= 0))
            return new OrderServiceResult(null, "Item quantity must be greater than zero.", 400);

        await using var transaction = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var order = await _db.Orders
                .Include(o => o.OrderItems)
                .SingleOrDefaultAsync(o => o.Id == id, ct);

            if (order is null)
                return new OrderServiceResult(null, $"Order ID {id} does not exist.", 404);

            // Restore stock from existing order items first
            var oldProductIds = order.OrderItems.Select(i => i.ProductId).ToList();
            var newProductIds = request.Items.Select(i => i.ProductId).ToList();
            var allProductIds = oldProductIds.Union(newProductIds).ToList();

            var products = await _db.Products
                .Where(p => allProductIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, ct);

            foreach (var oldItem in order.OrderItems)
            {
                if (products.TryGetValue(oldItem.ProductId, out var oldProduct))
                    oldProduct.StockQuantity += oldItem.Quantity;
            }

            _db.OrderItems.RemoveRange(order.OrderItems);

            var groupedItems = request.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            var newItems = new List<OrderItem>();
            decimal totalAmount = 0m;

            foreach (var item in groupedItems)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                    return new OrderServiceResult(null, $"Product ID {item.ProductId} does not exist.", 404);

                if (product.StockQuantity < item.Quantity)
                    return new OrderServiceResult(null, $"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}.", 409);

                product.StockQuantity -= item.Quantity;
                totalAmount += product.Price * item.Quantity;

                newItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
            }

            order.OrderItems = newItems;
            order.TotalAmount = totalAmount;

            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            var updated = await GetByIdAsync(order.Id, ct);
            return new OrderServiceResult(updated, null, 200);
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(ct);
            return new OrderServiceResult(null, "Stock was modified by another request. Please retry.", 409);
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var order = await _db.Orders.FindAsync([id], ct);
        if (order is null) return false;

        _db.Orders.Remove(order);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}