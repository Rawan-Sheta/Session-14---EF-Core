using Microsoft.EntityFrameworkCore;

namespace NavigationPropertyDemo.Library;

public class LibraryDbContext : DbContext
{
    // Change this if you don't use LocalDB (see ECommerceDbContext for examples)
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True";

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Borrower> Borrowers => Set<Borrower>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer(ConnectionString);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- Column rules -------------------------------------------------
        modelBuilder.Entity<Author>(e =>
        {
            e.Property(a => a.Name).IsRequired().HasMaxLength(100);
            e.Property(a => a.BirthDate).HasColumnType("date");        // date only, no time part
        });

        modelBuilder.Entity<Book>(e =>
        {
            e.Property(b => b.Title).IsRequired().HasMaxLength(200);
            e.Property(b => b.ISBN).IsRequired().HasMaxLength(20);
            e.HasIndex(b => b.ISBN).IsUnique();                        // an ISBN identifies exactly one book
        });

        modelBuilder.Entity<Borrower>(e =>
        {
            e.Property(b => b.Name).IsRequired().HasMaxLength(100);
            e.Property(b => b.MembershipDate).HasColumnType("date");
        });

        // ---- One-to-Many: Author -> Book ----------------------------------
        modelBuilder.Entity<Author>()
            .HasMany(a => a.Books)
            .WithOne(b => b.Author)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);                        // can't delete an Author who has Books

        // ---- Many-to-Many: Book <-> Borrower through Loan -----------------
        modelBuilder.Entity<Book>()
            .HasMany(b => b.Borrowers)
            .WithMany(br => br.Books)
            .UsingEntity<Loan>(
                // relationship toward Borrower
                right => right
                    .HasOne(l => l.Borrower)
                    .WithMany(br => br.Loans)
                    .HasForeignKey(l => l.BorrowerId)
                    .OnDelete(DeleteBehavior.Restrict),
                // relationship toward Book
                left => left
                    .HasOne(l => l.Book)
                    .WithMany(b => b.Loans)
                    .HasForeignKey(l => l.BookId)
                    .OnDelete(DeleteBehavior.Restrict),
                join =>
                {
                    join.ToTable("Loans");
                    // The brief lists (BookId, BorrowerId). We add LoanDate to the key so the SAME
                    // borrower can borrow the SAME book again on another day (a real-life case).
                    join.HasKey(l => new { l.BookId, l.BorrowerId, l.LoanDate });
                    join.Property(l => l.LoanDate).HasColumnType("date");
                    join.Property(l => l.ReturnDate).HasColumnType("date");
                });
    }
}
