using Microsoft.EntityFrameworkCore;

namespace NavigationPropertyDemo.ECommerce;

public class ECommerceDbContext : DbContext
{
    // Change this if you don't use LocalDB. Examples:
    //   SQL Server Express : Server=.\SQLEXPRESS;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True
    //   Full SQL Server    : Server=localhost;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True";

    // Each DbSet becomes a table
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer(ConnectionString);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- Column rules -------------------------------------------------
        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);
            e.Property(c => c.Email).IsRequired().HasMaxLength(150);
            e.HasIndex(c => c.Email).IsUnique();               // no two customers with same email
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Name).IsRequired().HasMaxLength(150);
            e.Property(p => p.Price).HasPrecision(18, 2);      // money => decimal(18,2)
        });

        // ---- One-to-Many: Category -> Product -----------------------------
        // Read it like a sentence: "A Category HAS MANY Products, each Product HAS ONE Category,
        // and the foreign key is Product.CategoryId".
        modelBuilder.Entity<Category>()
            .HasMany(c => c.Products)
            .WithOne(p => p.Category)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);                // can't delete a Category that still has Products

        // ---- One-to-Many: Customer -> Order -------------------------------
        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Orders)
            .WithOne(o => o.Customer)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);                // keep order history safe

        // ---- Many-to-Many: Order <-> Product through OrderDetail ----------
        modelBuilder.Entity<Product>()
            .HasMany(p => p.Orders)
            .WithMany(o => o.Products)
            .UsingEntity<OrderDetail>(
                // 1st lambda: the relationship toward Order (OrderDetail -> Order)
                right => right
                    .HasOne(od => od.Order)
                    .WithMany(o => o.OrderDetails)
                    .HasForeignKey(od => od.OrderId)
                    .OnDelete(DeleteBehavior.Cascade),         // deleting an Order deletes its details
                // 2nd lambda: the relationship toward Product (OrderDetail -> Product)
                left => left
                    .HasOne(od => od.Product)
                    .WithMany(p => p.OrderDetails)
                    .HasForeignKey(od => od.ProductId)
                    .OnDelete(DeleteBehavior.Restrict),        // can't delete a Product that was sold
                // 3rd lambda: configure the join table itself
                join =>
                {
                    join.ToTable("OrderDetails");
                    join.HasKey(od => new { od.OrderId, od.ProductId });   // composite primary key
                    join.Property(od => od.Quantity).HasDefaultValue(1);
                });
    }
}
