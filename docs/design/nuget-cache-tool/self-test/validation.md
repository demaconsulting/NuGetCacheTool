### Validation Unit Design

![SelfTest Structure](SelfTestView.svg)

#### Purpose

`Validation` provides a self-validation test framework that executes the tool
in-process and verifies observable outputs. It confirms that all software units
work correctly in the deployment environment.

#### Data Model

`Validation` accumulates results in a `DemaConsulting.TestResults.TestResults` container during
execution:

| Member | Type | Description |
| ------ | ---- | ----------- |
| `testResults` (local) | `DemaConsulting.TestResults.TestResults` | Pass/fail records added by `RunValidationTest` |

`Validation` itself is a static class with no persistent instance state; the
`testResults` container is scoped to a single `Run` invocation. Its only constant is
`MinimumValueWidth` (`int`, 50): the minimum width of the value column of the information table.

#### Key Methods

##### Run(Context context)

Executes all self-validation tests and optionally writes results to the file specified by `context.ResultsFile`.

- **Preconditions**: `context` is a valid, non-disposed `Context`
- **Postconditions**: all three tests executed; pass/fail summary written via `context.WriteLine` (the `Failed` line is
  instead written via `context.WriteError` when the failed count is greater than zero); results file written if
  `context.ResultsFile` is non-null and has a supported extension
- **Algorithm**: (1) call `PrintValidationHeader`; (2) create `testResults` container; (3) call `RunVersionTest`,
  `RunHelpTest`, `RunCachePackageTest` unconditionally; (4) write summary; (5) if `ResultsFile` is non-null, call
  `WriteResultsFile`

##### PrintValidationHeader(Context context)

Writes the report heading and the information table.

- **Preconditions**: `context` is non-null
- **Postconditions**: the heading and a two-column Markdown table of the tool version, machine name, OS version,
  .NET runtime, and UTC time stamp are written via `context.WriteLine`
- **Algorithm**: (1) collect the rows; (2) compute the name column width as the longest of `Information` and the
  row names, and the value column width as the larger of `MinimumValueWidth` and the longest value; (3) write the
  header, the separator, and every row padded to those widths, so all lines of the table have one width

##### WriteResultsFile(Context context, TestResults testResults)

Writes the results file named by `context.ResultsFile`.

- **Preconditions**: `context.ResultsFile` is non-null
- **Postconditions**: the file is written in the format chosen by its extension, or an error is reported via
  `context.WriteError`
- **Algorithm**: (1) choose TRX (`.trx`) or JUnit XML (`.xml`) from the extension; any other extension calls
  `context.WriteError` and returns without writing; (2) call `PathHelpers.CreateParentDirectory` so the folder of
  the results file is created when it does not exist; (3) write the file. Folder-creation and file-write exceptions
  are caught by a broad `catch (Exception)` and reported via `context.WriteError` as
  `Error: Failed to write results file: {message}`

##### RunValidationTest(Context context, TestResults testResults, string testName, string displayName, string[] additionalArgs, Func\<string, string?\> validator)

Common runner for all three self-validation tests.

- **Preconditions**: `context` and `testResults` are non-null; `testName` and `displayName` are non-null;
  `additionalArgs` is a valid argument array; `validator` is non-null
- **Postconditions**: a `TestResult` (pass or fail) is appended to the shared `testResults` container
- **Algorithm**: (1) create a `TemporaryDirectory` for isolation; (2) obtain log file path via
  `tempDir.GetFilePath`; (3) call `Program.Run` in-process with `--silent --log` and `additionalArgs`;
  (4) invoke `validator` with captured log content; (5) record pass or fail

##### RunCachePackageTest(Context context, TestResults testResults)

Runs the cache-package self-validation test: caches a known package/version and
verifies the tool reports a real, correctly-identified cached package path.

- **Preconditions**: `context` and `testResults` are non-null
- **Postconditions**: a `TestResult` (pass or fail) is appended to `testResults`
- **Algorithm**: (1) call `RunValidationTest` with the known package identity
  (`CachePackageTestId`:`CachePackageTestVersion`); (2) the validator extracts the
  cached package path from the last non-blank log line; (3) verifies the path
  exists on disk via `Directory.Exists`; (4) calls `ValidateCachePackagePath` to
  confirm the path is named for the exact requested package identity

