# Test Strategy — ParaBank Login Flow (Flow 1)

**Project**      : ParaBank Web Application — Login Flow Automation
**Application**  : https://parabank.parasoft.com
**Prepared by**  : ME
**Framework**    : Selenium WebDriver 4 · C# (.NET 8) · NUnit 4 · FluentAssertions

---

## 1. Scope

### In Scope

- Login form rendering and UI element validation
- Authentication with valid credentials (positive path)
- Authentication failure with invalid credentials (negative paths)
- Boundary conditions — blank username, blank password, both blank
- Password field masking (type="password" attribute)
- Security inputs — SQL injection and XSS payloads in login fields
- Navigation links: "Forgot login info?" and "Register"
- Full login → logout → return to login page end-to-end cycle
- Post-login dashboard state verification (accounts heading, account table)

### Out of Scope

- Registration flow (Flow 2)
- Account management, bill pay, transfer (separate flows)
- Backend API / database-layer testing
- Performance and load testing
- Accessibility (WCAG) compliance testing
- Mobile-native applications

---

## 2. Test Levels

| Level              | Approach                                                                                   |
|--------------------|-------------------------------------------------------------------------------------------|
| **Unit**           | Not in scope for this assignment. Page Objects and helpers contain no business logic to unit test. |
| **Integration**    | Covered implicitly — tests exercise the full browser → frontend → backend stack.           |
| **End-to-End (E2E)**| TC-L-015 (Login → Logout cycle) is a dedicated E2E scenario.                              |
| **UI / Functional**| All 15 test cases operate at the UI layer via Selenium WebDriver.                          |

---

## 3. Test Types

| Type              | Coverage                                                                 |
|-------------------|--------------------------------------------------------------------------|
| **Functional**    | Happy-path login, post-login state, logout                               |
| **Negative**      | Invalid credentials (3 combinations), case-sensitivity                   |
| **Boundary**      | Blank username, blank password, both blank                               |
| **UI**            | Password field masking, page title, login panel rendering                |
| **Security**      | SQL injection bypass attempt, XSS payload in username field              |
| **Navigation**    | Forgot Login link, Register link                                         |
| **Regression**    | All scenarios tagged for inclusion in regression suite                   |
| **Smoke**         | TC-L-001 (valid login) tagged as a smoke gate for deployments            |

---

## 4. Test Design Techniques

| Technique                     | Applied To                                                                  |
|-------------------------------|-----------------------------------------------------------------------------|
| **Equivalence Partitioning**  | Valid credentials (TC-L-001), invalid combinations (TC-L-003 to TC-L-005)  |
| **Boundary Value Analysis**   | Blank field combinations (TC-L-007 to TC-L-009)                            |
| **Error Guessing**            | SQL injection (TC-L-011), XSS (TC-L-012), UPPER-CASE (TC-L-006)            |
| **Exploratory**               | Navigation links (TC-L-013, TC-L-014)                                      |
| **Data-Driven Testing**       | TestCaseSource drives negative + boundary tests from a single test method   |

---

## 5. Test Execution Strategy

### Entry Criteria
- Application is deployed and accessible at the base URL
- Test environment is stable (no active deployments)
- Valid test credentials (`john` / `demo`) are confirmed to work

### Exit Criteria
- All 15 automated test cases have been executed
- TC-L-001 (smoke) passes — if it fails, the run is aborted
- Zero P1/P2 defects open without mitigation
- HTML report and NUnit XML results are published

### Execution Order
1. Smoke (TC-L-001) — gates the rest of the suite
2. Positive regression (TC-L-002)
3. Negative regression (TC-L-003 to TC-L-006)
4. Boundary (TC-L-007 to TC-L-009)
5. UI / Security (TC-L-010 to TC-L-012)
6. Navigation (TC-L-013, TC-L-014)
7. E2E (TC-L-015)

---

## 6. Risks & Mitigations

| # | Risk                                          | Likelihood | Impact | Mitigation                                                              |
|---|-----------------------------------------------|------------|--------|-------------------------------------------------------------------------|
| 1 | Demo site downtime / instability              | Medium     | High   | Retry logic in CI; nightly schedule avoids peak hours                   |
| 2 | Test credentials reset or invalidated         | Low        | High   | Credentials stored as CI secrets; env-var override makes rotation easy  |
| 3 | ChromeDriver / Chrome version mismatch        | Low        | Medium | WebDriverManager auto-resolves matching driver version                  |
| 4 | Flaky tests due to network latency            | Medium     | Medium | Explicit waits with 30s timeout; implicit wait safety net of 10s        |
| 5 | Selector breakage after UI change             | Low        | Medium | All locators centralised in Page Objects — one-file change to fix       |
| 6 | Security tests causing CAPTCHA triggers       | Low        | Medium | Security tests use minimal payload count; not run in rapid succession   |
| 7 | Parallel execution causing session conflicts  | Low        | Low    | Tests run sequentially (`ParallelScope.None`) by design                 |

