using Microsoft.EntityFrameworkCore;
using DoGym.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace DoGym.Infrastructure.Data;

public class DoGymDbContext : IdentityDbContext
{
    public DoGymDbContext(DbContextOptions<DoGymDbContext> options) : base(options)
    {
    }

    // Gym Core Entities
    public DbSet<Member> Members { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<GymClass> GymClasses { get; set; }
    public DbSet<Equipment> Equipment { get; set; }

    // Booking and Scheduling
    public DbSet<ClassBooking> ClassBookings { get; set; }
    public DbSet<ClassSchedule> ClassSchedules { get; set; }
    public DbSet<PersonalTrainingSession> PersonalTrainingSessions { get; set; }

    // Membership and Payments
    public DbSet<MemberMembership> MemberMemberships { get; set; }
    public DbSet<Payment> Payments { get; set; }

    // Tracking and Analytics
    public DbSet<WorkoutLog> WorkoutLogs { get; set; }
    public DbSet<EquipmentUsage> EquipmentUsages { get; set; }
    public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; }

    // Trainer Management
    public DbSet<TrainerAvailability> TrainerAvailabilities { get; set; }
    public DbSet<TrainerRating> TrainerRatings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Member Configuration
        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.EmergencyContactName).HasMaxLength(100);
            entity.Property(e => e.EmergencyContactPhone).HasMaxLength(20);
            entity.Property(e => e.MedicalConditions).HasMaxLength(1000);
            entity.Property(e => e.FitnessGoals).HasMaxLength(1000);
            entity.Property(e => e.ProfilePicture).HasMaxLength(500);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.PhoneNumber);
            entity.Property(e => e.MembershipType).HasConversion<string>();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        // Trainer Configuration
        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Specialization).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Bio).HasMaxLength(2000);
            entity.Property(e => e.ProfilePicture).HasMaxLength(500);
            entity.Property(e => e.Certifications).HasMaxLength(1000);
            entity.Property(e => e.Education).HasMaxLength(1000);
            entity.Property(e => e.Languages).HasMaxLength(500);
            entity.Property(e => e.HourlyRate).HasPrecision(18, 2);
            entity.Property(e => e.YearsOfExperience).HasDefaultValue(0);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.IsAvailable).HasDefaultValue(true);
        });

        // GymClass Configuration
        modelBuilder.Entity<GymClass>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Room).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Equipment).HasMaxLength(1000);
            entity.Property(e => e.Requirements).HasMaxLength(1000);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.Property(e => e.MaxCapacity).HasDefaultValue(20);
            entity.Property(e => e.CurrentCapacity).HasDefaultValue(0);
            entity.Property(e => e.IsRecurring).HasDefaultValue(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ClassType).HasConversion<string>();
            entity.Property(e => e.DayOfWeek).HasConversion<string>();
            entity.HasIndex(e => e.ClassType);
            entity.HasIndex(e => e.DayOfWeek);
            entity.HasIndex(e => e.TrainerId);
        });

        // Equipment Configuration
        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.Model).HasMaxLength(100);
            entity.Property(e => e.SerialNumber).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Location).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Room).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.PurchasePrice).HasPrecision(18, 2);
            entity.Property(e => e.Specifications).HasMaxLength(2000);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.PurchaseDate).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.MaintenanceIntervalDays).HasDefaultValue(30);
            entity.Property(e => e.IsAvailable).HasDefaultValue(true);
            entity.HasIndex(e => e.SerialNumber).IsUnique();
            entity.HasIndex(e => e.EquipmentType);
            entity.HasIndex(e => e.Location);
            entity.HasIndex(e => e.Status);
            entity.Property(e => e.EquipmentType).HasConversion<string>();
            entity.Property(e => e.Status).HasConversion<string>();
        });

        // ClassBooking Configuration
        modelBuilder.Entity<ClassBooking>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
            entity.Property(e => e.CancellationReason).HasMaxLength(500);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.AmountPaid).HasPrecision(18, 2);
            entity.Property(e => e.IsPaid).HasDefaultValue(false);
            entity.Property(e => e.Status).HasConversion<string>();
            entity.HasIndex(e => e.MemberId);
            entity.HasIndex(e => e.GymClassId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.ClassDate);
        });

        // PersonalTrainingSession Configuration
        modelBuilder.Entity<PersonalTrainingSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.FocusAreas).HasMaxLength(1000);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.TrainerNotes).HasMaxLength(1000);
            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.Property(e => e.DurationMinutes).HasDefaultValue(60);
            entity.Property(e => e.IsPaid).HasDefaultValue(false);
            entity.Property(e => e.CancellationReason).HasMaxLength(500);
            entity.Property(e => e.RescheduleReason).HasMaxLength(500);
            entity.Property(e => e.Status).HasConversion<string>();
            entity.HasIndex(e => e.MemberId);
            entity.HasIndex(e => e.TrainerId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.ScheduledDate);
        });

        // Payment Configuration
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
            entity.Property(e => e.TransactionId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.Status).HasConversion<string>();
            entity.Property(e => e.PaymentType).HasConversion<string>();
            entity.HasIndex(e => e.TransactionId).IsUnique();
            entity.HasIndex(e => e.MemberId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.PaymentType);
        });

        // WorkoutLog Configuration
        modelBuilder.Entity<WorkoutLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Exercises).HasMaxLength(2000);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.EquipmentUsed).HasMaxLength(1000);
            entity.Property(e => e.FocusAreas).HasMaxLength(1000);
            entity.Property(e => e.CaloriesBurned).HasPrecision(18, 2);
            entity.Property(e => e.IntensityLevel).HasDefaultValue(5);
            entity.Property(e => e.IsPersonalTraining).HasDefaultValue(false);
            entity.Property(e => e.WorkoutType).HasConversion<string>();
            entity.HasIndex(e => e.MemberId);
            entity.HasIndex(e => e.TrainerId);
            entity.HasIndex(e => e.WorkoutDate);
            entity.HasIndex(e => e.WorkoutType);
        });

        // EquipmentUsage Configuration
        modelBuilder.Entity<EquipmentUsage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.UserType).HasConversion<string>();
            entity.Property(e => e.UsageType).HasConversion<string>();
            entity.HasIndex(e => e.EquipmentId);
            entity.HasIndex(e => e.UsageDate);
        });

        // MaintenanceRecord Configuration
        modelBuilder.Entity<MaintenanceRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Cost).HasPrecision(18, 2);
            entity.Property(e => e.PerformedBy).HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.PartsReplaced).HasMaxLength(1000);
            entity.Property(e => e.Vendor).HasMaxLength(100);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(100);
            entity.Property(e => e.IsScheduledMaintenance).HasDefaultValue(false);
            entity.Property(e => e.MaintenanceType).HasConversion<string>();
            entity.HasIndex(e => e.EquipmentId);
            entity.HasIndex(e => e.MaintenanceDate);
        });

        // Configure relationships
        modelBuilder.Entity<ClassBooking>()
            .HasOne(cb => cb.Member)
            .WithMany(m => m.ClassBookings)
            .HasForeignKey(cb => cb.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ClassBooking>()
            .HasOne(cb => cb.GymClass)
            .WithMany(gc => gc.Bookings)
            .HasForeignKey(cb => cb.GymClassId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PersonalTrainingSession>()
            .HasOne(pts => pts.Member)
            .WithMany(m => m.PersonalTrainingSessions)
            .HasForeignKey(pts => pts.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PersonalTrainingSession>()
            .HasOne(pts => pts.Trainer)
            .WithMany(t => t.PersonalTrainingSessions)
            .HasForeignKey(pts => pts.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GymClass>()
            .HasOne(gc => gc.Trainer)
            .WithMany(t => t.Classes)
            .HasForeignKey(gc => gc.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Member)
            .WithMany(m => m.Payments)
            .HasForeignKey(p => p.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkoutLog>()
            .HasOne(wl => wl.Member)
            .WithMany(m => m.WorkoutLogs)
            .HasForeignKey(wl => wl.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkoutLog>()
            .HasOne(wl => wl.Trainer)
            .WithMany(t => t.PersonalTrainingSessions)
            .HasForeignKey(wl => wl.TrainerId)
            .OnDelete(DeleteBehavior.SetNull);

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed initial data for testing
        var adminUser = new Member("Admin", "User", "admin@dogym.com", "1234567890", 
            DateTime.Now.AddYears(-30), "123 Admin St", "Admin City", "Admin State", "12345",
            "Admin Contact", "0987654321", MembershipType.VIP, DateTime.Now.AddYears(-1), DateTime.Now.AddYears(1));
        adminUser.PromoteToAdmin(); // Assuming there's a method to set admin role

        modelBuilder.Entity<Member>().HasData(adminUser);

        // Seed sample trainer
        var trainer = new Trainer("John", "Smith", "john.smith@dogym.com", "1234567890",
            "Personal Training", "10+ years of experience in fitness training", DateTime.Now.AddYears(-5),
            75.00m, "NASM, ACE Certified", 10, "Bachelor's in Exercise Science", "English, Spanish");
        
        modelBuilder.Entity<Trainer>().HasData(trainer);

        // Seed sample equipment
        var treadmill = new Equipment("Treadmill Pro", "Commercial grade treadmill", EquipmentType.Cardio,
            "Life Fitness", "T95", "TM001", DateTime.Now.AddYears(-2), 3500.00m,
            "Cardio Area", "Room 1", 30, "Commercial treadmill with heart rate monitoring");
        
        modelBuilder.Entity<Equipment>().HasData(treadmill);

        // Seed sample class
        var yogaClass = new GymClass("Morning Yoga", "Relaxing morning yoga session", ClassType.Yoga,
            20, DateTime.Now.AddHours(-1), DateTime.Now.AddHours(1), DayOfWeek.Monday, true,
            15.00m, "Studio A", "Yoga mats, blocks, straps", "Beginner friendly, bring water", trainer.Id);
        
        modelBuilder.Entity<GymClass>().HasData(yogaClass);
    }
}
