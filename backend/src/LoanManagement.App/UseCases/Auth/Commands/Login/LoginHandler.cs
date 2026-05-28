using LoanManagement.App.Interfaces;
using MediatR;

namespace LoanManagement.App.UseCases.Auth.Commands.Login;

public sealed class LoginHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator tokenGenerator)
    : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByUsernameAsync(request.Username, cancellationToken);

        // Same response whether the user is missing or the password is wrong (no user enumeration).
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid username or password.");

        var (token, expiresAt) = tokenGenerator.Generate(user);
        return new AuthResponse(token, expiresAt, user.Username, user.Role);
    }
}
