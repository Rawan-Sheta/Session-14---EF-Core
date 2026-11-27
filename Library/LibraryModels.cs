namespace NavigationPropertyDemo.Library;

// ============================================================================
//  PROJECT 2 : LIBRARY SYSTEM  -  ENTITIES
// ============================================================================

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }

    // One-to-Many: ONE Author wrote MANY Books
    public ICollection<Book> Books { get; set; } = new List<Book>();
}

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;

    // Foreign key -> AuthorId column in the Books table
    public int AuthorId { get; set; }

    // Many-to-One: MANY Books belong to ONE Author
    public Author Author { get; set; } = null!;

    // Many-to-Many with Borrower THROUGH Loan
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();          // join rows
    public ICollection<Borrower> Borrowers { get; set; } = new List<Borrower>(); // skip navigation
}

public class Borrower
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime MembershipDate { get; set; }

    // Many-to-Many with Book THROUGH Loan
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    public ICollection<Book> Books { get; set; } = new List<Book>();
}

// JOIN entity with its own data (LoanDate, ReturnDate)
public class Loan
{
    public int BookId { get; set; }
    public int BorrowerId { get; set; }
    public DateTime LoanDate { get; set; }

    // Nullable: a book that is still borrowed has no return date yet
    public DateTime? ReturnDate { get; set; }

    public Book Book { get; set; } = null!;
    public Borrower Borrower { get; set; } = null!;
}
