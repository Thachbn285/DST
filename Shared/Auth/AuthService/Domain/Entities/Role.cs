namespace AuthService.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public int Level { get; private set; } // Role hierarchy level
    public string Permissions { get; private set; } = string.Empty; // JSON array of permission names

    // Navigation properties
    public virtual ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();
    public virtual ICollection<RolePermission> RolePermissions { get; private set; } = new List<RolePermission>();

    private Role() { } // EF Core constructor

    public Role(string name, string description, int level = 0)
    {
        Name = name;
        Description = description;
        Level = level;
        IsActive = true;
    }

    public void UpdateDetails(string description, int level)
    {
        Description = description;
        Level = level;
        UpdateTimestamp();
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

    public void UpdatePermissions(string permissions)
    {
        Permissions = permissions;
        UpdateTimestamp();
    }

    public List<string> GetPermissionList()
    {
        if (string.IsNullOrEmpty(Permissions))
            return new List<string>();

        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<List<string>>(Permissions) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }

    public void SetPermissionList(List<string> permissions)
    {
        try
        {
            Permissions = System.Text.Json.JsonSerializer.Serialize(permissions);
            UpdateTimestamp();
        }
        catch
        {
            // Handle serialization error
        }
    }

    public bool HasPermission(string permission)
    {
        return GetPermissionList().Contains(permission);
    }
}

public static class DefaultRoles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Employee = "Employee";
    public const string Member = "Member";
    public const string Guest = "Guest";

    public static readonly Dictionary<string, int> RoleLevels = new()
    {
        { Guest, 0 },
        { Member, 1 },
        { Employee, 2 },
        { Manager, 3 },
        { Admin, 4 },
        { SuperAdmin, 5 }
    };
}
