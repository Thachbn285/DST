namespace DoGym.Domain.Entities;

public class MemberMembership : BaseEntity
{
    public int MemberId { get; private set; }
    public MembershipType MembershipType { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public decimal Price { get; private set; }
    public string PaymentMethod { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public bool IsPaid { get; private set; }
    public DateTime? PaidDate { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public string AutoRenewal { get; private set; } = string.Empty;
    public DateTime? CancellationDate { get; private set; }
    public string CancellationReason { get; private set; } = string.Empty;
    public int? PaymentId { get; private set; }

    // Navigation properties
    public virtual Member Member { get; private set; } = null!;
    public virtual Payment? Payment { get; private set; }

    private MemberMembership() { } // EF Core constructor

    public MemberMembership(int memberId, MembershipType membershipType, DateTime startDate,
        DateTime endDate, decimal price, string paymentMethod = "", string autoRenewal = "")
    {
        MemberId = memberId;
        MembershipType = membershipType;
        StartDate = startDate;
        EndDate = endDate;
        Price = price;
        PaymentMethod = paymentMethod;
        IsActive = true;
        IsPaid = false;
        AutoRenewal = autoRenewal;
    }

    public void Activate()
    {
        IsActive = true;
        UpdateTimestamp();
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    public void MarkAsPaid(int paymentId)
    {
        IsPaid = true;
        PaidDate = DateTime.UtcNow;
        PaymentId = paymentId;
        UpdateTimestamp();
    }

    public void Cancel(string reason = "")
    {
        IsActive = false;
        CancellationDate = DateTime.UtcNow;
        CancellationReason = reason;
        UpdateTimestamp();
    }

    public void ExtendMembership(int additionalDays)
    {
        EndDate = EndDate.AddDays(additionalDays);
        UpdateTimestamp();
    }

    public void RenewMembership(DateTime newEndDate, decimal newPrice)
    {
        StartDate = EndDate.AddDays(1);
        EndDate = newEndDate;
        Price = newPrice;
        IsPaid = false;
        PaidDate = null;
        PaymentId = null;
        UpdateTimestamp();
    }

    public bool IsValid()
    {
        return IsActive && EndDate >= DateTime.UtcNow && StartDate <= DateTime.UtcNow;
    }

    public bool IsExpired()
    {
        return EndDate < DateTime.UtcNow;
    }

    public bool IsUpcoming()
    {
        return StartDate > DateTime.UtcNow;
    }

    public int GetDaysUntilExpiry()
    {
        if (IsExpired()) return 0;
        return (int)(EndDate - DateTime.UtcNow).TotalDays;
    }

    public int GetDurationInDays()
    {
        return (int)(EndDate - StartDate).TotalDays;
    }

    public decimal GetDailyPrice()
    {
        var duration = GetDurationInDays();
        return duration > 0 ? Price / duration : 0;
    }

    public bool CanAutoRenew()
    {
        return !string.IsNullOrEmpty(AutoRenewal) && AutoRenewal.ToLower() == "true" && !IsExpired();
    }

    public string GetStatusDisplay()
    {
        if (!IsActive) return "Inactive";
        if (IsExpired()) return "Expired";
        if (IsUpcoming()) return "Upcoming";
        if (!IsPaid) return "Pending Payment";
        if (GetDaysUntilExpiry() <= 7) return $"Expires in {GetDaysUntilExpiry()} days";
        return "Active";
    }

    public static decimal GetPriceForMembershipType(MembershipType membershipType)
    {
        return membershipType switch
        {
            MembershipType.Basic => 29.99m,
            MembershipType.Premium => 49.99m,
            MembershipType.VIP => 99.99m,
            MembershipType.Student => 19.99m,
            MembershipType.Senior => 24.99m,
            MembershipType.Family => 79.99m,
            _ => 29.99m
        };
    }

    public static int GetDurationForMembershipType(MembershipType membershipType)
    {
        return membershipType switch
        {
            MembershipType.Basic => 30, // 1 month
            MembershipType.Premium => 30, // 1 month
            MembershipType.VIP => 30, // 1 month
            MembershipType.Student => 30, // 1 month
            MembershipType.Senior => 30, // 1 month
            MembershipType.Family => 30, // 1 month
            _ => 30
        };
    }
}
