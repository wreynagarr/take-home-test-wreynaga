using LoanManagement.App.Interfaces;
using LoanManagement.Domain.Entities;
using MediatR;

namespace LoanManagement.App.UseCases.Loans.Commands.CreateLoan;

public sealed class CreateLoanHandler(ILoanRepository repository)
    : IRequestHandler<CreateLoanCommand, LoanResponse>
{
    public async Task<LoanResponse> Handle(CreateLoanCommand request, CancellationToken cancellationToken)
    {
        var loan = Loan.Create(request.Amount, request.ApplicantName);

        await repository.AddAsync(loan, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return loan.ToResponse();
    }
}
