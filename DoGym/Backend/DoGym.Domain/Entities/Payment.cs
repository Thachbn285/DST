namespace DoGym.Domain.Entities;

public class Payment : BaseEntity
{
    public int MemberId { get; private set; }
    public PaymentType PaymentType { get; private set; }
    public decimal Amount { get; private set; }
    public string PaymentMethod { get; private set; } = string.Empty;
    public TransactionStatus Status { get; private set; }
    public DateTime PaymentDate { get; private set; }
    public string TransactionId { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime? DueDate { get; private set; }
    public DateTime? PaidDate { get; private set; }
    public string? ReceiptNumber { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public int? ClassBookingId { get; private set; }
    public int? MembershipId { get; private set; }
    public int? PersonalTrainingSessionId { get; private set; }

    // Navigation properties
    public virtual Member Member { get; private set; } = null!;
    public virtual ClassBooking? ClassBooking { get; private set; }
    public virtual MemberMembership? Membership { get; private set; }
    public virtual PersonalTrainingSession? PersonalTrainingSession { get; private set; }

    private Payment() { } // EF Core constructor

    public Payment(int memberId, PaymentType paymentType, decimal amount, string paymentMethod,
        string description = "", DateTime? dueDate = null)
    {
        MemberId = memberId;
        PaymentType = paymentType;
        Amount = amount;
        PaymentMethod = paymentMethod;
        Description = description;
        DueDate = dueDate;
        Status = TransactionStatus.Pending;
        PaymentDate = DateTime.UtcNow;
        TransactionId = GenerateTransactionId();
    }

    public static Payment CreateMembershipPayment(int memberId, int membershipId, decimal amount, string paymentMethod)
    {
        var payment = new Payment(memberId, PaymentType.Membership, amount, paymentMethod, "Membership Fee");
        payment.MembershipId = membershipId;
        return payment;
    }

    public static Payment CreateClassBookingPayment(int memberId, int classBookingId, decimal amount, string paymentMethod)
    {
        var payment = new Payment(memberId, PaymentType.ClassBooking, amount, paymentMethod, "Class Booking");
        payment.ClassBookingId = classBookingId;
        return payment;
    }

    public static Payment CreatePersonalTrainingPayment(int memberId, int sessionId, decimal amount, string paymentMethod)
    {
        var payment = new Payment(memberId, PaymentType.PersonalTraining, amount, paymentMethod, "Personal Training Session");
        payment.PersonalTrainingSessionId = sessionId;
        return payment;
    }

    public void ProcessPayment(string receiptNumber = "")
    {
        Status = TransactionStatus.Completed;
        PaidDate = DateTime.UtcNow;
        ReceiptNumber = string.IsNullOrEmpty(receiptNumber) ? GenerateReceiptNumber() : receiptNumber;
        UpdateTimestamp();
    }

    public void FailPayment(string reason = "")
    {
        Status = TransactionStatus.Failed;
        Notes = reason;
        UpdateTimestamp();
    }

    public void RefundPayment(string reason = "")
    {
        Status = TransactionStatus.Refunded;
        Notes = reason;
        UpdateTimestamp();
    }

    public void CancelPayment(string reason = "")
    {
        Status = TransactionStatus.Cancelled;
        Notes = reason;
        UpdateTimestamp();
    }

    public bool IsOverdue()
    {
        return Status == TransactionStatus.Pending && DueDate.HasValue && DueDate.Value < DateTime.UtcNow;
    }

    public bool IsPaid()
    {
        return Status == TransactionStatus.Completed;
    }

    public bool CanBeRefunded()
    {
        return Status == TransactionStatus.Completed && 
               (!PaidDate.HasValue || DateTime.UtcNow.Subtract(PaidDate.Value).TotalDays <= 30); // 30-day refund policy
    }

    public int GetDaysOverdue()
    {
        if (!IsOverdue()) return 0;
        return (int)(DateTime.UtcNow - DueDate!.Value).TotalDays;
    }

    public string GetStatusDisplay()
    {
        return Status switch
        {
            TransactionStatus.Pending => IsOverdue() ? $"Overdue ({GetDaysOverdue()} days)" : "Pending",
            TransactionStatus.Completed => "Paid",
            TransactionStatus.Failed => "Failed",
            TransactionStatus.Refunded => "Refunded",
            TransactionStatus.Cancelled => "Cancelled",
            _ => Status.ToString()
        };
    }

    private string GenerateTransactionId()
    {
        return $"TXN{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
    }

    private string GenerateReceiptNumber()
    {
        return $"REC{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
    }
}

public enum PaymentType
{
    Membership,
    ClassBooking,
    PersonalTraining,
    Product,
    Service,
    Penalty,
    Refund
}

public enum TransactionStatus
{
    Pending,
    Completed,
    Failed,
    Refunded,
    Cancelled
}
