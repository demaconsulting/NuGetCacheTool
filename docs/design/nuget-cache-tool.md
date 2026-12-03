# NuGet Cache Tool System Design

![NuGetCacheTool Structure](NuGetCacheToolView.svg)

## Architecture

The NuGet Cache Tool is a .NET global tool organized into three subsystems and one
top-level unit, all residing in a single assembly.

### Major Components

| Subsystem / Unit | Responsibility |
| --- | --- |
| **CLI** (subsystem) | Argument parsing and output management |
| └─ Context | Command-line argument parsing and output management |
| └─ HelpCommand | Built-in help command served from embedded help cards |
| **SelfTest** (subsystem) | Self-validation test execution |
| └─ Validation | Self-validation test execution |
| **Utilities** (subsystem) | Shared utilities: temporary directory and path safety |
| └─ TemporaryDirectory | Disposable temporary directory for self-test and test use |
| └─ PathHelpers | Safe path combination and output-folder creation utilities |
| **Program** (top-level unit) | Main entry point and application orchestration |

## External Interfaces

| Interface | Description |
| --- | --- |
| CLI entry point (`nuget-cache [options] [package:version ...]`) | Main command-line invocation pattern |
| Help command (`nuget-cache help [topic]`) | Built-in help, answered from help cards embedded in the tool assembly |
| stdout | Package paths are written one per line on success; banner and help text on non-version invocations |
| stderr | Error messages are written to stderr when an error occurs and silent mode is not active |
| Exit code | 0 = success; non-zero = failure |

Interface details:

- **CLI entry point**: unknown arguments, an option without its value (including another option of the tool given
  in place of the value, such as `--log --silent`), and a log file that cannot be opened cause exit code 1 and an
  error message on stderr.
- **Error reporting and `--silent`/`--log`**: argument errors, and a log file that cannot be opened, are found while
  the `Context` is being created, before `--silent` and `--log` take effect, so they are always printed to stderr and
  never logged. Every error found after that is reported through `Context.WriteError`: `--silent` hides it from the
  console, `--log` records it, and the exit code is 1 either way. An exception that escapes to `Program.Main` (for
  example, an invalid `nuget.config` or a relative `NUGET_PACKAGES` path) is printed to stderr like an argument
  error.
- **Output files**: the folder of the `--log` file and of the `--results` file is created when it does not exist. A
  log folder that cannot be created is an error of the `Context` creation; a results folder that cannot be created,
  or a results file that cannot be written, is reported through `Context.WriteError`.
- **Help command**: `nuget-cache help` prints the topic index and `nuget-cache help <topic>` prints a topic card
  with its examples; HelpCards adds `--example`, `--search`, and `--json`. Returns exit code 0 for success, 2 for a
  wrong help argument or an unknown topic, and 70 for a defective card catalog. `help` must be the first argument.
  It is answered before the options are parsed, so `--silent` and `--log` do not apply and no banner is printed.
- **stderr**: `Program.Main` prefixes expected top-level exceptions (see `Program.IsExpectedError`) with
  `"Error: "` and any other exception with `"Unexpected error: "`, while `Context.WriteError` writes caller-supplied
  text unchanged.

## Dependencies

- **DemaConsulting.NuGet.Caching**: provides the `NuGetCache.EnsureCachedAsync` API used to
  cache packages in the global NuGet packages folder — see
  *DemaConsulting.NuGet.Caching Integration Design*
- **DemaConsulting.TestResults**: provides `TrxSerializer` and `JUnitSerializer` used by the
  SelfTest subsystem to emit validation results in TRX and JUnit XML formats — see
  *DemaConsulting.TestResults Integration Design*
- **DemaConsulting.HelpCards**: loads, validates, and serves the built-in help cards for the
  `help` command — see *DemaConsulting.HelpCards Integration Design*

## Risk Control Measures

The NuGet Cache Tool has one security-relevant requirement: `NuGetCache-Sys-PathSafety`
requires that user-supplied path components are validated before being combined with trusted
base paths to prevent path-traversal attacks (e.g., `../../etc/passwd`).

This risk is mitigated by the `PathHelpers.SafePathCombine` utility in the Utilities subsystem,
which rejects absolute paths and path components containing `..` traversal sequences. All
callers that combine user-supplied relative paths with trusted base paths must use
`SafePathCombine` rather than `Path.Combine` directly.

No patient-safety or functional-safety requirements apply. No software item segregation
is required beyond the security constraint described above.

## Data Flow