##### ValidateCachePackagePath(string packagePath, string expectedPackageId, string expectedVersion)

Verifies that a resolved cached package directory path is named for the exact
expected package ID and version, guarding against false positives from substring
matching (for example, expected version `0.1.0` must not match a path segment of
`0.1.0-beta` or `10.1.0`).

- **Preconditions**: `packagePath`, `expectedPackageId`, and `expectedVersion` are non-null
- **Postconditions**: returns `null` if the path's directory name equals
  `expectedVersion` and its parent directory name equals `expectedPackageId`
  (both case-insensitive); otherwise returns a descriptive error message
- **Algorithm**: (1) trim trailing path separators from `packagePath`; (2) take the
  final path segment as the version directory name; (3) take its parent segment as
  the package ID directory name; (4) compare both segments to the expected values
  with `StringComparison.OrdinalIgnoreCase`, exactly rather than by substring
- **Rationale**: extracted as its own `internal` method (rather than an inline
  check within `RunCachePackageTest`) so unit tests can exercise it directly
  against known-good and known-bad paths, proving the check itself would catch a
  regression rather than only proving the overall self-test happens to pass today

#### Test Structure

Three tests are executed unconditionally:

| Test | Validates |
| ---- | --------- |
| `RunVersionTest` | `--version` flag outputs the version string |
| `RunHelpTest` | `--help` flag outputs usage information |
| `RunCachePackageTest` | Caching a known package produces a valid, correctly-identified path |

Test details:

- **`RunCachePackageTest`**: the path must be an exact directory/parent-directory match via
  `ValidateCachePackagePath`, not a substring match.

#### RunValidationTest Pattern

`RunValidationTest` is the common test runner used by all three tests. It:

1. Creates a `TemporaryDirectory` for isolated file output
2. Obtains a log file path via `tempDir.GetFilePath`
3. Launches the tool with additional arguments and captures the log
4. Calls the caller-supplied `validator` delegate to check output
5. Records pass/fail in the shared `testResults` container

#### Results File Writing

After all tests complete, `Validation.Run` writes the results file if
`context.ResultsFile` is non-null:

- `.trx` extension → serialized using `TrxSerializer`
- `.xml` extension → serialized using `JUnitSerializer`
- any other extension → treated as an error (unsupported results file extension)

Before the file is written, its folder is created with `PathHelpers.CreateParentDirectory` when it
does not exist.

#### Dependencies

| Dependency | Usage |
| ---------- | ----- |
| `Context` | Provides `ResultsFile` path and output methods |
| `PathHelpers` (Utilities subsystem) | `SafePathCombine` builds temp log paths via `TemporaryDirectory.GetFilePath` |
| | `CreateParentDirectory` creates the folder of the results file |
| `TemporaryDirectory` | Creates and manages an isolated temporary directory for each `RunValidationTest` |
| `Program` | Called in-process; `RunValidationTest` calls `Program.Run(testContext)` for each test |
| `DemaConsulting.TestResults` (OTS) | `TrxSerializer`, `JUnitSerializer` for result output |

#### Callers

`Program.Run` calls `Validation.Run(context)` when `context.Validate` is true. There are no
other callers of `Validation` in production code.

#### Error Handling

| Scenario | Behavior |
| --- | --- |
| A self-validation test assertion fails | `RunValidationTest` records a failed `TestResult` and continues |
| `Program.Run` throws an exception | `RunValidationTest` catches it, records a failed `TestResult`, and continues |
| `context.ResultsFile` extension is not `.trx` or `.xml` | `Run` calls `context.WriteError`; no file is written |
| Results folder or file cannot be written | `WriteResultsFile` calls `context.WriteError` |
| `context.ResultsFile` is null | Results file writing is skipped entirely |

Error handling details:

- **Unsupported results file extension**: the `context.WriteError` message reports the unsupported extension.

Test failures are always accumulated rather than propagated; the overall exit code
reflects the aggregate pass/fail outcome via `context.WriteError`.
