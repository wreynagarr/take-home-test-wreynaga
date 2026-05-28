namespace LoanManagement.App.UseCases.Auth;

public record AuthResponse(
    string Token,
    DateTime ExpiresAt,
    string Username,
    string Role
);
