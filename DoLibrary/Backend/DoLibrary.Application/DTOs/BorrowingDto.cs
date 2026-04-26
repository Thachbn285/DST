namespace DoLibrary.Application.DTOs;

public class BorrowingDto
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public Guid MemberId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public bool IsReturned { get; set; }
    public decimal LateFee { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public BookDto? Book { get; set; }
    public MemberDto? Member { get; set; }
}

public class CreateBorrowingDto
{
    public Guid BookId { get; set; }
    public Guid MemberId { get; set; }
    public DateTime DueDate { get; set; }
}

public class ReturnBookDto
{
    public DateTime ReturnDate { get; set; }
}
