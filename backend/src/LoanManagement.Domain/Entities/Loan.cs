namespace LoanManagement.Domain.Entities;

public class Loan
{
    public Guid Id { get; private set; }
    public decimal Amount { get; private set; }
    public decimal CurrentBalance { get; private set; }
    public string ApplicantName { get; private set; } = string.Empty;
    public LoanStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Loan() { } // Required by EF Core

    public static Loan Create(decimal amount, string applicantName)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        ArgumentException.ThrowIfNullOrWhiteSpace(applicantName);

        return new Loan
        {
            Id = Guid.NewGuid(),
            Amount = amount,
            CurrentBalance = amount,
            ApplicantName = applicantName.Trim(),
            Status = LoanStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void ApplyPayment(decimal paymentAmount)
    {
        if (paymentAmount <= 0)
            throw new ArgumentException("Payment amount must be positive.", nameof(paymentAmount));

        if (Status == LoanStatus.Paid)
            throw new InvalidOperationException("Loan is already fully paid.");

        if (paymentAmount > CurrentBalance)
            throw new InvalidOperationException(
                $"Payment of {paymentAmount:C} exceeds current balance of {CurrentBalance:C}.");

        CurrentBalance -= paymentAmount;
        UpdatedAt = DateTime.UtcNow;

        if (CurrentBalance == 0m)
            Status = LoanStatus.Paid;
    }
}
