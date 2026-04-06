# ParaBank Automation Suite

> **SDET Take-Home Assignment — Flows 1, 2 & 3: Login · Registration · Products**
> Technology: Selenium WebDriver 4 · C# · .NET 10 · NUnit 4 · FluentAssertions · ExtentReports

---

## Table of Contents

1. [Project Overview](#project-overview)
2. [Tech Stack](#tech-stack)
3. [Project Structure](#project-structure)
4. [Prerequisites](#prerequisites)
5. [Setup & Installation](#setup--installation)
6. [Configuration](#configuration)
7. [Running Tests](#running-tests)
8. [Test Coverage](#test-coverage)
9. [Internal-Error Handling](#internal-error-handling)
10. [Reports & Artifacts](#reports--artifacts)
11. [CI/CD Pipeline](#cicd-pipeline)
12. [Design Decisions](#design-decisions)

---

## Project Overview

This suite automates **29 test scenarios** across three functional flows against
`https://parabank.parasoft.com`:

| Flow | Tests | Description |
|------|-------|-------------|
| Flow 1 — Login | 15 | Authentication, validation, security, navigation, E2E logout |
| Flow 2 — Registration | 8 | User creation, duplicate handling, password mismatch, blank-field validation |
| Flow 3 — Products | 6 | Open Checking/Savings accounts, Request Loan, new-user E2E product access |

---

## Tech Stack

| Concern | Library / Tool |
|---------|----------------|
| Language | C# (.NET 10) |
| Browser automation | Selenium WebDriver 4.21 |
| Driver management | WebDriverManager 2.17 (auto-downloads drivers) |
| Test framework | NUnit 4.1 |
| Assertions | FluentAssertions 6.12 |
| HTML reporting | ExtentReports 5.0 |
| Configuration | Microsoft.Extensions.Configuration 10.0 |

---

## Project Structure

```
src/ParaBankLoginTests/
├── Configuration/
│   └── TestSettings.cs          # Strongly-typed config binding
├── Enums/
│   └── BrowserType.cs
├── Helpers/
│   ├── ConfigurationLoader.cs   # appsettings.json + env-var overrides
│   └── TestDataHelper.cs        # All credentials, registration payloads, payloads
├── Models/
│   ├── UserCredentials.cs       # Immutable record for username/password
│   ├── LoginResult.cs
│   └── RegistrationData.cs      # All registration form fields + ToCredentials()
├── Pages/
│   ├── BasePage.cs              # Abstract POM base (Fill, Click, GetText, etc.)
│   ├── LoginPage.cs
│   ├── AccountOverviewPage.cs
│   ├── ForgotLoginPage.cs
│   ├── RegisterPage.cs          # Minimal (navigation check only)
│   ├── RegistrationPage.cs      # Full form + error + success detection
│   ├── OpenNewAccountPage.cs    # Open Checking / Savings account
│   └── RequestLoanPage.cs       # Loan application + decision parsing
├── Tests/
│   ├── BaseTest.cs              # SetUp / TearDown + LoginAs() helper
│   ├── LoginTests.cs            # 15 login tests
│   ├── RegistrationTests.cs     # 8 registration tests
│   └── ProductsTests.cs         # 6 products tests
├── Utilities/
│   ├── WaitHelper.cs            # Explicit-wait wrappers (no SeleniumExtras)
│   ├── WebDriverFactory.cs      # Chrome / Firefox / Edge factory
│   ├── ScreenshotHelper.cs      # On-failure screenshot capture
│   └── ExtentReportManager.cs   # Thread-safe HTML report lifecycle
├── TestData/
│   └── valid-users.json
├── appsettings.json
└── ParaBankLoginTests.csproj
```

---

## Prerequisites

| Requirement | Version |
|-------------|---------|
| .NET SDK | **10.0.x** (`dotnet --version` to confirm) |
| Chrome / Firefox / Edge | Any recent stable release |
| Git | Any recent version |

> ChromeDriver, GeckoDriver, and EdgeDriver are downloaded automatically at runtime by  
> **WebDriverManager** — no manual driver setup needed.

---

## Setup & Installation

```bash
# 1. Change to Target directory
cd ParaBankLoginTests

# 2. Restore NuGet packages
dotnet restore src/ParaBankLoginTests/ParaBankLoginTests.csproj

# 3. Build
dotnet build src/ParaBankLoginTests/ParaBankLoginTests.csproj --configuration Release
```

---

## Configuration

Edit `src/ParaBankLoginTests/appsettings.json`:

```json
{
  "TestSettings": {
    "BaseUrl": "https://parabank.parasoft.com/parabank/index.htm",
    "Browser": "Chrome",
    "Headless": false,
    "ImplicitWaitSeconds": 10,
    "ExplicitWaitSeconds": 30,
    "PageLoadTimeoutSeconds": 60,
    "ScreenshotOnFailure": true,
    "ReportDirectory": "TestReports",
    "ScreenshotDirectory": "Screenshots"
  },
  "Credentials": {
    "ValidUsername": "john",
    "ValidPassword": "demo"
  }
}
```

**Environment variable overrides** (for CI / secrets management):

| Variable | Overrides |
|----------|-----------|
| `BROWSER` | `TestSettings.Browser` |
| `HEADLESS` | `TestSettings.Headless` |
| `VALID_USERNAME` | `Credentials.ValidUsername` |
| `VALID_PASSWORD` | `Credentials.ValidPassword` |

---

## Running Tests

### Run all tests
```bash
dotnet test src/ParaBankLoginTests/ParaBankLoginTests.csproj --configuration Release
```

### Run a specific flow
```bash
# Flow 1 — Login only
dotnet test ... --filter "Category=LoginFlow"

# Flow 2 — Registration only
dotnet test ... --filter "Category=Registration"

# Flow 3 — Products only
dotnet test ... --filter "Category=Products"
```

### Run smoke tests only
```bash
dotnet test ... --filter "Category=Smoke"
```

### Run headless (no browser window)
```bash
HEADLESS=true dotnet test ...
# or on Windows PowerShell:
$env:HEADLESS="true"; dotnet test ...
```

---

## Test Coverage

### Flow 1 — Login (15 tests)

| ID | Scenario | Category |
|----|----------|----------|
| TC-L-001 | Valid credentials → successful login redirect | Smoke |
| TC-L-002 | Valid login → dashboard elements visible | Regression |
| TC-L-003 | Wrong username + wrong password → error shown | Regression |
| TC-L-004 | Correct username + wrong password → error shown | Regression |
| TC-L-005 | Wrong username + correct password → error shown | Regression |
| TC-L-006 | UPPERCASE credentials → login fails | Negative |
| TC-L-007 | Both fields blank → stays on login page | Boundary |
| TC-L-008 | Blank password only → stays on login page | Boundary |
| TC-L-009 | Blank username only → stays on login page | Boundary |
| TC-L-010 | Password field type="password" (masked) | UI/Security |
| TC-L-011 | SQL injection payload → not authenticated | Security |
| TC-L-012 | XSS payload → no script execution | Security |
| TC-L-013 | "Forgot login?" link → lookup page | Navigation |
| TC-L-014 | "Register" link → registration page | Navigation |
| TC-L-015 | Login → Logout → back to login page | E2E |

### Flow 2 — Registration (8 tests)

| ID | Scenario | Category |
|----|----------|----------|
| TC-R-001 | Register first unique user → Welcome heading shown | Smoke |
| TC-R-002 | Register second unique user → Welcome heading shown | Smoke |
| TC-R-003 | Register user 1 → login with same credentials → dashboard | E2E |
| TC-R-004 | Register user 2 → login with same credentials → dashboard | E2E |
| TC-R-005 | Duplicate username → error surfaced (not silent 500) | Negative |
| TC-R-006 | Mismatched passwords → validation error shown | Negative |
| TC-R-007 | Blank first name → validation error shown | Boundary |
| TC-R-008 | Blank username → validation error shown | Boundary |

### Flow 3 — Products (6 tests)

| ID | Scenario | Category |
|----|----------|----------|
| TC-P-001 | Login → Open Checking account → Congratulations shown | Smoke |
| TC-P-002 | Login → Open Savings account → Congratulations shown | Regression |
| TC-P-003 | Open account → new account ID is non-empty | Regression |
| TC-P-004 | Request Loan (valid amount) → Approved or Denied shown | Regression |
| TC-P-005 | Register new user → Login → Open Checking account | E2E |
| TC-P-006 | Request Loan with zero amount → denial or error (not Approved) | Boundary |

---

## Internal-Error Handling

ParaBank's demo database throws **HTTP 500 "An internal error has occurred"** when:
- A username that already exists is submitted during registration
- The session state is inconsistent after a post-registration redirect

**How this suite addresses it:**

1. **Unique usernames** — `TestDataHelper.UniqueUser()` appends a `yyyyMMddHHmmss` timestamp + random 3-digit suffix to every generated username. No two runs share a username.

2. **Explicit login navigation** — After registration, E2E tests (`TC-R-003`, `TC-R-004`, `TC-P-005`) call `LoginPage.Navigate()` explicitly instead of relying on the post-registration redirect. This eliminates the session-state race condition.

3. **Error surfacing** — `RegistrationPage.IsInternalServerError()` detects the 500 page. `TC-R-005` uses it to assert a clear failure rather than hanging on a timeout.

---

## Reports & Artifacts

After a test run, the following are generated in the project output directory:

| Artifact | Location | Description |
|----------|----------|-------------|
| ExtentReport HTML | `TestReports/TestReport_<timestamp>.html` | Colour-coded pass/fail report |
| NUnit XML | `TestResults/TestResults.xml` | Machine-readable results for CI |
| Screenshots | `Screenshots/<testname>_<timestamp>.png` | Captured on failure only |

---

## CI/CD Pipeline

`.github/workflows/ci.yml` runs on every push to `main`/`develop`, on PRs, nightly at 02:00 UTC, and on manual dispatch.

```yaml
env:
  DOTNET_VERSION: '10.0.x'
  HEADLESS: 'true'
```

Secrets required in the GitHub repository:

| Secret | Value |
|--------|-------|
| `VALID_USERNAME` | `john` |
| `VALID_PASSWORD` | `demo` |

---

## Design Decisions

| Decision | Rationale |
|----------|-----------|
| **Per-test WebDriver** | Complete isolation — a crash in one test cannot affect browser state of the next |
| **Unique timestamp usernames** | Prevents demo-DB collisions and the resulting 500 error on re-registration |
| **Explicit post-registration navigation** | The demo server's post-registration redirect is unreliable; navigating to `/index.htm` explicitly is deterministic |
| **WebDriverManager** | Eliminates manual driver binary management; correct version resolved at runtime |
| **No SeleniumExtras** | Selenium 4's `WebDriverWait` supports lambda conditions natively — no deprecated shim needed |
| **FluentAssertions `because:` clauses** | Every assertion documents its intent inline — failures are self-describing without reading source |
| **Pre-seeded john/demo for Products** | Products tests require an account with existing balances; the demo pre-seed is reliable and saves test time |
