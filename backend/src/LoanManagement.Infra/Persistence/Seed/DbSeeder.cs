using LoanManagement.App.Interfaces;
using LoanManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LoanManagement.Infra.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAdminUserAsync(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        string username,
        string password,
        ILogger logger)
    {
        await context.Database.EnsureCreatedAsync();

        var normalized = username.Trim().ToLowerInvariant();
        if (await context.Users.AnyAsync(u => u.Username == normalized))
        {
            logger.LogInformation("Admin user already present. Skipping user seed.");
            return;
        }

        var admin = User.Create(username, passwordHasher.Hash(password), role: "Admin");
        await context.Users.AddAsync(admin);
        await context.SaveChangesAsync();

        logger.LogInformation("Seeded admin user {Username}.", admin.Username);
    }

    public static async Task SeedAsync(AppDbContext context, ILogger logger)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Loans.AnyAsync())
        {
            logger.LogInformation("Database already seeded. Skipping.");
            return;
        }

        logger.LogInformation("Seeding database with sample loan data...");

        var loans = new[]
        {
            CreateSeeded(25_000m, 18_750m, "John Doe"),
            CreateSeeded(15_000m, 0m,      "Jane Smith"),
            CreateSeeded(50_000m, 32_500m, "Robert Johnson"),
            CreateSeeded(10_000m, 0m,      "Emily Williams"),
            CreateSeeded(75_000m, 72_000m, "Michael Brown"),
        };

        await context.Loans.AddRangeAsync(loans);
        await context.SaveChangesAsync();

        logger.LogInformation("Seeded {Count} loans.", loans.Length);
    }

    /// <summary>
    /// Creates a loan and applies the correct payment to reach the target balance.
    /// </summary>
    private static Loan CreateSeeded(decimal amount, decimal targetBalance, string applicant)
    {
        var loan = Loan.Create(amount, applicant);

        var payment = amount - targetBalance;
        if (payment > 0)
            loan.ApplyPayment(payment);

        return loan;
    }
}
