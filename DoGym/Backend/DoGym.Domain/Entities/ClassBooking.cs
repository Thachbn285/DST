namespace DoGym.Domain.Entities;

public class ClassBooking : BaseEntity
{
    public int MemberId { get; private set; }
    public int GymClassId { get; private set; }
    public DateTime BookingDate { get; private set; }
    public DateTime ClassDate { get; private set; }
    public BookingStatus Status { get; private set; }
    public decimal AmountPaid { get; private set; }
    public string PaymentMethod { get; private set; } = string.Empty;
    public DateTime? CancellationDate { get; private set; }
    public string CancellationReason { get; private set; } = string.Empty;
    public bool IsPaid { get; private set; }
    public DateTime? PaymentDate { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public int WaitingListPosition { get; private set; }

    // Navigation properties
    public virtual Member Member { get; private set; } = null!;
    public virtual GymClass GymClass { get; private set; } = null!;
    public virtual Payment? Payment { get; private set; }

    private ClassBooking() { } // EF Core constructor

    public ClassBooking(int memberId, int gymClassId, DateTime classDate, decimal amountPaid = 0, string paymentMethod = "")
    {
        MemberId = memberId;
        GymClassId = gymClassId;
        BookingDate = DateTime.UtcNow;
        ClassDate = classDate;
        Status = BookingStatus.Confirmed;
        AmountPaid = amountPaid;
        PaymentMethod = paymentMethod;
        IsPaid = amountPaid > 0;
        PaymentDate = amountPaid > 0 ? DateTime.UtcNow : null;
        WaitingListPosition = 0;
    }

    public void ConfirmBooking(decimal amountPaid = 0, string paymentMethod = "")
    {
        Status = BookingStatus.Confirmed;
        if (amountPaid > 0)
        {
            AmountPaid = amountPaid;
            PaymentMethod = paymentMethod;
            IsPaid = true;
            PaymentDate = DateTime.UtcNow;
        }
        UpdateTimestamp();
    }

    public void Cancel(string reason = "")
    {
        Status = BookingStatus.Cancelled;
        CancellationDate = DateTime.UtcNow;
        CancellationReason = reason;
        UpdateTimestamp();
    }

    public void MarkAsNoShow()
    {
        Status = BookingStatus.NoShow;
        UpdateTimestamp();
    }

    public void MarkAsAttended()
    {
        Status = BookingStatus.Attended;
        UpdateTimestamp();
    }

    public void AddToWaitingList(int position)
    {
        Status = BookingStatus.WaitList;
        WaitingListPosition = position;
        UpdateTimestamp();
    }

    public void ProcessPayment(decimal amount, string method)
    {
        AmountPaid += amount;
        PaymentMethod = method;
        IsPaid = AmountPaid >= GetRequiredPayment();
        PaymentDate = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public bool CanCancel()
    {
        var cancellationDeadline = ClassDate.AddHours(-24); // 24 hours before class
        return Status == BookingStatus.Confirmed && DateTime.UtcNow < cancellationDeadline;
    }

    public bool IsUpcoming()
    {
        return Status == BookingStatus.Confirmed && ClassDate > DateTime.UtcNow;
    }

    public bool IsPast()
    {
        return ClassDate < DateTime.UtcNow;
    }

    public decimal GetRequiredPayment()
    {
        // This would typically be calculated based on membership type and class pricing
        return GymClass?.Price ?? 0;
    }

    public decimal GetRemainingPayment()
    {
        return Math.Max(0, GetRequiredPayment() - AmountPaid);
    }

    public bool IsFullyPaid()
    {
        return AmountPaid >= GetRequiredPayment();
    }

    public TimeSpan GetTimeUntilClass()
    {
        return ClassDate - DateTime.UtcNow;
    }

    public string GetStatusDisplay()
    {
        return Status switch
        {
            BookingStatus.Confirmed => IsPaid ? "Confirmed (Paid)" : "Confirmed (Pending Payment)",
            BookingStatus.WaitList => $"Waiting List (Position {WaitingListPosition})",
            BookingStatus.Cancelled => "Cancelled",
            BookingStatus.Attended => "Attended",
            BookingStatus.NoShow => "No Show",
            _ => Status.ToString()
        };
    }
}

public enum BookingStatus
{
    Confirmed,
    WaitList,
    Cancelled,
    Attended,
    NoShow
}
