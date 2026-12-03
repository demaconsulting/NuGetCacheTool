## NuGet Cache Tool Utilities Subsystem Design

![Utilities Structure](UtilitiesView.svg)

### Overview

The Utilities subsystem provides shared helper functionality used by production code and
test infrastructure. It contains two units: `TemporaryDirectory`, which manages the
lifecycle of a temporary directory for use during self-test execution and unit testing,
and `PathHelpers`, which provides safe path combination utilities that prevent
path-traversal attacks and creates the missing folder of an output file.

### Interfaces

**Exposed to the rest of the system:**

- `PathHelpers.SafePathCombine(string basePath, string relativePath)` — combines two paths
  and rejects any result that escapes the base directory; throws `ArgumentNullException` for
  null arguments and `ArgumentException` for traversal or absolute-path overrides.
- `PathHelpers.CreateParentDirectory(string filePath)` — creates every missing folder of an
  output file path; an existing folder is left unchanged and the file itself is not created.
  Throws `ArgumentNullException` for a null path and `ArgumentException` for an empty, blank, or
  invalid path; propagates `NotSupportedException`, `IOException`, and
  `UnauthorizedAccessException` when a folder cannot be created. Callers report these as errors.
- `TemporaryDirectory()` constructor — creates a uniquely-named subdirectory under
  `Environment.CurrentDirectory`. Throws `InvalidOperationException` if the directory
  cannot be created.
- `TemporaryDirectory.DirectoryPath` — the full path to the created directory.
- `TemporaryDirectory.GetFilePath(string relativePath)` — returns the absolute path to a
  file within the temporary directory, creating any intermediate subdirectories.
  Throws `ArgumentNullException` when `relativePath` is null; throws `ArgumentException`
  when `relativePath` escapes the directory boundary.
- `TemporaryDirectory.Dispose()` — deletes the temporary directory and all its contents;
  `IOException` and `UnauthorizedAccessException` are suppressed.

**Consumed from other items:**

N/A - the Utilities subsystem has no external dependencies; `PathHelpers` depends only on
`System.IO.Path` and `System.IO.Directory` from the .NET BCL, and `TemporaryDirectory` uses
`PathHelpers` internally within the same subsystem.

### Design

`TemporaryDirectory` uses `Environment.CurrentDirectory` rather than `Path.GetTempPath()`
as the base for the temporary directory. This avoids the macOS `/tmp` → `/private/tmp`
symlink issue that causes path-comparison failures when the OS returns the resolved
(real) path instead of the symlink path used during construction.

`PathHelpers.CreateParentDirectory` is the one place that prepares an output file path: every
output file the tool writes (the `--log` file opened by `Context` and the `--results` file
written by `Validation`) passes through it first, so a missing folder is created the same way
everywhere.

#### Unit Collaboration

`TemporaryDirectory` uses `PathHelpers.SafePathCombine` internally (both units are within
the Utilities subsystem) to enforce the path boundary in `GetFilePath`. Any path-traversal
attempt surfaced by `GetFilePath` is detected and rejected by `SafePathCombine`.

#### Error Handling

| Scenario | Behavior |
| --- | --- |
| Directory cannot be created (I/O error, access denied) | Constructor wraps the cause in `InvalidOperationException` |
| `relativePath` is null | `GetFilePath` throws `ArgumentNullException` (from `PathHelpers`) |
| `relativePath` escapes the boundary (e.g. `../x`) | `GetFilePath` throws `ArgumentException` (from `PathHelpers`) |
| Directory deletion fails during disposal | `Dispose` suppresses `IOException` and `UnauthorizedAccessException` |
| Output folder cannot be created | `CreateParentDirectory` propagates the BCL exception to the caller |
