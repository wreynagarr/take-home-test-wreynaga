using FluentAssertions;
using LoanManagement.App.Interfaces;
using LoanManagement.App.UseCases.Loans.Queries.GetLoans;
using LoanManagement.Domain.Entities;
using Moq;
using Xunit;

namespace LoanManagement.UnitTests.UseCases.Loans;

public class GetLoansHandlerTests
{
    private readonly Mock<ILoanRepository> _repoMock = new();
    private readonly GetLoansHandler _handler;

    public GetLoansHandlerTests()
    {
        _handler = new GetLoansHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_WithLoans_ReturnsAllMappedCorrectly()
    {
        // Arrange
        var loans = new List<Loan>
        {
            Loan.Create(10_000m, "Alice"),
            Loan.Create(20_000m, "Bob")
        };
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                 .ReturnsAsync(loans);

        // Act
        var result = await _handler.Handle(new GetLoansQuery(), CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(l => l.ApplicantName == "Alice" && l.Amount == 10_000m);
        result.Should().Contain(l => l.ApplicantName == "Bob" && l.Status == "active");
    }

    [Fact]
    public async Task Handle_EmptyRepository_ReturnsEmptyList()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                 .ReturnsAsync([]);

        // Act
        var result = await _handler.Handle(new GetLoansQuery(), CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }
}
