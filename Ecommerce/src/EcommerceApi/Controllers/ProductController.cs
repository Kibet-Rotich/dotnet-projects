



using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{

    private readonly IProductService service;
    public ProductController(IProductService serviceDI)
    {
        service = serviceDI;
    }


    [HttpGet("/api/health", Name =("health"))]
    public ActionResult Health() => Ok(new {Status = "Healthy", Timestamp = DateTime.UtcNow});


    [HttpGet(Name = "Get")]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetProducts(string? category, decimal? maxPrice, CancellationToken ct = default) => Ok(await service.GetAllAsync(category, maxPrice, ct)) ;

    [HttpGet("{id:int}", Name = "GetById")]
    public async Task<ActionResult<Product>> GetProductById(int id, CancellationToken ct = default)
    {
        var product = await service.GetByIdAsync(id, ct);

        if(product == null) return NotFound(new { error = $"Product ID {id} does not exist"});

        return Ok(product);
    }

    [HttpPost(Name = "CreateProduct")]
    public async Task<ActionResult<Product>> CreateProduct(CreateProductRequest product, CancellationToken ct = default)
    {

        if(string.IsNullOrWhiteSpace(product.Name ))  return BadRequest(  new { error = "Product name is empty"});
        if(product.Price <= 0) return BadRequest( new{ error = "Price cannot be less than or equal to zero"});

        if(product.StockQuantity <0 ) return BadRequest( new{error = "Stock quantity cannot be less than zero"});

        var newProduct = await service.CreateAsync(product, ct);

        return CreatedAtAction(nameof(GetProductById), new {id = newProduct.Id}, newProduct); 




    }
    [HttpPut("{id:int}" , Name = "UpdateProduct")]
    public async Task<ActionResult<Product?>> UpdateProduct(UpdateProductRequest request, int id, CancellationToken ct = default)
    {
        if(string.IsNullOrWhiteSpace(request.Name)) return BadRequest(new{error = "Product name is empty"}); 
        if( request.Price <= 0) return BadRequest(new {error = "product price cannot be less than or equal to 0"});
        if( request.StockQuantity <0 )return BadRequest(new { error = " Stock quantity is less than 0"});


        Product? product = await service.UpdateAsync(id, request,ct);
        return product is not null ? Ok( new{ data = product, message = $"Product id: {id} has been successfully updated"}) : NotFound();

    }

    [HttpDelete("{id:int}", Name ="DeleteProduct")]
    public async Task<ActionResult> DeleteProduct(int id, CancellationToken ct = default)
    {
        return await service.DeleteAsync(id,ct) ? NoContent() : NotFound();
    }
}