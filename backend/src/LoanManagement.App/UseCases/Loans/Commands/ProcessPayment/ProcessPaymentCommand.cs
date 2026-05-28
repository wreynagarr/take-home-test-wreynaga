using MediatR;

namespace LoanManagement.App.UseCases.Loans.Commands.ProcessPayment;

public record ProcessPaymentCommand(Guid LoanId, decimal Amount) : IRequest<LoanResponse>;
