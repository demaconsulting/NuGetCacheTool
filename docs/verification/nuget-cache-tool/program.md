## Program Verification

This document describes the unit-level verification design for the `Program` unit. It defines the
test scenarios, dependency usage, and requirement coverage for `Program.cs`.

### Verification Approach

`Program` is verified with unit tests defined in `ProgramTests.cs`. Because `Program` directly
instantiates `Context` from real arguments and calls `Validation.Run` when needed, no mocking is
required. The tests pass controlled argument arrays and assert on captured console output and exit
codes.

### Dependencies

| Dependency | Usage in Tests |
| -------------- | -------------------------------------------------------------------------- |
| `Context` | Used directly (not mocked) — created from the argument array under test. |
| `Validation` | Used directly (not mocked) — called when the validate flag is set. |
| `HelpCommand` | Used directly (not mocked) — answers `help` in `Main` and supplies the footer. |

No test doubles are introduced at the `Program` level; all collaborators execute their real logic.

### Test Environment

Program unit tests run under the standard xUnit test runner within the
`DemaConsulting.NuGet.CacheTool.Tests` project. Tests capture console output by redirecting
standard streams within each test method. Tests that require NuGet package caching use the real
NuGet client against a live feed; network connectivity is required for those scenarios.

### Acceptance Criteria

The Program unit test suite passes when all of the following conditions are met:

- All test scenarios defined in `ProgramTests.cs` pass.
- Console output assertions match the expected content for every invocation pattern.
- Every Program unit requirement is covered by at least one passing scenario, per the ReqStream
  trace matrix.

### Test Scenarios

#### Program_Run_WithVersionFlag_DisplaysVersionOnly

**Scenario**: `Program.Run` is called with a context created from `["--version"]`.

**Expected**: Standard output does not contain "Copyright" or "NuGet Cache Tool version"; output
is non-empty; exit code is 0.

**Requirement coverage**: `NuGetCache-Program-VersionDisplay`.

#### Program_Run_WithHelpFlag_DisplaysUsageInformation

**Scenario**: `Program.Run` is called with a context created from `["--help"]`.

**Expected**: Standard output contains "Usage:", "Options:", "--version", "--help", and the
`nuget-cache help [topic]` usage line, and ends with the help footer; exit code is 0.

**Requirement coverage**: `NuGetCache-Program-HelpDisplay`, `NuGetCache-Program-HelpFooter`.

#### Program_Main_WithHelpVerb_PrintsHelpIndex

**Scenario**: `Program.Main` is called with `["help"]`.

**Expected**: Standard output contains the `Help topics (nuget-cache help <topic>):` header of the
topic index and the id of every root topic, and does not contain "Copyright"; exit code is 0.

**Requirement coverage**: `NuGetCache-Program-HelpCommand`.

#### Program_Run_WithValidateFlag_RunsValidation

**Scenario**: `Program.Run` is called with a context created from `["--validate"]`.

**Expected**: Standard output contains "Total Tests:"; exit code is 0.

**Requirement coverage**: `NuGetCache-Program-SelfValidation`.

#### Program_Run_NoArguments_DisplaysDefaultBehavior

**Scenario**: `Program.Run` is called with a context created from an empty argument array.

**Expected**: Standard output contains "NuGet Cache Tool version" and "Copyright"; exit code is 0.

**Requirement coverage**: `NuGetCache-Program-Banner`.

#### Program_Run_WithPackageArgument_CachesPackage

**Scenario**: `Program.Run` is called with a context created from
`["DemaConsulting.NuGet.Caching:0.1.0"]`.

**Expected**: Exit code 0; output contains the package name and version (case-insensitive).

**Requirement coverage**: `NuGetCache-Program-CachePackages`.

#### Program_Version_ReturnsNonEmptyString

**Scenario**: The `Program.Version` static property is read.

**Expected**: The returned string is non-empty and non-null.

**Requirement coverage**: `NuGetCache-Program-VersionDisplay`.

#### Program_Run_WithValidateAndUnsupportedResultsFormat_SetsErrorExitCode

**Scenario**: `Program.Run` is called with a context created from
`["--validate", "--results", "output.json"]`.

**Expected**: Exit code 1; error output contains "Error".

**Requirement coverage**: `NuGetCache-Program-ErrorOutput`.

#### Program_Main_WithInvalidArgs_ReportsErrorWithoutParameterName

**Scenario**: `Program.Main` is called with `["--invalid-argument"]`.

**Expected**: Exit code 1; standard error is exactly
`Error: Unsupported argument '--invalid-argument'`, with no `(Parameter 'args')` suffix.

**Requirement coverage**: `NuGetCache-Program-ExpectedErrors`.

#### Program_Main_WithBlockedLogFolder_ReportsErrorAndReturnsOne

**Scenario**: `Program.Main` is called with a `--log` path whose folder name is taken by an
existing file.

**Expected**: Exit code 1; standard error holds one line that starts with
`Error: Failed to open log file`, confirming a file failure goes through the expected-error
catch of `Main`.

**Requirement coverage**: `NuGetCache-Program-ExpectedErrors`.

#### Program_Main_WithRelativeNuGetPackages_ReportsErrorAndReturnsOne

**Scenario**: `Program.Main` is called with a package argument while the `NUGET_PACKAGES`
environment variable holds a relative path; the test restores the variable afterwards and runs in
the `Sequential` collection because it changes the environment of the test process.

**Expected**: Exit code 1; standard error holds one line that starts with
`Error: 'NUGET_PACKAGES' must contain an absolute path` and no `Unexpected error`, confirming a
NuGet configuration failure goes through the expected-error catch of `Main`. NuGet rejects the
path before any feed is contacted, so no network is needed.

**Requirement coverage**: `NuGetCache-Program-ExpectedErrors`.

#### Program_IsExpectedError_ExpectedFailure_ReturnsTrue

**Scenario**: `Program.IsExpectedError` is called with an `ArgumentException`,
`InvalidOperationException`, `IOException`, `FileNotFoundException`,
`DirectoryNotFoundException`, `UnauthorizedAccessException`, `FormatException`,
`InvalidDataException`, `NuGetConfigurationException`, and `HttpRequestException`.

**Expected**: It returns true for each. This verifies only the classification: these types take
the expected-error catch of `Program.Main`, whose report and exit code are verified end to end by
the two `Program_Main_*` error scenarios.

**Requirement coverage**: `NuGetCache-Program-ExpectedErrors`.

#### Program_IsExpectedError_UnexpectedFailure_ReturnsFalse

**Scenario**: `Program.IsExpectedError` is called with a `NullReferenceException`.

**Expected**: It returns false, so the failure stays on the unexpected-error path.

**Requirement coverage**: `NuGetCache-Program-ExpectedErrors`.
