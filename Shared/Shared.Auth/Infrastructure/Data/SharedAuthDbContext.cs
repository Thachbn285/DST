using Microsoft.EntityFrameworkCore;
using Shared.Auth.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Shared.Auth.Infrastructure.Data;

public class SharedAuthDbContext : IdentityDbContext
{
    public SharedAuthDbContext(DbContextOptions<SharedAuthDbContext> options) : base(options)
    {
    }

    // Custom User Management
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<UserPermission> UserPermissions { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }

    // Session and Security
    public DbSet<UserSession> UserSessions { get; set; }
    public DbSet<UserLoginHistory> UserLoginHistories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.ProfilePicture).HasMaxLength(500);
            entity.Property(e => e.TwoFactorSecret).HasMaxLength(500);
            entity.Property(e => e.RefreshToken).HasMaxLength(500);
            entity.Property(e => e.SecurityStamp).IsRequired().HasMaxLength(500);
            entity.Property(e => e.ProjectData).HasMaxLength(2000);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.FailedLoginAttempts).HasDefaultValue(0);
            entity.Property(e => e.TwoFactorEnabled).HasDefaultValue(false);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.RefreshToken);
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.LastLogin);
        });

        // Configure Role entity
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Permissions).HasMaxLength(2000);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Level).HasDefaultValue(0);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.Level);
        });

        // Configure Permission entity
        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Module).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Level).HasDefaultValue(0);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.Module);
            entity.HasIndex(e => e.Action);
            entity.HasIndex(e => e.IsActive);
        });

        // Configure UserRole entity
        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AssignedBy).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.RoleId);
            entity.HasIndex(e => e.ExpiresAt);
            entity.HasIndex(e => e.IsActive);

            // Unique constraint on user-role combination
            entity.HasIndex(e => new { e.UserId, e.RoleId }).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure UserPermission entity
        modelBuilder.Entity<UserPermission>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.GrantedBy).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.PermissionId);
            entity.HasIndex(e => e.ExpiresAt);
            entity.HasIndex(e => e.IsActive);

            // Unique constraint on user-permission combination
            entity.HasIndex(e => new { e.UserId, e.PermissionId }).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserPermissions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Permission)
                .WithMany(p => p.UserPermissions)
                .HasForeignKey(e => e.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure RolePermission entity
        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.GrantedBy).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.HasIndex(e => e.RoleId);
            entity.HasIndex(e => e.PermissionId);
            entity.HasIndex(e => e.IsActive);

            // Unique constraint on role-permission combination
            entity.HasIndex(e => new { e.RoleId, e.PermissionId }).IsUnique();

            entity.HasOne(e => e.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(e => e.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure UserSession entity
        modelBuilder.Entity<UserSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SessionToken).IsRequired().HasMaxLength(500);
            entity.Property(e => e.RefreshToken).IsRequired().HasMaxLength(500);
            entity.Property(e => e.IpAddress).IsRequired().HasMaxLength(45);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.Property(e => e.DeviceInfo).HasMaxLength(500);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.HasIndex(e => e.SessionToken).IsUnique();
            entity.HasIndex(e => e.RefreshToken);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.ExpiresAt);
            entity.HasIndex(e => e.IsActive);

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserSessions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure UserLoginHistory entity
        modelBuilder.Entity<UserLoginHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.IpAddress).IsRequired().HasMaxLength(45);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.Property(e => e.FailureReason).HasMaxLength(500);
            entity.Property(e => e.DeviceInfo).HasMaxLength(500);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.Browser).HasMaxLength(100);
            entity.Property(e => e.Platform).HasMaxLength(100);
            entity.Property(e => e.IsMobile).HasDefaultValue(false);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.LoginTime);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.IpAddress);

            entity.HasOne(e => e.User)
                .WithMany(u => u.LoginHistory)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed default permissions
        var permissions = new[]
        {
            new Permission(DefaultPermissions.UserCreate, "Create users", "user", "create", 1),
            new Permission(DefaultPermissions.UserRead, "Read users", "user", "read", 1),
            new Permission(DefaultPermissions.UserUpdate, "Update users", "user", "update", 2),
            new Permission(DefaultPermissions.UserDelete, "Delete users", "user", "delete", 3),
            new Permission(DefaultPermissions.UserManage, "Manage users", "user", "manage", 4),
            
            new Permission(DefaultPermissions.RoleCreate, "Create roles", "role", "create", 3),
            new Permission(DefaultPermissions.RoleRead, "Read roles", "role", "read", 1),
            new Permission(DefaultPermissions.RoleUpdate, "Update roles", "role", "update", 3),
            new Permission(DefaultPermissions.RoleDelete, "Delete roles", "role", "delete", 4),
            new Permission(DefaultPermissions.RoleManage, "Manage roles", "role", "manage", 5),
            
            new Permission(DefaultPermissions.SystemConfig, "Configure system", "system", "config", 5),
            new Permission(DefaultPermissions.SystemMonitor, "Monitor system", "system", "monitor", 4),
            new Permission(DefaultPermissions.SystemBackup, "Backup system", "system", "backup", 5),
            new Permission(DefaultPermissions.SystemLogs, "View system logs", "system", "logs", 4),
            
            new Permission(DefaultPermissions.ProjectAdmin, "Project administration", "project", "admin", 4),
            new Permission(DefaultPermissions.ProjectManage, "Project management", "project", "manage", 3),
            new Permission(DefaultPermissions.ProjectRead, "Read project data", "project", "read", 1),
            
            new Permission(DefaultPermissions.EcommerceProducts, "Manage ecommerce products", "ecommerce", "products", 2),
            new Permission(DefaultPermissions.EcommerceOrders, "Manage ecommerce orders", "ecommerce", "orders", 2),
            new Permission(DefaultPermissions.EcommerceCustomers, "Manage ecommerce customers", "ecommerce", "customers", 3),
            new Permission(DefaultPermissions.EcommerceInventory, "Manage ecommerce inventory", "ecommerce", "inventory", 2),
            
            new Permission(DefaultPermissions.GymMembers, "Manage gym members", "gym", "members", 2),
            new Permission(DefaultPermissions.GymTrainers, "Manage gym trainers", "gym", "trainers", 3),
            new Permission(DefaultPermissions.GymClasses, "Manage gym classes", "gym", "classes", 2),
            new Permission(DefaultPermissions.GymEquipment, "Manage gym equipment", "gym", "equipment", 2),
            
            new Permission(DefaultPermissions.LibraryBooks, "Manage library books", "library", "books", 2),
            new Permission(DefaultPermissions.LibraryMembers, "Manage library members", "library", "members", 2),
            new Permission(DefaultPermissions.LibraryLoans, "Manage library loans", "library", "loans", 2),
            new Permission(DefaultPermissions.LibraryCatalog, "Manage library catalog", "library", "catalog", 1)
        };

        modelBuilder.Entity<Permission>().HasData(permissions);

        // Seed default roles
        var roles = new[]
        {
            new Role(DefaultRoles.SuperAdmin, "Super Administrator with all permissions", DefaultRoles.RoleLevels[DefaultRoles.SuperAdmin]),
            new Role(DefaultRoles.Admin, "Administrator with most permissions", DefaultRoles.RoleLevels[DefaultRoles.Admin]),
            new Role(DefaultRoles.Manager, "Manager with moderate permissions", DefaultRoles.RoleLevels[DefaultRoles.Manager]),
            new Role(DefaultRoles.Employee, "Employee with basic permissions", DefaultRoles.RoleLevels[DefaultRoles.Employee]),
            new Role(DefaultRoles.Member, "Regular member", DefaultRoles.RoleLevels[DefaultRoles.Member]),
            new Role(DefaultRoles.Guest, "Guest with minimal permissions", DefaultRoles.RoleLevels[DefaultRoles.Guest])
        };

        modelBuilder.Entity<Role>().HasData(roles);

        // Seed role permissions
        var rolePermissions = new List<RolePermission>();
        var allPermissions = permissions.ToList();
        var allRoles = roles.ToList();

        // Super Admin gets all permissions
        var superAdminRole = allRoles.First(r => r.Name == DefaultRoles.SuperAdmin);
        foreach (var permission in allPermissions)
        {
            rolePermissions.Add(new RolePermission(superAdminRole.Id, permission.Id, "System"));
        }

        // Admin gets most permissions (except system config)
        var adminRole = allRoles.First(r => r.Name == DefaultRoles.Admin);
        foreach (var permission in allPermissions.Where(p => p.Level <= 4))
        {
            rolePermissions.Add(new RolePermission(adminRole.Id, permission.Id, "System"));
        }

        // Manager gets moderate permissions
        var managerRole = allRoles.First(r => r.Name == DefaultRoles.Manager);
        foreach (var permission in allPermissions.Where(p => p.Level <= 3))
        {
            rolePermissions.Add(new RolePermission(managerRole.Id, permission.Id, "System"));
        }

        // Employee gets basic permissions
        var employeeRole = allRoles.First(r => r.Name == DefaultRoles.Employee);
        foreach (var permission in allPermissions.Where(p => p.Level <= 2))
        {
            rolePermissions.Add(new RolePermission(employeeRole.Id, permission.Id, "System"));
        }

        // Member gets read permissions
        var memberRole = allRoles.First(r => r.Name == DefaultRoles.Member);
        foreach (var permission in allPermissions.Where(p => p.Level <= 1))
        {
            rolePermissions.Add(new RolePermission(memberRole.Id, permission.Id, "System"));
        }

        modelBuilder.Entity<RolePermission>().HasData(rolePermissions);

        // Seed default admin user
        var adminUser = new User("admin", "admin@sharedauth.com", "AQAAAAEAACcQAAAAEAJ+g7m8k8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v8v", "System", "Administrator");
        adminUser.VerifyEmail();
        adminUser.UpdateLastLogin();

        modelBuilder.Entity<User>().HasData(adminUser);

        // Assign admin role to admin user
        modelBuilder.Entity<UserRole>().HasData(new UserRole(adminUser.Id, superAdminRole.Id, "System"));
    }
}
