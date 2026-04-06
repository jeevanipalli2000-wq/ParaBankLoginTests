using NUnit.Framework;
using ParaBankLoginTests.Models;

namespace ParaBankLoginTests.Helpers;

/// <summary>
/// Centralised test-data factory.
/// All credentials, registration payloads, boundary values, and injection payloads live here.
/// Test classes reference this class only — no inline magic strings in tests.
/// </summary>
public static class TestDataHelper
{
    // ── Valid Login Credentials (read from config) ────────────────────────────

    public static UserCredentials ValidUser()
    {
        var creds = ConfigurationLoader.GetCredentialSettings();
        return new UserCredentials(creds.ValidUsername, creds.ValidPassword);
    }

    // ── Registration Data ─────────────────────────────────────────────────────
    // Username is always unique (timestamp + random) to avoid the 500 Internal
    // Error that ParaBank throws when a username already exists in the demo DB.

    /// <summary>
    /// Generates a fully populated registration payload with a guaranteed-unique username.
    /// Caller is responsible for storing the returned object when the same credentials
    /// are needed in a subsequent login step.
    /// </summary>
    public static RegistrationData UniqueUser(string prefix = "testuser")
    {
        var suffix = DateTime.Now.ToString("yyyyMMddHHmmss") +
                     new Random().Next(100, 999).ToString();
        return new RegistrationData(
            FirstName : "Test",
            LastName  : "User",
            Address   : "123 Main Street",
            City      : "Anytown",
            State     : "Ohio",
            ZipCode   : "44444",
            Phone     : "5551234567",
            Ssn       : "123456789",
            Username  : $"{prefix}{suffix}",
            Password  : "Test@1234"
        );
    }

    /// <summary>
    /// Second distinct user for multi-user test scenarios.
    /// Uses a different prefix so names differ visually in reports.
    /// </summary>
    public static RegistrationData SecondUniqueUser()
        => UniqueUser("qauser");

    // ── Invalid Registration Combinations ────────────────────────────────────

    public static IEnumerable<TestCaseData> BlankRegistrationFields()
    {
        yield return new TestCaseData("", "User", "123 St", "City", "OH", "44444", "5550000000", "000000000", "userA1", "Pass@1")
            .SetName("TC-R-006a_BlankFirstName")
            .SetDescription("First name left blank — required field validation");

        yield return new TestCaseData("Test", "", "123 St", "City", "OH", "44444", "5550000000", "000000000", "userA2", "Pass@1")
            .SetName("TC-R-006b_BlankLastName")
            .SetDescription("Last name left blank — required field validation");

        yield return new TestCaseData("Test", "User", "123 St", "City", "OH", "44444", "5550000000", "000000000", "", "Pass@1")
            .SetName("TC-R-006c_BlankUsername")
            .SetDescription("Username left blank — required field validation");
    }

    // ── Invalid Credential Combinations (Login) ───────────────────────────────

    public static IEnumerable<TestCaseData> InvalidCredentialCombinations()
    {
        yield return new TestCaseData(new UserCredentials("invaliduser", "wrongpassword"))
            .SetName("TC-L-003_WrongUsername_WrongPassword")
            .SetDescription("Both username and password are incorrect");

        yield return new TestCaseData(new UserCredentials("john", "wrongpassword"))
            .SetName("TC-L-004_CorrectUsername_WrongPassword")
            .SetDescription("Username is correct but password is wrong");

        yield return new TestCaseData(new UserCredentials("wronguser", "demo"))
            .SetName("TC-L-005_WrongUsername_CorrectPassword")
            .SetDescription("Password is correct but username is wrong");
    }

    // ── Blank-Field Combinations (Login) ─────────────────────────────────────

    public static IEnumerable<TestCaseData> BlankFieldCombinations()
    {
        yield return new TestCaseData(new UserCredentials("", ""))
            .SetName("TC-L-007_BothFieldsBlank")
            .SetDescription("Both username and password are left empty");

        yield return new TestCaseData(new UserCredentials("john", ""))
            .SetName("TC-L-008_BlankPassword")
            .SetDescription("Username provided but password is blank");

        yield return new TestCaseData(new UserCredentials("", "demo"))
            .SetName("TC-L-009_BlankUsername")
            .SetDescription("Password provided but username is blank");
    }

    // ── Security Payloads ─────────────────────────────────────────────────────

    public static UserCredentials SqlInjectionCredentials()
        => new("' OR '1'='1' --", "' OR '1'='1' --");

    public static UserCredentials XssCredentials()
        => new("<script>alert('XSS')</script>", "password");

    public static UserCredentials LongStringCredentials(int length = 500)
        => new(new string('a', length), new string('b', length));

    // ── Case-Sensitivity Payloads ─────────────────────────────────────────────

    public static UserCredentials UpperCaseCredentials()
    {
        var valid = ValidUser();
        return new UserCredentials(
            valid.Username.ToUpperInvariant(),
            valid.Password.ToUpperInvariant());
    }
}
