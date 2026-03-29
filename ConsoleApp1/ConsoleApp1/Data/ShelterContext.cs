using Microsoft.EntityFrameworkCore;
using ConsoleApp1.Models;

namespace ConsoleApp1.Data
{
    public class ShelterContext : DbContext
    {
        public ShelterContext()
        {
        }

        public ShelterContext(DbContextOptions<ShelterContext> options)
            : base(options)
        {
        }

        public DbSet<Dog> Dogs { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Movie> Movies { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // using a local file-based SQLite database
                optionsBuilder.UseSqlite("Data Source=shelter.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(eb =>
            {
                eb.HasKey(u => u.Id);
                eb.Property(u => u.Name).IsRequired().HasMaxLength(200);
                eb.Property(u => u.Login).IsRequired().HasMaxLength(100);
                eb.HasIndex(u => u.Login).IsUnique();
                eb.Property(u => u.Password).IsRequired();
            });

            modelBuilder.Entity<Movie>(eb =>
            {
                eb.HasKey(m => m.Id);
                eb.Property(m => m.Title).IsRequired().HasMaxLength(50);
                eb.Property(m => m.Year).IsRequired();
                eb.Property(m => m.Description).HasMaxLength(1000);
                eb.Property(m => m.AddedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                eb.HasOne(m => m.User)
                    .WithMany(u => u.Movies)
                    .HasForeignKey(m => m.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Title>(eb =>
            {
                eb.HasKey(t => t.Id);
                eb.Property(t => t.Name).IsRequired().HasMaxLength(200);
                eb.Property(t => t.Duration).IsRequired();
            });
        }
    }
}
