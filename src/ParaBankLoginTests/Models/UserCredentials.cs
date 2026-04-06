namespace ParaBankLoginTests.Models;

/// <summary>
/// Immutable record representing a username + password pair.
/// Used across Page Objects and test data helpers to pass credentials cleanly.
/// </summary>
public sealed record UserCredentials(string Username, string Password);

/// <summary>
/// Represents the outcome state after a login attempt.
/// Returned by composite page-object methods so tests can assert
/// on structured data rather than raw strings or DOM queries.
/// </summary>
public sealed record LoginResult(bool IsSuccess, string? ErrorMessage = null);
