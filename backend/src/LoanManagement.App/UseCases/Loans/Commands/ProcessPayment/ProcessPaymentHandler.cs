using LoanManagement.App.Interfaces;
using MediatR;

namespace LoanManagement.App.UseCases.Loans.Commands.ProcessPayment;

public sealed class ProcessPaymentHandler(ILoanRepository repository)
    : IRequestHandler<ProcessPaymentCommand, LoanResponse>
{
    public async Task<LoanResponse> Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
    {
        var loan = await repository.GetByIdAsync(request.LoanId, cancellationToken)
            ?? throw new KeyNotFoundException($"Loan '{request.LoanId}' was not found.");

        loan.ApplyPayment(request.Amount);

        await repository.UpdateAsync(loan, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return loan.ToResponse();
    }
}
