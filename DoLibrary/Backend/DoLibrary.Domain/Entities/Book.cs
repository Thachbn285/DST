namespace DoLibrary.Domain.Entities;

public class Book
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Author { get; private set; }
    public string ISBN { get; private set; }
    public string Description { get; private set; }
    public DateTime PublishedDate { get; private set; }
    public int TotalCopies { get; private set; }
    public int AvailableCopies { get; private set; }
    public string Category { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private readonly List<Borrowing> _borrowings = new();
    public IReadOnlyCollection<Borrowing> Borrowings => _borrowings.AsReadOnly();

    public Book(
        string title,
        string author,
        string isbn,
        string description,
        DateTime publishedDate,
        int totalCopies,
        string category)
    {
        Id = Guid.NewGuid();
        Title = title;
        Author = author;
        ISBN = isbn;
        Description = description;
        PublishedDate = publishedDate;
        TotalCopies = totalCopies;
        AvailableCopies = totalCopies;
        Category = category;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string title,
        string author,
        string description,
        string category)
    {
        Title = title;
        Author = author;
        Description = description;
        Category = category;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateTotalCopies(int totalCopies)
    {
        if (totalCopies < 0)
            throw new ArgumentException("Total copies cannot be negative");

        var difference = totalCopies - TotalCopies;
        TotalCopies = totalCopies;
        AvailableCopies = Math.Max(0, AvailableCopies + difference);
        UpdatedAt = DateTime.UtcNow;
    }

    public bool CanBorrow()
    {
        return AvailableCopies > 0;
    }

    public void BorrowBook()
    {
        if (!CanBorrow())
            throw new InvalidOperationException("No copies available for borrowing");

        AvailableCopies--;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ReturnBook()
    {
        if (AvailableCopies >= TotalCopies)
            throw new InvalidOperationException("All copies are already available");

        AvailableCopies++;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddBorrowing(Borrowing borrowing)
    {
        _borrowings.Add(borrowing);
    }
}
