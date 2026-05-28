namespace LoanManagement.App.UseCases.Loans;

public record LoanResponse(
    Guid Id,
    decimal Amount,
    decimal CurrentBalance,
    string ApplicantName,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
