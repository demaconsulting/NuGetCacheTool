### Context Unit Design

![Cli Structure](CliView.svg)

#### Purpose

The `Context` class provides command-line argument parsing and centralized output
management for the NuGet Cache Tool. It acts as the primary data carrier between
the entry point and all operational units.

#### Data Model

| Member | Type | Description |
| ------ | ---- | ----------- |
| `Version` | `bool` | True when `-v` or `--version` flag is present |
| `Help` | `bool` | True when `-?`, `-h`, or `--help` flag is present |
| `Silent` | `bool` | True when `--silent` flag is present; suppresses console output |
| `Validate` | `bool` | True when `--validate` flag is present |
| `ResultsFile` | `string?` | Path from `--results` flag; null if not specified |
| `Packages` | `IReadOnlyList<string>` | Package arguments in `[package]:[version]` form |
| `ExitCode` | `int` | Process exit code; set to 1 on any error |
| `_logWriter` | `StreamWriter?` | Log file writer; null if `--log` not specified |
| `_hasErrors` | `bool` | Internal flag set by `WriteError`; drives `ExitCode` |

#### Key Methods

##### Create(string[] args) — static factory

Parses command-line arguments and returns a configured `Context` instance.

- **Preconditions**: `args` is a non-null string array
- **Postconditions**: returns a `Context` with all flags and packages populated; log file open if `--log` was specified
- **Algorithm**: instantiates `ArgumentParser` and processes `args` left-to-right, recognizing flags and package
  arguments; multi-token arguments (`--log`, `--results`) consume the following token as their value. If `--log` was
  present, `OpenLogFile` first calls `PathHelpers.CreateParentDirectory` so that a log file in a folder that does
  not exist yet can be written, then opens the file

##### WriteLine(string message)

Writes a line to stdout (if not in silent mode) and to the log file (if open).

- **Preconditions**: context is not disposed
- **Postconditions**: line written to console and/or log file

##### WriteError(string message)

Writes a line to stderr (if not in silent mode), to the log file (always if open), and sets `ExitCode` to 1.

- **Preconditions**: context is not disposed
- **Postconditions**: line written to stderr and/or log file; `ExitCode` is 1

##### Dispose()

Flushes and closes the log file writer if open.

- **Preconditions**: context may or may not have been disposed before
- **Postconditions**: `_logWriter` is closed and set to null; safe to call multiple times

#### ArgumentParser Inner Class

`ArgumentParser` is a private inner class that implements the argument parsing
state machine. It processes `string[] args` sequentially, recognizing flags and
package arguments:

- `-v`, `--version` → sets `Version = true`
- `-?`, `-h`, `--help` → sets `Help = true`
- `--silent` → sets `Silent = true`
- `--validate` → sets `Validate = true`
- `--log <file>` → opens log file, sets `_logWriter`
- `--results <file>` → sets `ResultsFile`
- `[package]:[version]` → appends to `Packages` list
- Any other argument → throws `ArgumentException`

#### Key Algorithms

##### Argument Parsing

Arguments are consumed left-to-right. Multi-token arguments (`--log`, `--results`)
consume the following token as their value, throwing `ArgumentException` if no
value follows. A following token that is one of the tool's own option names (an exact
match against the parser's `KnownOptions` list: `-v`, `--version`, `-?`, `-h`, `--help`,
`--silent`, `--validate`, `--log`, `--results`) is treated as a missing value, so
`--log --silent` is an error rather than a log file named `--silent`; any other value,
including one that starts with `-`, is accepted.

##### Output Management

`WriteLine(string)` writes to the console (unless silent) and to the log file if open.
`WriteError(string)` writes to stderr (unless silent), writes to the log file, and
sets `_hasErrors = true`, which causes `ExitCode` to return `1`.

#### Error Handling

| Scenario | Behavior |
| --- | --- |
| Unknown argument in `Create()` | Throws `ArgumentException` ("Unsupported argument '{arg}'") |
| `--log` or `--results` flag without a value | Throws `ArgumentException` ("{option} requires {description}") |
| `--log` or `--results` followed by an option of the tool | Throws `ArgumentException` as for a missing value |
| Log file or its folder unusable | Throws `InvalidOperationException` ("Failed to open log file ...") |
| `WriteError()` called | Sets `_hasErrors = true` (`ExitCode` then returns 1); writes message to stderr and log file |
| `WriteLine()` called in silent mode | Suppresses console output; still writes to log file if open |
| `Dispose()` called multiple times | Safe; the `StreamWriter` is set to null after first disposal |

The `ArgumentException` is created without a parameter name, so its message is exactly the
text above with no `(Parameter 'args')` suffix. The `InvalidOperationException` message is
"Failed to open log file '{path}': {detail}" both when the folder of the log file cannot be
created and when the file cannot be opened. Argument-parsing and log-file errors propagate
to `Program.Main`, which reports them on stderr and returns exit code 1 (see *Error reporting
and `--silent`/`--log`* in the system design).

#### Dependencies

- **`PathHelpers`** (Utilities subsystem): `CreateParentDirectory` creates the folder of the log file.
- **.NET BCL**: `System.IO.StreamWriter` for log-file output and `System.Console` for stdout/stderr.

`Context` is a low-level building block consumed by `Program` and `Validation`.

#### Callers

- **`Program`**: `Program.Main` creates the context via `Context.Create` and passes it to
  `Program.Run`.
- **`Validation`** (SelfTest subsystem): `Validation.Run` receives a `Context` instance and
  uses it for output and results-path resolution.

#### Resource Management

`Context` implements `IDisposable`. The `Dispose()` method flushes and closes the
`StreamWriter` opened for the `--log` file (if any). Callers must use a `using`
statement (or `using` declaration) to ensure the log file is properly closed even
if an exception is thrown.

`_logWriter` is configured with `AutoFlush = true` so that log entries are written
to disk immediately, preventing data loss if the process terminates unexpectedly.
