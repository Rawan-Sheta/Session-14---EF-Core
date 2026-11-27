# Navigation Properties in EF Core: How Your C# Classes Learn to "Talk" to Each Other

When I started working with Entity Framework Core, I kept writing JOINs by hand in my head: "Products table, Categories table, match on CategoryId..." Then I discovered navigation properties, and my code began to read like the real world: *a product has a category, a customer has orders.*

In this article I'll share what a navigation property is, the three relationship types I practiced in three small projects (E-commerce, Library, and Health Care), and the lessons I learned along the way.

## What is a navigation property?

A navigation property is a property on an entity that points to another entity (or to a collection of them). It lets you move between related data using plain C# instead of writing SQL joins.

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }          // foreign key (a real column)
    public Category Category { get; set; } = null!;   // reference navigation (the "one" side)
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Product> Products { get; set; } = new List<Product>(); // collection navigation (the "many" side)
}
```

There are three pieces to keep apart:

- **Foreign key property** (`CategoryId`): the actual column stored in the database.
- **Reference navigation** (`Category`): points to ONE related entity.
- **Collection navigation** (`Products`): points to MANY related entities.

## One-to-Many: Category -> Product

The most common relationship. One category has many products, and each product belongs to one category. The foreign key lives on the "many" side.

```csharp
modelBuilder.Entity<Category>()
    .HasMany(c => c.Products)
    .WithOne(p => p.Category)
    .HasForeignKey(p => p.CategoryId);
```

I like to read the Fluent API as a sentence: *"A Category has many Products; each Product has one Category; the foreign key is CategoryId."*

The same pattern gave me Customer -> Order in the E-commerce system and Author -> Book in the Library system.

## Many-to-Many: Order <-> Product through OrderDetail

A product can appear in many orders, and an order can contain many products. A relational database can't store that directly, so we add a **join table**. When the join table carries its own data (like `Quantity`), I prefer an explicit join entity:

```csharp
public class OrderDetail
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
```

The same idea powered `Loan` (Book <-> Borrower, with LoanDate and ReturnDate) and `Appointment` (Patient <-> Doctor, with AppointmentDate). In every case the many-to-many relationship is really **two one-to-many relationships** meeting in the middle.

EF Core also supports *skip navigations* (`product.Orders`), which let you jump across the join table without mentioning it in your query.

## Using them: Include and ThenInclude

Navigation properties are not loaded automatically. You ask for them:

```csharp
var customers = db.Customers
    .Include(c => c.Orders)
        .ThenInclude(o => o.OrderDetails)
            .ThenInclude(od => od.Product);
```

EF Core translates this into SQL joins and fills the whole object graph for you. You can also filter across relationships, for example `db.Loans.Where(l => l.ReturnDate == null).Select(l => l.Book.Title)`, and EF Core generates the join.

A bonus I loved when seeding data: you don't set foreign keys by hand. Assign the navigation property (`Product.Category = electronics`) and EF Core fills `CategoryId` when you call `SaveChanges()`.

## Lessons I learned

1. **Think in sentences, not tables.** "A doctor has many patients through appointments" is easier to model than column lists.
2. **Be deliberate about delete behavior.** I used `Restrict` so you can't delete a category that still has products, and `Cascade` so deleting an order removes its details.
3. **Pick join-table keys carefully.** A key of (PatientId, DoctorId) means a patient can see a doctor only once. Adding the date to the key allows follow-up visits.
4. **Load only what you need.** `Include` is powerful, but every include adds joins and data. Project into small result shapes with `Select` when you only need a few fields.
5. **Draw the diagram first.** A quick ERD saved me from several modeling mistakes before I wrote any code.

## Wrapping up

Navigation properties are what make EF Core feel like working with real objects instead of rows and columns. Once I understood the three relationship types, modeling new systems became a repeatable recipe: decide the "one" and "many" sides, add the foreign key, add the navigation properties, and describe the relationship in the Fluent API.

I put all three projects (with comments and a database diagram) in a single repository. If you're learning EF Core too, I'd love to hear which relationship tripped you up the most.

#dotnet #csharp #efcore #entityframework #sqlserver #softwaredevelopment #learning
