using DoHospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DoHospital.Infrastructure.Data;

public class DoHospitalDbContext : DbContext
{
    public DoHospitalDbContext(DbContextOptions<DoHospitalDbContext> options) : base(options)
    {
    }

    public DbSet<Patient> Patients { get; set; } = null!;
    public DbSet<Appointment> Appointments { get; set; } = null!;
    public DbSet<MedicalRecord> MedicalRecords { get; set; } = null!;
    public DbSet<Admission> Admissions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.PatientNumber).IsRequired();
            entity.HasIndex(p => p.PatientNumber).IsUnique();
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasOne(a => a.Patient).WithMany(p => p.Appointments).HasForeignKey(a => a.PatientId);
        });

        modelBuilder.Entity<MedicalRecord>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.HasOne(m => m.Patient).WithMany(p => p.MedicalRecords).HasForeignKey(m => m.PatientId);
        });

        modelBuilder.Entity<Admission>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasOne(a => a.Patient).WithMany(p => p.Admissions).HasForeignKey(a => a.PatientId);
        });
    }
}