---

## 7. Assumptions

1. The ParaBank demo application remains publicly accessible at the stated URL throughout test execution.
2. Credentials `john` / `demo` are valid test accounts that are not locked or reset between runs.
3. The application's frontend HTML structure (element names, IDs) is stable for the duration of this assignment.
4. No CAPTCHA or bot-detection mechanism is active on the login page during automation runs.
5. The test machine has internet access and Chrome (or the configured browser) installed.
6. The application runs on HTTP/HTTPS without client-certificate authentication.
7. No VPN or firewall blocks outbound connections to `parabank.parasoft.com`.

---

## 8. Test Data Approach

| Category          | Data                                              | Source                               |
|-------------------|---------------------------------------------------|--------------------------------------|
| Valid credentials | `john` / `demo`                                   | `appsettings.json` + CI secrets      |
| Invalid username  | `invaliduser` / `wrongpassword`                   | `TestDataHelper.cs` (hardcoded)      |
| Blank fields      | `""` / `""`, `"john"` / `""`, `""` / `"demo"`    | `TestDataHelper.cs` (hardcoded)      |
| SQL injection     | `' OR '1'='1' --` in both fields                 | `TestDataHelper.cs` (hardcoded)      |
| XSS payload       | `<script>alert('XSS')</script>` in username       | `TestDataHelper.cs` (hardcoded)      |
| UPPER-CASE        | `JOHN` / `DEMO` (uppercased valid creds)          | Derived dynamically from valid user  |

### Data Management Principles
- All test data is defined in `TestDataHelper.cs` — no magic strings inside test methods.
- Credentials are not committed in plaintext to source control; CI reads them from repository secrets.
- Data-driven tests use `[TestCaseSource]` to keep the method count low and the data set extensible.
- No test creates or modifies persistent application data (read-only operations).

---

## 9. Defect Classification

| Severity | Definition                                                             | Example from Login Flow          |
|----------|------------------------------------------------------------------------|----------------------------------|
| **P1**   | Login completely broken; cannot authenticate any user                  | TC-L-001 fails                   |
| **P2**   | Security control bypassed                                              | TC-L-011 / TC-L-012 pass login   |
| **P3**   | Functional defect; error messages missing or incorrect                 | TC-L-003 shows no error          |
| **P4**   | UI defect; cosmetic or non-blocking                                    | TC-L-010 wrong field label text  |

---

## 10. Automation Architecture Summary

```
┌──────────────────────────────────────────────────────────────────┐
│                         Test Layer                               │
│   LoginTests.cs  ──  BaseTest.cs (driver lifecycle, reporting)   │
└──────────────────────┬───────────────────────────────────────────┘
                       │ uses
┌──────────────────────▼───────────────────────────────────────────┐
│                      Page Object Layer                           │
│   LoginPage  │  AccountOverviewPage  │  ForgotLoginPage  │ ...   │
│                    (all extend BasePage)                         │
└──────────────────────┬───────────────────────────────────────────┘
                       │ uses
┌──────────────────────▼───────────────────────────────────────────┐
│                      Utility Layer                               │
│  WebDriverFactory  │  WaitHelper  │  ScreenshotHelper            │
│  ExtentReportManager  │  ConfigurationLoader  │  TestDataHelper  │
└──────────────────────────────────────────────────────────────────┘
                       │ drives
┌──────────────────────▼───────────────────────────────────────────┐
│                      Browser / AUT                               │
│            Selenium WebDriver 4  →  Chrome / Firefox / Edge      │
│              https://parabank.parasoft.com                       │
└──────────────────────────────────────────────────────────────────┘
```

### Key Architectural Decisions

**Page Object Model (POM)**
All DOM selectors are private constants inside their respective Page Object. No test method touches a `By` locator directly. This means a selector change requires editing exactly one file.

**Per-Test Driver Instantiation**
A new `IWebDriver` is created in `[SetUp]` and disposed in `[TearDown]` for every test. This ensures complete isolation — a crash, leftover cookie, or session state in one test cannot affect any other.

**Explicit over Implicit Waits**
`WaitHelper` wraps `WebDriverWait` with named, purposeful waits (e.g. `WaitForElementClickable`, `WaitForUrlContains`). Implicit waits are set as a low-level safety net only. This avoids the anti-pattern of mixing both strategies which leads to unpredictable timing behaviour.

**Centralised Test Data**
`TestDataHelper` is the single source of truth for all credentials and payloads. `[TestCaseSource]` feeds parameterised tests directly from this class, so adding a new credential combination requires editing only `TestDataHelper` — not the test method.

**Configuration-Driven**
Browser type, timeouts, headless mode, and credentials are all driven from `appsettings.json` with environment-variable overrides. The test code contains no hardcoded URLs or browser names.
