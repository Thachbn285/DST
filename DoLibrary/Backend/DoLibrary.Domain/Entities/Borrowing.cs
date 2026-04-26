namespace DoLibrary.Domain.Entities;

public class Borrowing
{
    public Guid Id { get; private set; }
    public Guid BookId { get; private set; }
    public Guid MemberId { get; private set; }
    public DateTime BorrowDate { get; private set; }
    public DateTime DueDate { get; private set; }
    public DateTime? ReturnDate { get; private set; }
    public bool IsReturned { get; private set; }
    public decimal LateFee { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public Book Book { get; private set; }
    public Member Member { get; private set; }

    public Borrowing(Guid bookId, Guid memberId, DateTime borrowDate, DateTime dueDate)
    {
        Id = Guid.NewGuid();
        BookId = bookId;
        MemberId = memberId;
        BorrowDate = borrowDate;
        DueDate = dueDate;
        IsReturned = false;
        LateFee = 0;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ReturnBook(DateTime returnDate)
    {
        if (IsReturned)
            throw new InvalidOperationException("Book has already been returned");

        ReturnDate = returnDate;
        IsReturned = true;
        
        // Calculate late fee if returned after due date
        if (returnDate > DueDate)
        {
            var daysLate = (returnDate - DueDate).Days;
            LateFee = daysLate * 0.50m; // $0.50 per day late
        }

        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsOverdue()
    {
        return !IsReturned && DateTime.UtcNow > DueDate;
    }

    public int GetDaysOverdue()
    {
        if (!IsOverdue())
            return 0;

        return (DateTime.UtcNow - DueDate).Days;
    }

    public void SetBook(Book book)
    {
        Book = book;
    }

    public void SetMember(Member member)
    {
        Member = member;
    }
}
