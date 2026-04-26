namespace AuthService.Domain.Entities;

public class Permission : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Module { get; private set; } = string.Empty;
    public string Action { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public int Level { get; private set; }

    // Navigation properties
    public virtual ICollection<RolePermission> RolePermissions { get; private set; } = new List<RolePermission>();
    public virtual ICollection<UserPermission> UserPermissions { get; private set; } = new List<UserPermission>();

    private Permission() { } // EF Core constructor

    public Permission(string name, string description, string module, string action, int level = 0)
    {
        Name = name;
        Description = description;
        Module = module;
        Action = action;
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

    public string GetFullName()
    {
        return $"{Module}.{Action}";
    }
}

public static class DefaultPermissions
{
    // User Management
    public const string UserCreate = "user.create";
    public const string UserRead = "user.read";
    public const string UserUpdate = "user.update";
    public const string UserDelete = "user.delete";
    public const string UserManage = "user.manage";

    // Role Management
    public const string RoleCreate = "role.create";
    public const string RoleRead = "role.read";
    public const string RoleUpdate = "role.update";
    public const string RoleDelete = "role.delete";
    public const string RoleManage = "role.manage";

    // System Administration
    public const string SystemConfig = "system.config";
    public const string SystemMonitor = "system.monitor";
    public const string SystemBackup = "system.backup";
    public const string SystemLogs = "system.logs";

    // Project-specific permissions
    public const string ProjectAdmin = "project.admin";
    public const string ProjectManage = "project.manage";
    public const string ProjectRead = "project.read";

    // Ecommerce specific
    public const string EcommerceProducts = "ecommerce.products";
    public const string EcommerceOrders = "ecommerce.orders";
    public const string EcommerceCustomers = "ecommerce.customers";
    public const string EcommerceInventory = "ecommerce.inventory";

    // Gym specific
    public const string GymMembers = "gym.members";
    public const string GymTrainers = "gym.trainers";
    public const string GymClasses = "gym.classes";
    public const string GymEquipment = "gym.equipment";

    // Library specific
    public const string LibraryBooks = "library.books";
    public const string LibraryMembers = "library.members";
    public const string LibraryLoans = "library.loans";
    public const string LibraryCatalog = "library.catalog";

    public static readonly Dictionary<string, string[]> PermissionGroups = new()
    {
        ["user"] = new[] { UserCreate, UserRead, UserUpdate, UserDelete },
        ["role"] = new[] { RoleCreate, RoleRead, RoleUpdate, RoleDelete },
        ["system"] = new[] { SystemConfig, SystemMonitor, SystemBackup, SystemLogs },
        ["ecommerce"] = new[] { EcommerceProducts, EcommerceOrders, EcommerceCustomers, EcommerceInventory },
        ["gym"] = new[] { GymMembers, GymTrainers, GymClasses, GymEquipment },
        ["library"] = new[] { LibraryBooks, LibraryMembers, LibraryLoans, LibraryCatalog }
    };
}
