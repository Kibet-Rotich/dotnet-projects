// // public class Container<T>
// // {
// //     public T Value { get; set;}
// // }



// // public class Box<T>
// // {
// //     public T Content{get; set;}
// //     public void DisplayContent()
// //     {
// //         Console.WriteLine(Content);
// //     }
// // }


// // public class Repository<T> where T : class
// // {
// //     private readonly List<T> values = new();

// //     public void Add(T value)
// //     {
// //         values.Add(value);
// //     }

// //     public IReadOnlyList<T> GetAll()
// //     {
// //         return values.AsReadOnly();
// //     }
// // }

// public record Product(int Id, string Name, decimal Price, string Category, int StockQuantity);

// public record CartItem (Product Product, int Quantity);


// public class ShoppingCart
// {
//     private readonly Dictionary<int, CartItem> _items =  new();

//     public void AddItem(Product? product, int quantity)
//     {
//         ArgumentNullException.ThrowIfNull(product);

//         if (quantity <= 0)
//         {
//             throw new ArgumentOutOfRangeException(nameof(quantity)," Quantity must be greater than zero");

//         }

//         if(product.Price< 0)
//         {
//             throw new ArgumentException("Price cannot be less than 0");
//         }

//         if(quantity > product.StockQuantity)
//         {
//             throw new InvalidOperationException($"Available stock is less than quantity requested. Aval Stock {product.StockQuantity}, requested {quantity}");
//         }
//         CartItem item = new CartItem(product,quantity);
//         _items.Add(product.Id,item);
//     }

//     public void AddItems(IEnumerable<Product>? products)
//     {
//         ArgumentNullException.ThrowIfNull(products);

//         foreach(var product in products)
//         {
//                     if(product.Price< 0)
//                     {
//                         throw new ArgumentException($"Price cannot be less than 0, Triggered by product ID {product.Id}");
//                     }

//                     if( product.StockQuantity<1)
//                     {
//                         throw new InvalidOperationException($"Available stock is less than quantity requested. Aval Stock {product.StockQuantity},Triggered by product ID {product.Id}");
//                     }
//         }
//         foreach(var product in products)
//         {

//             CartItem item = new CartItem(product,1);
//             _items.Add(product.Id,item);
//         }
//     }
//      public bool RemoveItem(int productId)
//     {
//         if (_items[productId] != null)
//         {
//             _items.Remove(productId);
//             return true;
//         }
//         return false;
//     }

//     public void ApplyDiscountCode(string? code)
//     {
//         string normalized = code?.Trim().ToUpperInvariant()  ?? string.Empty;

//         if(normalized == "SAVE10")
//         {
            
//         }else if(normalized == "SAVE20")
//         {

//         }
//         else
//         {
//             throw new ArgumentException("Discount code note recognizable")
//         }
//     }

// }

// public class CartManager
// {
//     private readonly List<Product> _items = new();

    


//     public void AddItems(IEnumerable<Product> products)
//     {
//         foreach(var product in products)
//          {
//             if(product.StockQuantity <= 0)
//             {
//                 throw new ArgumentException("Product stock quantity should be greater than 0");
//             }

//             _items.Add(product);
//         }
//     }

//     public IReadOnlyCollection<Product> GetCartItems()
//     {
//         IReadOnlyCollection<Product> products = _items.AsReadOnly();

//         return products;
//     }

//     public bool HasDuplicateIds(IEnumerable<Product> products)
//     {
//         List<int> seen = new();
//         foreach(var product in products)
//         {
//             if (seen.Contains(product.Id))
//             {
//                 return true;

//             }
//             else
//             {
//                 seen.Add(product.Id);
//             }
        
//         }
//         return false;
        
//     }
// }


// public record CategoryStats(String Category, int ProductCount, decimal AveragePrice, decimal TotalInventoryValue);
// public class ProductReporter
// {

//     private readonly IReadOnlyList<Product> _items;

//     public ProductReporter(IEnumerable<Product> products)
//     {
//         _items = products.ToList();
//     }


//     public IReadOnlyList<Product> SearchProducts(string? keyword, string? category, decimal? maxPrice)
//     {

//         IEnumerable<Product> query = _items;
//         if (!string.IsNullOrWhiteSpace(keyword))
//         {
//             query = query.Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));
//         }

//         if (!string.IsNullOrWhiteSpace(category))
//         {
//             query = query.Where(p=> p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

//         }

//         if (maxPrice.HasValue)
//         {
//             query= query.Where(p => p.Price<=maxPrice);
//         }

//         return query.OrderBy(p=> p.Price).ThenBy(p=> p.Name).ToList();
//     }
//     public IReadOnlyList<CategoryStats> GetCategoryReport()
//     {
//         // GroupBy -> Select(new CategoryStats(...)) -> OrderByDescending -> ToList()
//         IEnumerable<Product> query = _items;

//         return query.GroupBy(p => p.Category, StringComparer.OrdinalIgnoreCase )
//         .Select(g => new CategoryStats(g.Key, g.Count(), g.Average(p => p.Price), g.Sum(p=>p.Price*p.StockQuantity)))
//         .OrderByDescending(CategoryStats => CategoryStats.TotalInventoryValue).ToList();
//     }

//     public Product? GetMostExpensiveInStockProduct()
//     {
//         // Where -> OrderByDescending -> FirstOrDefault()
//         IEnumerable<Product> query = _items;

//         return query.Where(p => p.StockQuantity >0).OrderByDescending(p => p.Price).FirstOrDefault();


//     }

//     public bool IsReadyForSale()
//     {
//         // Any() && All(...)
//         return _items.Any() && _items.All(p=> p.Price>0 && p.StockQuantity >=0);
//     }


// }