using DocumentManagerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagerApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<Document> Documents => Set<Document>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).IsRequired();
                entity.Property(x => x.Username).IsRequired().HasMaxLength(100);
                entity.Property(x => x.PasswordHash).IsRequired();
                entity.Property(x => x.Role).IsRequired().HasMaxLength(20);
                entity.Property(x => x.CreatedAt).IsRequired();
                entity.HasIndex(x => x.Username).IsUnique();
            });

            modelBuilder.Entity<Document>(entity =>
            {
                entity.ToTable("Documents");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Title).IsRequired().HasMaxLength(100);
                entity.Property(x => x.Content).IsRequired().HasMaxLength(5000);
                entity.Property(x => x.IsPublic).IsRequired();
                entity.Property(x => x.IsDeleted).IsRequired();
                entity.Property(x => x.OwnerId).IsRequired();
                entity.Property(x => x.CreatedAt).IsRequired();

                entity.HasOne(x => x.Owner)
                    .WithMany(x => x.Documents)
                    .HasForeignKey(x => x.OwnerId);

                entity.HasQueryFilter(x => !x.IsDeleted);
                entity.HasIndex(x => x.OwnerId);
            });
        }
    }
}
