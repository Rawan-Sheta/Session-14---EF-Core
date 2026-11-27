namespace NavigationPropertyDemo.ECommerce;

// ============================================================================
//  PROJECT 1 : E-COMMERCE SYSTEM  -  ENTITIES
//  A "Navigation Property" is a property that points to another entity
//  (or a collection of entities). EF Core uses them to understand the
//  relationships and to JOIN tables for us.
//    - Reference navigation  : public Category Category   (the "one" side)
//    - Collection navigation : public ICollection<Product> Products (the "many" side)
//    - Foreign key property  : public int CategoryId       (the real column in the DB)
// ============================================================================

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // One-to-Many: ONE Category has MANY Products (collection navigation)
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // One-to-Many: ONE Customer has MANY Orders
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    // Foreign key -> becomes the CategoryId column in the Products table
    public int CategoryId { get; set; }

    // Many-to-One: MANY Products belong to ONE Category (reference navigation)
    public Category Category { get; set; } = null!;

    // Many-to-Many with Order THROUGH OrderDetail.
    // We expose BOTH the join rows (OrderDetails) and the "skip navigation" (Orders)
    // so we can jump from Product straight to Order without touching the join entity.
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }

    // Foreign key -> CustomerId column in the Orders table
    public int CustomerId { get; set; }

    // Many-to-One: MANY Orders belong to ONE Customer
    public Customer Customer { get; set; } = null!;

    // Many-to-Many with Product THROUGH OrderDetail
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

// The JOIN entity: it turns Many-to-Many into two One-to-Many relationships.
// We use an explicit class (not an automatic one) because it carries extra data: Quantity.
public class OrderDetail
{
    // Composite primary key = (OrderId, ProductId); both are also foreign keys
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
