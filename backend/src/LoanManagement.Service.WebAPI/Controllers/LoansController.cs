using LoanManagement.App.UseCases.Loans.Commands.CreateLoan;
using LoanManagement.App.UseCases.Loans.Commands.ProcessPayment;
using LoanManagement.App.UseCases.Loans.Queries.GetLoan;
using LoanManagement.App.UseCases.Loans.Queries.GetLoans;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.Service.WebAPI.Controllers;

[ApiController]
[Route("loans")]
[Produces("application/json")]
[Authorize]
public sealed class LoansController(IMediator mediator) : ControllerBase
{
    /// <summary>Returns all loans ordered by creation date.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLoansQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>Returns a single loan by ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLoanQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>Creates a new loan application.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateLoanCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Applies a payment to the loan's current balance.</summary>
    [HttpPost("{id:guid}/payment")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ProcessPayment(
        Guid id,
        [FromBody] PaymentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ProcessPaymentCommand(id, request.Amount), cancellationToken);
        return Ok(result);
    }
}

/// <summary>Payment request body.</summary>
public record PaymentRequest(decimal Amount);
