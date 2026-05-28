using LoanManagement.Domain.Entities;

namespace LoanManagement.App.Interfaces;

public interface IJwtTokenGenerator
{
    /// <summary>Issues a signed JWT for the given user and returns it with its expiry.</summary>
    (string Token, DateTime ExpiresAt) Generate(User user);
}
