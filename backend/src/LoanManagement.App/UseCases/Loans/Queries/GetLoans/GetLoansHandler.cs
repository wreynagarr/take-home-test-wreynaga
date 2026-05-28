using LoanManagement.App.Interfaces;
using MediatR;

namespace LoanManagement.App.UseCases.Loans.Queries.GetLoans;

public sealed class GetLoansHandler(ILoanRepository repository)
    : IRequestHandler<GetLoansQuery, IReadOnlyList<LoanResponse>>
{
    public async Task<IReadOnlyList<LoanResponse>> Handle(
        GetLoansQuery request, CancellationToken cancellationToken)
    {
        var loans = await repository.GetAllAsync(cancellationToken);
        return loans.Select(l => l.ToResponse()).ToList();
    }
}
