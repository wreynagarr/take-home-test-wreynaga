using LoanManagement.Domain.Entities;

namespace LoanManagement.App.UseCases.Loans;

public static class LoanMapper
{
    public static LoanResponse ToResponse(this Loan loan) =>
        new(
            loan.Id,
            loan.Amount,
            loan.CurrentBalance,
            loan.ApplicantName,
            loan.Status.ToString().ToLower(),
            loan.CreatedAt,
            loan.UpdatedAt
        );
}
