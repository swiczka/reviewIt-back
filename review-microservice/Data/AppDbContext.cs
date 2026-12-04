using Microsoft.EntityFrameworkCore;
using review_microservice.Models;

namespace review_microservice.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Review> Reviews { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Jedna recenzja albumu na użytkownika - pilnowane przez bazę, także przy równoległych zapytaniach
            modelBuilder.Entity<Review>()
                .HasIndex(r => new { r.AppUserId, r.AlbumId })
                .IsUnique();
        }
    }
}
