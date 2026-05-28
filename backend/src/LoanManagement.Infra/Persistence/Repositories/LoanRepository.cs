using LoanManagement.App.Interfaces;
using LoanManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Infra.Persistence.Repositories;

public sealed class LoanRepository(AppDbContext context) : ILoanRepository
{
    public async Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.Loans.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<Loan>> GetAllAsync(CancellationToken cancellationToken = default)
        => await context.Loans
            .OrderBy(l => l.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Loan loan, CancellationToken cancellationToken = default)
        => await context.Loans.AddAsync(loan, cancellationToken);

    public Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        context.Loans.Update(loan);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => await context.SaveChangesAsync(cancellationToken);
}
