namespace Shared.Auth.Domain.Entities;

public class RolePermission : BaseEntity
{
    public int RoleId { get; private set; }
    public int PermissionId { get; private set; }
    public DateTime? GrantedAt { get; private set; }
    public string GrantedBy { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    // Navigation properties
    public virtual Role Role { get; private set; } = null!;
    public virtual Permission Permission { get; private set; } = null!;

    private RolePermission() { } // EF Core constructor

    public RolePermission(int roleId, int permissionId, string grantedBy = "")
    {
        RoleId = roleId;
        PermissionId = permissionId;
        GrantedAt = DateTime.UtcNow;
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

    public bool IsValid()
    {
        return IsActive && Role.IsActive && Permission.IsActive;
    }
}
