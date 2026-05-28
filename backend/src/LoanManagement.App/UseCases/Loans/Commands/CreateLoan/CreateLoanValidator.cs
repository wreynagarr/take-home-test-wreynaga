using FluentValidation;

namespace LoanManagement.App.UseCases.Loans.Commands.CreateLoan;

public sealed class CreateLoanValidator : AbstractValidator<CreateLoanCommand>
{
    public CreateLoanValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than 0.");

        RuleFor(x => x.ApplicantName)
            .NotEmpty().WithMessage("Applicant name is required.")
            .MaximumLength(200).WithMessage("Applicant name must not exceed 200 characters.");
    }
}
