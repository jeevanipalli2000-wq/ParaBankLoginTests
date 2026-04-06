namespace ParaBankLoginTests.Models;

/// <summary>
/// Immutable record representing all fields required to register a new ParaBank user.
/// Username is generated with a timestamp suffix at test-data-factory time so each
/// test run creates a fresh, collision-free account — preventing the 500 "Internal Error"
/// that occurs when the same username is re-submitted against the demo database.
/// </summary>
public sealed record RegistrationData(
    string FirstName,
    string LastName,
    string Address,
    string City,
    string State,
    string ZipCode,
    string Phone,
    string Ssn,
    string Username,
    string Password)
{
    /// <summary>Convenience: extract credentials for the login step after registration.</summary>
    public UserCredentials ToCredentials() => new(Username, Password);
}
