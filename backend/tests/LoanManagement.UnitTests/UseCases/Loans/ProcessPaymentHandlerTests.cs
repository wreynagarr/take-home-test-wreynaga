using FluentAssertions;
using LoanManagement.App.Interfaces;
using LoanManagement.App.UseCases.Loans.Commands.ProcessPayment;
using LoanManagement.Domain.Entities;
using Moq;
using Xunit;

namespace LoanManagement.UnitTests.UseCases.Loans;

public class ProcessPaymentHandlerTests
{
    private readonly Mock<ILoanRepository> _repoMock = new();
    private readonly ProcessPaymentHandler _handler;

    public ProcessPaymentHandlerTests()
    {
        _handler = new ProcessPaymentHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_PartialPayment_ReducesBalance()
    {
        // Arrange
        var loan = Loan.Create(1_000m, "John Doe");
        _repoMock.Setup(r => r.GetByIdAsync(loan.Id, It.IsAny<CancellationToken>()))
                 .ReturnsAsync(loan);

        // Act
        var result = await _handler.Handle(
            new ProcessPaymentCommand(loan.Id, 300m), CancellationToken.None);

        // Assert
        result.CurrentBalance.Should().Be(700m);
        result.Status.Should().Be("active");
    }

    [Fact]
    public async Task Handle_FullPayment_MarksLoanAsPaid()
    {
        // Arrange
        var loan = Loan.Create(1_000m, "Jane Smith");
        _repoMock.Setup(r => r.GetByIdAsync(loan.Id, It.IsAny<CancellationToken>()))
                 .ReturnsAsync(loan);

        // Act
        var result = await _handler.Handle(
            new ProcessPaymentCommand(loan.Id, 1_000m), CancellationToken.None);

        // Assert
        result.CurrentBalance.Should().Be(0m);
        result.Status.Should().Be("paid");
    }

    [Fact]
    public async Task Handle_LoanNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync((Loan?)null);

        // Act & Assert
        await _handler.Invoking(h => h.Handle(
                new ProcessPaymentCommand(Guid.NewGuid(), 100m), CancellationToken.None))
            .Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Handle_PaymentExceedsBalance_ThrowsInvalidOperationException()
    {
        // Arrange
        var loan = Loan.Create(500m, "Test User");
        _repoMock.Setup(r => r.GetByIdAsync(loan.Id, It.IsAny<CancellationToken>()))
                 .ReturnsAsync(loan);

        // Act & Assert
        await _handler.Invoking(h => h.Handle(
                new ProcessPaymentCommand(loan.Id, 1_000m), CancellationToken.None))
            .Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*exceeds current balance*");
    }

    [Fact]
    public async Task Handle_AlreadyPaidLoan_ThrowsInvalidOperationException()
    {
        // Arrange
        var loan = Loan.Create(500m, "Test User");
        loan.ApplyPayment(500m); // pay in full
        _repoMock.Setup(r => r.GetByIdAsync(loan.Id, It.IsAny<CancellationToken>()))
                 .ReturnsAsync(loan);

        // Act & Assert
        await _handler.Invoking(h => h.Handle(
                new ProcessPaymentCommand(loan.Id, 1m), CancellationToken.None))
            .Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*already fully paid*");
    }
}