```text
args
 ├─► HelpCommand.TryRun(args)
 │    └── first argument is "help" ──► print help answer, exit 0 / 2 / 70
 └─► Context.Create(args)
      ├── Version=true  ──► Program.Run ──► display version, exit 0
      ├── Help=true     ──► Program.Run ──► display banner + help + help pointer, exit 0
      ├── Validate=true ──► Program.Run ──► display banner + Validation.Run(), exit code
      └── (default)     ──► Program.Run ──► display banner + RunToolLogic(), exit code
                                                   └─► NuGetCache.EnsureCachedAsync per package
```

## Design Constraints

### Platform Constraints

- The tool targets .NET 10 and .NET 11 on Windows, Linux, and macOS (see
  *Platform and Runtime Targeting* below)
- All platform-specific behavior is delegated to the .NET SDK and the
  `DemaConsulting.NuGet.Caching` library; the tool itself contains no platform-conditional code

### Structural Constraints

- Three subsystems: `CLI` (argument parsing and output), `SelfTest` (self-validation), and
  `Utilities` (shared helpers)
- `Program` is the top-level unit (entry point and orchestration), not in a subsystem
- Single assembly, with subsystem namespaces: `DemaConsulting.NuGet.CacheTool.Cli`,
  `DemaConsulting.NuGet.CacheTool.SelfTest`, and `DemaConsulting.NuGet.CacheTool.Utilities`
- Console output is normally managed through `Context.WriteLine` and `Context.WriteError`;
  `Program.Main` may write directly to `Console.Error` if `Context` creation fails or
  has not yet completed, and `HelpCommand` writes its answers to the console itself because
  the `help` command is answered before a `Context` exists
- Exit codes are normally controlled via `Context.ExitCode`; `Program.Main` may return
  a non-zero exit code directly when `Context` cannot be created, and returns the exit code of
  `HelpCommand` for the `help` command
- Output folders: every output file path (the `--log` file opened by `Context` and the `--results` file written by
  `Validation`) is passed to `PathHelpers.CreateParentDirectory` before the file is written, so a missing folder is
  created the same way for every output

### Security Constraints

- All code paths that combine user-supplied path components with trusted base paths MUST
  use `PathHelpers.SafePathCombine` rather than `Path.Combine` directly, to prevent
  path-traversal attacks (see `NuGetCache-Sys-PathSafety` and Risk Control Measures)

## Platform and Runtime Targeting

The NuGet Cache Tool targets multiple platforms and .NET runtime versions to support
the broadest possible developer and CI/CD environment coverage.

| Dimension | Supported Values |
| --- | --- |
| Operating Systems | Windows, Linux, macOS |
| .NET Runtimes | .NET 10, .NET 11 |

Multi-targeting is achieved through the `TargetFrameworks` MSBuild property in the
project file, and `RollForward` is set to `LatestMajor` so the installed tool also runs on
newer .NET runtimes. All platform-specific behavior is delegated to the .NET SDK and the
`DemaConsulting.NuGet.Caching` library; the tool itself contains no platform-conditional
code.

Platform and runtime compatibility is verified by the CI/CD pipeline, which executes
the integration tests and self-validation tests on each target platform and runtime
combination.

## Self-Validation Tests

When invoked with `--validate`, the tool executes three built-in self-validation
tests that exercise the full application stack within the deployment environment.
These tests use the same `Program.Run` path as normal usage, capturing output via
`--silent --log` and asserting on the log contents.

| Test Name | Command | Validates |
| --- | --- | --- |
| `NuGetCache_VersionDisplay` | `--version` | Version string is present and contains dots |
| `NuGetCache_HelpDisplay` | `--help` | Output contains `Usage:` and `Options:` |
| `NuGetCache_CachePackage` | `DemaConsulting.NuGet.Caching:{fixed test version}` | Returns a non-empty package path |

Test details:

- **`NuGetCache_CachePackage`**: uses a fixed test version pinned independently of the tool's own dependency
  version.

When `--results` is supplied, these tests are emitted as test results (TRX (`.trx`)
or JUnit XML (`.xml`), depending on the `--results` file extension) and serve as
system-level evidence that all units work correctly together in the target environment.

## Integration Patterns

The tool integrates with the NuGet ecosystem via `DemaConsulting.NuGet.Caching`, with
CI/CD test infrastructure via `DemaConsulting.TestResults`, and serves its built-in help
with `DemaConsulting.HelpCards`. Self-validation
tests use the tool's own binary to verify end-to-end behavior in the deployment
environment.
