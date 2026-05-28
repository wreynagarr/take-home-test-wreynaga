using LoanManagement.App.Interfaces;
using MediatR;

namespace LoanManagement.App.UseCases.Loans.Queries.GetLoan;

public sealed class GetLoanHandler(ILoanRepository repository)
    : IRequestHandler<GetLoanQuery, LoanResponse>
{
    public async Task<LoanResponse> Handle(GetLoanQuery request, CancellationToken cancellationToken)
    {
        var loan = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Loan '{request.Id}' was not found.");

        return loan.ToResponse();
    }
}
