
// class Product
// {
//     private int Id {get;}
//     public string Name{get; set;}
//     public decimal Price{get;set;}
//     public int AvalStock{get;set;}

//     public Product(int id, string name, decimal initialPrice, int initialStock)
//     {
//         Id = id;
//         Name = name;
//         Price = initialPrice;
//         AvalStock = initialStock;
//     }






// }


// class ProductItem(Product prod, int quant)
// {
//     public Product product{get;} = prod;
//     public int Quantity{get;set;} = quant;
// }


// class ShoppingCart(int Id, string CartName)
// {
//     public int ID = Id;
//     public string name = CartName;


//     private readonly List<ProductItem> _items = new();

//     public IReadOnlyList<ProductItem> Items => _items.AsReadOnly();


//     public void AddItem(Product product, int Quantity)
//     {
//         if(Quantity>0 && Quantity<= product.AvalStock)
//         {
//             foreach(var item in _items)
//             {
//                 if(item.product.Name == product.Name)
//                 {
//                     item.Quantity += Quantity;
//                     product.AvalStock-=Quantity;
//                     return;
//                 }
//             }

//             var newitem = new ProductItem(product,Quantity);
//             _items.Add(newitem);
//             product.AvalStock-=Quantity;
//         }
//         else
//         {
//             throw new ArgumentOutOfRangeException(
//                 nameof(Quantity)
//             );
//         }
        
//     }

//     public decimal CalculateCartTotal()
//     {

//         decimal total = 0;
//         foreach(ProductItem item in _items)
//         {
//             total += item.product.Price * item.Quantity;
//         }
//         return total;
//     }


    
// }