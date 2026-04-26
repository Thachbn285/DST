namespace Shared.Auth.Domain.Entities;

public class UserPermission : BaseEntity
{
    public int UserId { get; private set; }
    public int PermissionId { get; private set; }
    public DateTime? GrantedAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public string GrantedBy { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    // Navigation properties
    public virtual User User { get; private set; } = null!;
    public virtual Permission Permission { get; private set; } = null!;

    private UserPermission() { } // EF Core constructor

    public UserPermission(int userId, int permissionId, string grantedBy = "", DateTime? expiresAt = null)
    {
        UserId = userId;
        PermissionId = permissionId;
        GrantedAt = DateTime.UtcNow;
        ExpiresAt = expiresAt;
        GrantedBy = grantedBy;
        IsActive = true;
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

    public void ExtendExpiry(DateTime newExpiryDate)
    {
        ExpiresAt = newExpiryDate;
        UpdateTimestamp();
    }

    public bool IsExpired()
    {
        return ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
    }

    public bool IsValid()
    {
        return IsActive && !IsExpired();
    }
}
