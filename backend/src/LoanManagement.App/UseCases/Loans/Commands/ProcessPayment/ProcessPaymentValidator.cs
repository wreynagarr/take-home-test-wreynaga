using FluentValidation;

namespace LoanManagement.App.UseCases.Loans.Commands.ProcessPayment;

public sealed class ProcessPaymentValidator : AbstractValidator<ProcessPaymentCommand>
{
    public ProcessPaymentValidator()
    {
        RuleFor(x => x.LoanId).NotEmpty().WithMessage("Loan ID is required.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Payment amount must be greater than 0.");
    }
}
