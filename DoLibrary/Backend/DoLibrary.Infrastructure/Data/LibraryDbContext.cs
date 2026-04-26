using Microsoft.EntityFrameworkCore;
using DoLibrary.Domain.Entities;

namespace DoLibrary.Infrastructure.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Borrowing> Borrowings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Book configuration
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Author).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ISBN).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.ISBN).IsUnique();
        });

        // Member configuration
        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Borrowing configuration
        modelBuilder.Entity<Borrowing>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LateFee).HasColumnType("decimal(10,2)");
            
            entity.HasOne(e => e.Book)
                .WithMany(b => b.Borrowings)
                .HasForeignKey(e => e.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Member)
                .WithMany(m => m.Borrowings)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed sample books
        var books = new[]
        {
            new Book("The Great Gatsby", "F. Scott Fitzgerald", "978-0-7432-7356-5", "A classic American novel", new DateTime(1925, 4, 10), 5, "Fiction")
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111")
            },
            new Book("To Kill a Mockingbird", "Harper Lee", "978-0-06-112008-4", "A novel about racial injustice", new DateTime(1960, 7, 11), 3, "Fiction")
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222")
            },
            new Book("Clean Code", "Robert C. Martin", "978-0-13-235088-4", "A handbook of agile software craftsmanship", new DateTime(2008, 8, 1), 10, "Technology")
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333")
            }
        };

        // Seed sample members
        var members = new[]
        {
            new Member("John", "Doe", "john.doe@example.com", "555-0101")
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa")
            },
            new Member("Jane", "Smith", "jane.smith@example.com", "555-0102")
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb")
            }
        };

        modelBuilder.Entity<Book>().HasData(books);
        modelBuilder.Entity<Member>().HasData(members);
    }
}
