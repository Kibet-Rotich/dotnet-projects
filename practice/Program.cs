// var products = new List<Product>
// {
//     new Product(1, "Laptop", 1200m, 5),
//     new Product(2, "Mouse", 25m, 20),
//     new Product(3, "Keyboard", 80m, 0),
//     new Product(4, "Monitor", 350m, 8),
//     new Product(5, "Phone", 900m, 3)
// };


// var instock = products.Where(i => i.AvalStock > 0);

// var expensive = products.Where(i => i.Price > 100);

// var sorted = products.OrderByDescending(i => i.Price);

// var names = products.Select(i => i.Name);


// var totalvalue = products.Where(p=>p.AvalStock>0).Sum(p => p.Price * p.AvalStock);

// static List<int> GetEvenNumbers(List<int> numbers)
// {
//     var evennums = new List<int>();
//     foreach(var num in numbers)
//     {
//         if(num %2 == 0)
//         {
//             evennums.Add(num);
//         }
//     }

//     return evennums;
// }

// List<Animal> animals = new()
// {
//     new Dog(),
//     new Cat(),
//     new Dog()
// };

// foreach (Animal animal in animals)
// {
//     animal.MakeSound();
// }


// Container<int> number =  new Container<int>();

// number.Value = 100;


// public static void Display<T> (T Value)
// {
//     Console.WriteLine(Value);
// }

// public static T GetFirst<T>(IReadOnlyList<T> items)
// {
//     if(items.Count == 0)
//     {
// throw new InvalidOperationException("List is empty")
//     }
//     return items[0];
// }

// CartManager cart = new CartManager();
// Product[] products = {new Product(10,"kibet",98,100), new Product(52,"laptopl",201000,50),new Product(52,"laptop",201000,3)};

// cart.AddItems(products);

// List<Product> products1 =  new List<Product>{new Product(10,"mouse",98,100) , new Product(52,"keyboard",200,50),new Product(52,"monitor",20000,90) };


// cart.AddItems(products1);


// var allproducts = cart.GetCartItems();

// foreach(var product in allproducts)
// {
//     Console.WriteLine($"ID: {product.Id}, NAME: {product.Name}, PRICE: {product.Price}, INSTOCK: {product.StockQuantity}");
// }

// var account = new WalletAccount("ACC-01", "Kibet", 5000m, false);

// var account1 = new WalletAccount("ACC-02", "rotich", 1000m, false);

// var account3 = new WalletAccount("acc-01", "Kibet", 5000m, false);


// var wallet = new WalletService(4000m);

// wallet.CreateAccount("ACC-01", "Kibet", 5000m);
// wallet.CreateAccount("ACC-02", "rotich", 1000m);

// // wallet.FreezeAccount("acc-02");
// wallet.Transfer("acc-01", "acc-02", 50);

// Console.WriteLine(wallet.GetAccountSummary("acc-01"));
// Console.WriteLine(wallet.GetAccountSummary("acc-02"));

// // Value vs. Reference behavior
// int a = 10;
// int b = a;
// b = 20; // a is STILL 10 (independent copy)

// var list1 = new List<string> { "Laptop" };
// var list2 = list1;
// list2.Add("Mouse"); // list1 NOW contains ["Laptop", "Mouse"] (same heap object!)


// // Usage: Dispose() is called automatically at the end of the scope, even if an exception is thrown
// using var writer = new TempReportWriter("report.txt");
// writer.WriteLine("Daily sales summary");


using var conn = new ManagedConnection("OrdersDB");

conn.Execute("SELECT * FROM Orders");

// try
// {
//     using var failingConn = new ManagedConnection("PaymentsDB");
//     throw new ArgumentException("Simulated fail");
// }catch(ArgumentException e)
// {
//     Console.WriteLine(e.Message);
// }

conn.Dispose();

conn.Execute("SELECT * FROM Carts");