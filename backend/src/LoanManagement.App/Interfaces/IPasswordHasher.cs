namespace LoanManagement.App.Interfaces;

public interface IPasswordHasher
{
    /// <summary>Produces a salted hash suitable for persisting.</summary>
    string Hash(string password);

    /// <summary>Verifies a plaintext password against a stored hash.</summary>
    bool Verify(string password, string hash);
}
