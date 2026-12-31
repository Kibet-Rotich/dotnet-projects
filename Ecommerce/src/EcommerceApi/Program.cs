
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IProductService, EfProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy => policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod());
} );

builder.Services.AddControllers();



var app = builder.Build();

app.UseExceptionHandler();

app.Use(async (context, next) =>
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    await next(); // Calls the rest of the pipeline / endpoint
    sw.Stop();
    Console.WriteLine($"{context.Request.Method} {context.Request.Path} -> {context.Response.StatusCode} ({sw.ElapsedMilliseconds} ms)");
});

app.UseCors("AllowFrontend");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}


app.MapControllers();





// app.MapGet("/", () => "Hello World!");

// app.MapGet("/api/health",()=> Results.Ok(new {Status = "Healthy", Timestamp = DateTime.UtcNow}));

// app.MapGet("/api/products", async (IProductService service, string? category, decimal? maxPrice, CancellationToken ct) =>
// {
//     var result = await service.GetAllAsync(category, maxPrice, ct);

//     return Results.Ok(new {data = result});
// });


// app.MapGet("/api/products/{id:int}", async (IProductService service, int id, CancellationToken ct) =>
// {
//     var product = await service.GetByIdAsync(id, ct);
//     return product is not null ? Results.Ok(new {data = product}) : Results.NotFound();
// });

// app.MapPost("/api/products", async (IProductService service, CreateProductRequest request, CancellationToken ct) =>
// {
//     if(string.IsNullOrWhiteSpace(request.Name)) return Results.BadRequest(new{error = "Product name is empty"}); 
//     if( request.Price <= 0) return Results.BadRequest(new {error = "product price cannot be less than or equal to 0"});
//     if( request.StockQuantity <0 )return Results.BadRequest(new { error = " Stock quantity is less than 0"});

//     Product newProduct = await service.CreateAsync(request, ct);
   

//     return Results.Created($"/api/products/{newProduct.Id}", newProduct);

// });

// app.MapPut("/api/products/{id:int}",async (IProductService service, int id, UpdateProductRequest request, CancellationToken ct) =>
// {

//     if(string.IsNullOrWhiteSpace(request.Name)) return Results.BadRequest(new{error = "Product name is empty"}); 
//     if( request.Price <= 0) return Results.BadRequest(new {error = "product price cannot be less than or equal to 0"});
//     if( request.StockQuantity <0 )return Results.BadRequest(new { error = " Stock quantity is less than 0"});


//     Product? product = await service.UpdateAsync(id, request,ct);
//     return product is not null ? Results.Ok( new{ data = product, message = $"Product id: {id} has been successfully updated"}) : Results.NotFound();

// } );


// app.MapDelete("/api/products/{id:int}", async (IProductService service, int id, CancellationToken ct) =>
// {
//     return await service.DeleteAsync(id,ct) ? Results.NoContent() : Results.NotFound();
// });



app.Run();


public partial class Program{};
