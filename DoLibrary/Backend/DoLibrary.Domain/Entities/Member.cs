namespace DoLibrary.Domain.Entities;

public class Member
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public DateTime MembershipDate { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private readonly List<Borrowing> _borrowings = new();
    public IReadOnlyCollection<Borrowing> Borrowings => _borrowings.AsReadOnly();

    public Member(
        string firstName,
        string lastName,
        string email,
        string phoneNumber)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        MembershipDate = DateTime.UtcNow;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string firstName,
        string lastName,
        string email,
        string phoneNumber)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool CanBorrow()
    {
        if (!IsActive)
            return false;

        var activeBorrowings = _borrowings.Count(b => !b.IsReturned);
        return activeBorrowings < 5; // Max 5 books per member
    }

    public void AddBorrowing(Borrowing borrowing)
    {
        _borrowings.Add(borrowing);
    }
}
