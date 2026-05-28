using LoanManagement.App.UseCases.Loans;
using MediatR;

namespace LoanManagement.App.UseCases.Loans.Commands.CreateLoan;

public record CreateLoanCommand(decimal Amount, string ApplicantName) : IRequest<LoanResponse>;
