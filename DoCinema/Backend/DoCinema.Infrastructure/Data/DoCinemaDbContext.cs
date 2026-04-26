using Microsoft.EntityFrameworkCore;
using DoCinema.Domain.Entities;

namespace DoCinema.Infrastructure.Data
{
    public class DoCinemaDbContext(DbContextOptions<DoCinemaDbContext> options) : DbContext(options)
    {
        public DbSet<Movie> Movies { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Watchlist> Watchlists { get; set; }
        public DbSet<WatchlistItem> WatchlistItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Movie entity configuration
            modelBuilder.Entity<Movie>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title)
                    .HasConversion(
                        v => v.Value,
                        v => new DoCinema.Domain.ValueObjects.MovieTitle(v))
                    .IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.Genre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Director).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Cast).HasMaxLength(500);
                entity.Property(e => e.PosterUrl).HasMaxLength(500);
                entity.Property(e => e.TrailerUrl).HasMaxLength(500);
                entity.Property(e => e.Rating)
                    .HasConversion(
                        v => v.Value,
                        v => new DoCinema.Domain.ValueObjects.Rating(v))
                    .HasPrecision(3, 2);
                entity.Property(e => e.Status).HasConversion<string>();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasMany(e => e.Reviews)
                    .WithOne(r => r.Movie)
                    .HasForeignKey(r => r.MovieId);
            });

            // User entity configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(20);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasMany(e => e.Watchlists)
                    .WithOne(w => w.User)
                    .HasForeignKey(w => w.UserId);
                entity.HasMany(e => e.Reviews)
                    .WithOne(r => r.User)
                    .HasForeignKey(r => r.UserId);
            });

            // Review entity configuration
            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Rating)
                    .HasConversion(
                        v => v.Value,
                        v => new DoCinema.Domain.ValueObjects.Rating(v))
                    .HasPrecision(3, 2);
                entity.Property(e => e.Comment).HasMaxLength(1000);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasOne(r => r.User)
                    .WithMany(u => u.Reviews)
                    .HasForeignKey(r => r.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(r => r.Movie)
                    .WithMany(m => m.Reviews)
                    .HasForeignKey(r => r.MovieId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => new { e.UserId, e.MovieId }).IsUnique();
            });

            // Watchlist entity configuration
            modelBuilder.Entity<Watchlist>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasOne(w => w.User)
                    .WithMany(u => u.Watchlists)
                    .HasForeignKey(w => w.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(w => w.Items)
                    .WithOne(i => i.Watchlist)
                    .HasForeignKey(i => i.WatchlistId);
            });

            // WatchlistItem entity configuration
            modelBuilder.Entity<WatchlistItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Notes).HasMaxLength(500);
                entity.Property(e => e.AddedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasOne(i => i.Watchlist)
                    .WithMany(w => w.Items)
                    .HasForeignKey(i => i.WatchlistId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(i => i.Movie)
                    .WithMany()
                    .HasForeignKey(i => i.MovieId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => new { e.WatchlistId, e.MovieId }).IsUnique();
            });

            // Seed data
            // SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Movies
            var movies = new[]
            {
                new
                {
                    Id = 1,
                    Title = "Avengers: Endgame",
                    Description = "After the devastating events of Avengers: Infinity War, the universe is in ruins. With the help of remaining allies, the Avengers assemble once more in order to reverse Thanos' actions and restore balance to the universe.",
                    Genre = "Action, Adventure, Sci-Fi",
                    ReleaseYear = 2019,
                    Director = "Anthony Russo, Joe Russo",
                    Cast = "Robert Downey Jr., Chris Evans, Mark Ruffalo, Chris Hemsworth, Scarlett Johansson, Jeremy Renner",
                    DurationMinutes = 181,
                    PosterUrl = "https://example.com/avengers-poster.jpg",
                    TrailerUrl = "https://example.com/avengers-trailer.mp4",
                    Rating = 4.8m,
                    TotalRatings = 1250,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new
                {
                    Id = 2,
                    Title = "The Shawshank Redemption",
                    Description = "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.",
                    Genre = "Drama",
                    ReleaseYear = 1994,
                    Director = "Frank Darabont",
                    Cast = "Tim Robbins, Morgan Freeman, Bob Gunton",
                    DurationMinutes = 142,
                    PosterUrl = "https://example.com/shawshank-poster.jpg",
                    TrailerUrl = "https://example.com/shawshank-trailer.mp4",
                    Rating = 4.9m,
                    TotalRatings = 890,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new
                {
                    Id = 3,
                    Title = "The Godfather",
                    Description = "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.",
                    Genre = "Crime, Drama",
                    ReleaseYear = 1972,
                    Director = "Francis Ford Coppola",
                    Cast = "Marlon Brando, Al Pacino, James Caan",
                    DurationMinutes = 175,
                    PosterUrl = "https://example.com/godfather-poster.jpg",
                    TrailerUrl = "https://example.com/godfather-trailer.mp4",
                    Rating = 4.7m,
                    TotalRatings = 756,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new
                {
                    Id = 4,
                    Title = "The Dark Knight",
                    Description = "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.",
                    Genre = "Action, Crime, Drama",
                    ReleaseYear = 2008,
                    Director = "Christopher Nolan",
                    Cast = "Christian Bale, Heath Ledger, Aaron Eckhart",
                    DurationMinutes = 152,
                    PosterUrl = "https://example.com/darkknight-poster.jpg",
                    TrailerUrl = "https://example.com/darkknight-trailer.mp4",
                    Rating = 4.6m,
                    TotalRatings = 1023,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new
                {
                    Id = 5,
                    Title = "Pulp Fiction",
                    Description = "The lives of two mob hitmen, a boxer, a gangster and his wife, and a pair of diner bandits intertwine in four tales of violence and redemption.",
                    Genre = "Crime, Drama",
                    ReleaseYear = 1994,
                    Director = "Quentin Tarantino",
                    Cast = "John Travolta, Uma Thurman, Samuel L. Jackson",
                    DurationMinutes = 154,
                    PosterUrl = "https://example.com/pulpfiction-poster.jpg",
                    TrailerUrl = "https://example.com/pulpfiction-trailer.mp4",
                    Rating = 4.5m,
                    TotalRatings = 678,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new
                {
                    Id = 6,
                    Title = "Forrest Gump",
                    Description = "The presidencies of Kennedy and Johnson, the Vietnam War, the Watergate scandal and other historical events unfold from the perspective of an Alabama man with an IQ of 75, whose only desire is to be reunited with his childhood sweetheart.",
                    Genre = "Drama, Romance",
                    ReleaseYear = 1994,
                    Director = "Robert Zemeckis",
                    Cast = "Tom Hanks, Robin Wright, Gary Sinise",
                    DurationMinutes = 142,
                    PosterUrl = "https://example.com/forrestgump-poster.jpg",
                    TrailerUrl = "https://example.com/forrestgump-trailer.mp4",
                    Rating = 4.4m,
                    TotalRatings = 834,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new
                {
                    Id = 7,
                    Title = "Inception",
                    Description = "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
                    Genre = "Action, Sci-Fi, Thriller",
                    ReleaseYear = 2010,
                    Director = "Christopher Nolan",
                    Cast = "Leonardo DiCaprio, Joseph Gordon-Levitt, Elliot Page",
                    DurationMinutes = 148,
                    PosterUrl = "https://example.com/inception-poster.jpg",
                    TrailerUrl = "https://example.com/inception-trailer.mp4",
                    Rating = 4.3m,
                    TotalRatings = 945,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new
                {
                    Id = 8,
                    Title = "The Matrix",
                    Description = "A computer hacker learns from mysterious rebels about the true nature of his reality and his role in the war against its controllers.",
                    Genre = "Action, Sci-Fi",
                    ReleaseYear = 1999,
                    Director = "Lana Wachowski, Lilly Wachowski",
                    Cast = "Keanu Reeves, Laurence Fishburne, Carrie-Anne Moss",
                    DurationMinutes = 136,
                    PosterUrl = "https://example.com/matrix-poster.jpg",
                    TrailerUrl = "https://example.com/matrix-trailer.mp4",
                    Rating = 4.2m,
                    TotalRatings = 712,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            modelBuilder.Entity<Movie>().HasData(movies);
        }
    }
}
