using FluentAssertions;
using LoanManagement.App.Interfaces;
using LoanManagement.App.UseCases.Loans.Commands.CreateLoan;
using LoanManagement.Domain.Entities;
using Moq;
using Xunit;

namespace LoanManagement.UnitTests.UseCases.Loans;

public class CreateLoanHandlerTests
{
    private readonly Mock<ILoanRepository> _repoMock = new();
    private readonly CreateLoanHandler _handler;

    public CreateLoanHandlerTests()
    {
        _handler = new CreateLoanHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsLoanWithActiveStatus()
    {
        // Arrange
        var command = new CreateLoanCommand(5_000m, "William Reynaga");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Amount.Should().Be(5_000m);
        result.CurrentBalance.Should().Be(5_000m);
        result.ApplicantName.Should().Be("William Reynaga");
        result.Status.Should().Be("active");
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Handle_ValidCommand_PersistsLoanToRepository()
    {
        // Arrange
        var command = new CreateLoanCommand(1_000m, "Test User");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Loan>(), It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Create_InvalidAmount_ThrowsArgumentOutOfRangeException(decimal amount)
    {
        // Loan.Create enforces the rule at the domain level
        var act = () => Loan.Create(amount, "Test");
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyApplicantName_ThrowsArgumentException(string name)
    {
        var act = () => Loan.Create(1000m, name);
        act.Should().Throw<ArgumentException>();
    }
}
