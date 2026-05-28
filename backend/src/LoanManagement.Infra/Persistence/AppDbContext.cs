using LoanManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Infra.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Amount)
                  .HasPrecision(18, 2)
                  .IsRequired();

            entity.Property(e => e.CurrentBalance)
                  .HasPrecision(18, 2)
                  .IsRequired();

            entity.Property(e => e.ApplicantName)
                  .HasMaxLength(200)
                  .IsRequired();

            entity.Property(e => e.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.Username).IsUnique();

            entity.Property(e => e.Username)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.PasswordHash)
                  .HasMaxLength(500)
                  .IsRequired();

            entity.Property(e => e.Role)
                  .HasMaxLength(50)
                  .IsRequired();

            entity.Property(e => e.CreatedAt).IsRequired();
        });
    }
}
