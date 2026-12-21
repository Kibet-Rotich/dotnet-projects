public record ProductInfo(int ProductId, string Name, string Category);

public record StockStatus(int ProductId, int AvailableUnits);

public record SupplierQuote(int ProductId, decimal UnitCost);

public record ProductDashboardDto(int ProductId, string Name, string Category, int AvailableUnits, decimal UnitCost, bool IsAvailable);


public class CatalogAggregatorService
{
    public async Task<ProductInfo> GetProductInfoAsync(int productId, CancellationToken ct = default)
    {
        if(productId<=0) throw new ArgumentOutOfRangeException(nameof(productId), "invalid product id");
        await Task.Delay(200, ct);

        return new ProductInfo(productId, $"Product-{productId}", "Electronics");

    }

    public async Task<StockStatus> GetStockStatusAsync(int productId, CancellationToken ct = default)
    {
        await Task.Delay(300, ct);

        return new  StockStatus(productId, productId%2==0? 15:0);
    }

    public async Task<SupplierQuote> GetSupplierQuoteAsync(int productId, CancellationToken ct = default)
    {
        await Task.Delay(300, ct);

        return new SupplierQuote(productId, productId*100m);

    }

    public async Task<ProductDashboardDto> BuildProductDashboardAsync(int productId, CancellationToken ct = default)
    {
        var infotask = GetProductInfoAsync(productId, ct);
        var stocktask = GetStockStatusAsync(productId, ct);
        var SupplierQuote = GetSupplierQuoteAsync(productId, ct);


        await Task.WhenAll(infotask, stocktask, SupplierQuote);
        
        return new ProductDashboardDto(productId, infotask.Result.Name, infotask.Result.Category, stocktask.Result.AvailableUnits, SupplierQuote.Result.UnitCost, stocktask.Result.AvailableUnits>0? true:false );



    }

    public async Task<IReadOnlyList<ProductDashboardDto>> BuildBatchDashboardsAsync(IEnumerable<int> productIds, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(productIds);

        var tasklist = new List<Task<ProductDashboardDto>>();
        foreach(var id in productIds)
        {
            var task = BuildProductDashboardAsync(id, ct);
            tasklist.Add(task);
        }

        return await Task.WhenAll(tasklist);

       

    }
}