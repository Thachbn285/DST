namespace DoEvent.Domain.Entities;

public enum RegistrationStatus
{
    Pending,
    Confirmed,
    Cancelled,
    CheckedIn,
    NoShow,
    Waitlisted
}

public enum PaymentStatus
{
    Pending,
    Paid,
    Refunded,
    Failed
}

public class Registration : BaseEntity
{
    public int EventId { get; private set; }
    public int AttendeeId { get; private set; }
    public int TicketId { get; private set; }
    public DateTime RegistrationDate { get; private set; }
    public RegistrationStatus Status { get; private set; }
    public PaymentStatus PaymentStatus { get; private set; }
    public decimal AmountPaid { get; private set; }
    public string PaymentMethod { get; private set; } = string.Empty;
    public string TransactionId { get; private set; } = string.Empty;
    public string QrCode { get; private set; } = string.Empty;
    public DateTime? CheckInTime { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public string CancellationReason { get; private set; } = string.Empty;

    public virtual Event Event { get; private set; } = null!;
    public virtual Attendee Attendee { get; private set; } = null!;
    public virtual Ticket Ticket { get; private set; } = null!;

    private Registration() { }

    public Registration(int eventId, int attendeeId, int ticketId, decimal amountPaid,
        string paymentMethod = "", string transactionId = "", string notes = "")
    {
        EventId = eventId;
        AttendeeId = attendeeId;
        TicketId = ticketId;
        RegistrationDate = DateTime.UtcNow;
        Status = RegistrationStatus.Pending;
        PaymentStatus = amountPaid == 0 ? Entities.PaymentStatus.Paid : Entities.PaymentStatus.Pending;
        AmountPaid = amountPaid;
        PaymentMethod = paymentMethod;
        TransactionId = transactionId;
        Notes = notes;
        QrCode = Guid.NewGuid().ToString("N").ToUpper();
    }

    public void Confirm()
    {
        Status = RegistrationStatus.Confirmed;
        PaymentStatus = Entities.PaymentStatus.Paid;
        UpdateTimestamp();
    }

    public void Cancel(string reason = "")
    {
        if (Status == RegistrationStatus.CheckedIn)
            throw new InvalidOperationException("Cannot cancel a checked-in registration.");
        Status = RegistrationStatus.Cancelled;
        CancellationReason = reason;
        UpdateTimestamp();
    }

    public void CheckIn()
    {
        if (Status != RegistrationStatus.Confirmed)
            throw new InvalidOperationException("Only confirmed registrations can be checked in.");
        Status = RegistrationStatus.CheckedIn;
        CheckInTime = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public void MarkNoShow()
    {
        Status = RegistrationStatus.NoShow;
        UpdateTimestamp();
    }

    public void Waitlist()
    {
        Status = RegistrationStatus.Waitlisted;
        UpdateTimestamp();
    }

    public void ProcessPayment(string transactionId, string paymentMethod)
    {
        TransactionId = transactionId;
        PaymentMethod = paymentMethod;
        PaymentStatus = Entities.PaymentStatus.Paid;
        UpdateTimestamp();
    }

    public void Refund()
    {
        PaymentStatus = Entities.PaymentStatus.Refunded;
        UpdateTimestamp();
    }
}
