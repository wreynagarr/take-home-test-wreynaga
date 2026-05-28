using MediatR;

namespace LoanManagement.App.UseCases.Loans.Queries.GetLoan;

public record GetLoanQuery(Guid Id) : IRequest<LoanResponse>;
