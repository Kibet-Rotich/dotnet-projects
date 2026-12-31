using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _service;

    public OrderController(IOrderService service)
    {
        _service = service;
    }

    [HttpGet(Name = "GetOrders")]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetOrders(CancellationToken ct = default)
    {
        return Ok(await _service.GetAllAsync(ct));
    }

    [HttpGet("{id:int}", Name = "GetOrderById")]
    public async Task<ActionResult<OrderResponse>> GetOrderById(int id, CancellationToken ct = default)
    {
        var order = await _service.GetByIdAsync(id, ct);
        if (order is null)
            return NotFound(new { error = $"Order ID {id} does not exist." });

        return Ok(order);
    }

    [HttpPost(Name = "CreateOrder")]
    public async Task<ActionResult<OrderResponse>> CreateOrder(CreateOrderRequest request, CancellationToken ct = default)
    {
        var result = await _service.CreateAsync(request, ct);
        if (result.Order is null)
            return StatusCode(result.StatusCode, new { error = result.Error });

        return CreatedAtAction(nameof(GetOrderById), new { id = result.Order.Id }, result.Order);
    }

    [HttpPut("{id:int}", Name = "UpdateOrder")]
    public async Task<ActionResult<OrderResponse>> UpdateOrder(int id, UpdateOrderRequest request, CancellationToken ct = default)
    {
        var result = await _service.UpdateAsync(id, request, ct);
        if (result.Order is null)
            return StatusCode(result.StatusCode, new { error = result.Error });

        return Ok(result.Order);
    }

    [HttpDelete("{id:int}", Name = "DeleteOrder")]
    public async Task<ActionResult> DeleteOrder(int id, CancellationToken ct = default)
    {
        return await _service.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }
}