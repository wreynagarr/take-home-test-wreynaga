using MediatR;

namespace LoanManagement.App.UseCases.Loans.Queries.GetLoans;

public record GetLoansQuery : IRequest<IReadOnlyList<LoanResponse>>;
