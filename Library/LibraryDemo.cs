using Microsoft.EntityFrameworkCore;

namespace NavigationPropertyDemo.Library;

public static class LibraryDemo
{
    public static void Run()
    {
        Console.WriteLine("=== PROJECT 2: LIBRARY SYSTEM ===");

        using var db = new LibraryDbContext();
        db.Database.EnsureDeleted();   // clean start on every run
        db.Database.EnsureCreated();

        // ---------------- 1) SEED DATA ----------------
        var author1 = new Author { Name = "Naguib Mahfouz", BirthDate = new DateTime(1911, 12, 11) };
        var author2 = new Author { Name = "Jeffrey Richter", BirthDate = new DateTime(1964, 1, 1) };

        var book1 = new Book { Title = "Palace Walk", ISBN = "978-0385264662", Author = author1 };
        var book2 = new Book { Title = "Sugar Street", ISBN = "978-0385264846", Author = author1 };
        var book3 = new Book { Title = "CLR via C#", ISBN = "978-0735667457", Author = author2 };

        var rawan = new Borrower { Name = "Rawan", MembershipDate = new DateTime(2025, 1, 15) };
        var mona = new Borrower { Name = "Mona", MembershipDate = new DateTime(2025, 6, 1) };

        // A Loan connects a Book and a Borrower; we just set the two navigation properties.
        var loans = new[]
        {
            new Loan { Book = book1, Borrower = rawan, LoanDate = new DateTime(2026, 9, 1), ReturnDate = new DateTime(2026, 9, 15) },
            new Loan { Book = book3, Borrower = rawan, LoanDate = new DateTime(2026, 10, 1), ReturnDate = null }, // still borrowed
            new Loan { Book = book1, Borrower = mona,  LoanDate = new DateTime(2026, 9, 20), ReturnDate = new DateTime(2026, 10, 2) },
            new Loan { Book = book2, Borrower = mona,  LoanDate = new DateTime(2026, 10, 5), ReturnDate = null }
        };

        db.Loans.AddRange(loans);   // EF Core also inserts the Books, Authors and Borrowers it can reach
        db.SaveChanges();

        // ---------------- 2) QUERIES ----------------
        Console.WriteLine("\n-- Authors and their books (One-to-Many) --");
        foreach (var author in db.Authors.Include(a => a.Books).OrderBy(a => a.Name))
        {
            Console.WriteLine($"{author.Name}: {string.Join(", ", author.Books.Select(b => b.Title))}");
        }

        Console.WriteLine("\n-- Loan history per book (Many-to-Many through Loan) --");
        var booksWithLoans = db.Books
            .Include(b => b.Author)
            .Include(b => b.Loans)
                .ThenInclude(l => l.Borrower)
            .OrderBy(b => b.Title);

        foreach (var book in booksWithLoans)
        {
            Console.WriteLine($"{book.Title} by {book.Author.Name}");
            foreach (var loan in book.Loans)
            {
                var status = loan.ReturnDate.HasValue
                    ? $"returned {loan.ReturnDate:yyyy-MM-dd}"
                    : "NOT returned yet";
                Console.WriteLine($"     borrowed by {loan.Borrower.Name} on {loan.LoanDate:yyyy-MM-dd} ({status})");
            }
        }

        // Filtering ACROSS a navigation property: EF Core translates this into a SQL JOIN
        Console.WriteLine("\n-- Books that are currently borrowed --");
        var borrowedNow = db.Loans
            .Where(l => l.ReturnDate == null)
            .Select(l => new { l.Book.Title, Borrower = l.Borrower.Name });

        foreach (var item in borrowedNow)
        {
            Console.WriteLine($"{item.Title} -> {item.Borrower}");
        }

        // Skip navigation: Borrower.Books gives the books directly (no Loan in the query)
        Console.WriteLine("\n-- Books each borrower has ever borrowed (skip navigation) --");
        foreach (var borrower in db.Borrowers.Include(b => b.Books).OrderBy(b => b.Name))
        {
            Console.WriteLine($"{borrower.Name}: {string.Join(", ", borrower.Books.Select(b => b.Title).Distinct())}");
        }
        Console.WriteLine();
    }
}
