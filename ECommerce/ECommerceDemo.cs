using Microsoft.EntityFrameworkCore;

namespace NavigationPropertyDemo.ECommerce;

public static class ECommerceDemo
{
    public static void Run()
    {
        Console.WriteLine("=== PROJECT 1: E-COMMERCE SYSTEM ===");

        using var db = new ECommerceDbContext();

        // Start from a clean database every run so the demo can be repeated safely.
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();   // creates the DB + tables from the model (no migrations needed)

        // ---------------- 1) SEED DATA using navigation properties ----------------
        // We never set CategoryId / CustomerId by hand: we just assign the navigation
        // property and EF Core fills the foreign keys when saving.
        var electronics = new Category { Name = "Electronics" };
        var books = new Category { Name = "Books" };

        var laptop = new Product { Name = "Laptop", Price = 25000m, Category = electronics };
        var phone = new Product { Name = "Phone", Price = 12000m, Category = electronics };
        var novel = new Product { Name = "C# Novel", Price = 350m, Category = books };

        var rawan = new Customer { Name = "Rawan", Email = "rawan@example.com" };
        var ahmed = new Customer { Name = "Ahmed", Email = "ahmed@example.com" };

        var order1 = new Order { OrderDate = DateTime.Today, Customer = rawan };
        order1.OrderDetails.Add(new OrderDetail { Product = laptop, Quantity = 1 });
        order1.OrderDetails.Add(new OrderDetail { Product = novel, Quantity = 2 });

        var order2 = new Order { OrderDate = DateTime.Today.AddDays(-1), Customer = ahmed };
        order2.OrderDetails.Add(new OrderDetail { Product = phone, Quantity = 3 });
        order2.OrderDetails.Add(new OrderDetail { Product = novel, Quantity = 1 });

        // Adding the roots is enough: EF Core discovers everything reachable through navigations.
        db.AddRange(order1, order2);
        db.SaveChanges();

        // ---------------- 2) QUERIES using navigation properties ----------------
        // One-to-Many (Category -> Products): Include() loads the related rows with a JOIN
        Console.WriteLine("\n-- Categories and their products (One-to-Many) --");
        foreach (var category in db.Categories.Include(c => c.Products).OrderBy(c => c.Name))
        {
            Console.WriteLine($"{category.Name}: {string.Join(", ", category.Products.Select(p => p.Name))}");
        }

        // Many-to-One (Product -> Category): go "up" from the many side to the one side
        Console.WriteLine("\n-- Each product with its category (Many-to-One) --");
        foreach (var product in db.Products.Include(p => p.Category).OrderBy(p => p.Name))
        {
            Console.WriteLine($"{product.Name} ({product.Price:N2} EGP) -> {product.Category.Name}");
        }

        // Customer -> Orders -> OrderDetails -> Product  (ThenInclude goes one level deeper)
        Console.WriteLine("\n-- Orders per customer with line items (One-to-Many + Many-to-Many) --");
        var customers = db.Customers
            .Include(c => c.Orders)
                .ThenInclude(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
            .OrderBy(c => c.Name);

        foreach (var customer in customers)
        {
            foreach (var order in customer.Orders)
            {
                var total = order.OrderDetails.Sum(od => od.Quantity * od.Product.Price);
                Console.WriteLine($"{customer.Name} - Order #{order.Id} on {order.OrderDate:yyyy-MM-dd} - Total {total:N2} EGP");
                foreach (var line in order.OrderDetails)
                {
                    Console.WriteLine($"     {line.Quantity} x {line.Product.Name}");
                }
            }
        }

        // Many-to-Many via the skip navigation: Product.Orders (no need to touch OrderDetail)
        Console.WriteLine("\n-- Which customers bought each product? (skip navigation) --");
        var productsWithOrders = db.Products
            .Include(p => p.Orders)
                .ThenInclude(o => o.Customer)
            .OrderBy(p => p.Name);

        foreach (var product in productsWithOrders)
        {
            var buyers = product.Orders.Select(o => o.Customer.Name).Distinct();
            Console.WriteLine($"{product.Name}: {string.Join(", ", buyers)}");
        }
        Console.WriteLine();
    }
}
