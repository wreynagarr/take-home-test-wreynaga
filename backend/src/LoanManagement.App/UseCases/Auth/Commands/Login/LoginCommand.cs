using MediatR;

namespace LoanManagement.App.UseCases.Auth.Commands.Login;

public record LoginCommand(string Username, string Password) : IRequest<AuthResponse>;
