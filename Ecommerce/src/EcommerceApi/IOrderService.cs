public record OrderServiceResult(
    OrderResponse? Order,
    string? Error = null,
    int StatusCode = 200
);

public interface IOrderService
{
    Task<IReadOnlyList<OrderResponse>> GetAllAsync(CancellationToken ct = default);
    Task<OrderResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OrderServiceResult> CreateAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<OrderServiceResult> UpdateAsync(int id, UpdateOrderRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}