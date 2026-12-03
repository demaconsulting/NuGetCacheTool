### PathHelpers Verification

This document describes the unit-level verification design for the `PathHelpers` unit. It defines
the test scenarios, dependency usage, and requirement coverage for `PathHelpers.cs`.

#### Verification Approach

`PathHelpers` is verified with unit tests defined in `PathHelpersTests.cs`. The tests exercise
all supported path combinations, boundary conditions, and error paths. No external dependencies
are involved; the tests call `PathHelpers.SafePathCombine` and `PathHelpers.CreateParentDirectory`
directly. `CreateParentDirectory` is tested against real folders inside a `TemporaryDirectory`,
which each test creates and deletes afterward.

#### Dependencies

No dependencies are mocked. `PathHelpers.SafePathCombine` is a pure static method with no
external collaborators; `PathHelpers.CreateParentDirectory` uses the real file system.

#### Test Environment

PathHelpers unit tests run under the standard xUnit v3 test runner within the
`DemaConsulting.NuGet.CacheTool.Tests` project. `PathHelpers.SafePathCombine` is a pure static
method with no I/O or external dependencies, so no special environment setup is required. The
`CreateParentDirectory` tests create their folders and files inside a `TemporaryDirectory`.

#### Acceptance Criteria

The PathHelpers unit test suite passes when all of the following conditions are met:

- All test scenarios defined in `PathHelpersTests.cs` pass.
- All boundary and error-path scenarios produce the expected exception type with the expected
  message content.
- `CreateParentDirectory` creates every missing folder of an output file path, keeps an existing
  folder's contents, throws an `IOException` when a file has the folder's name, throws
  `ArgumentNullException` for a null path, and throws `ArgumentException` for an empty or blank
  path.
- Every PathHelpers unit requirement is covered by at least one passing scenario, per the
  ReqStream trace matrix.
- Every PathHelpers unit requirement is covered by at least one passing scenario, per the
  ReqStream trace matrix.

#### Test Scenarios

##### PathHelpers_SafePathCombine_ValidPaths_CombinesCorrectly

**Scenario**: `SafePathCombine` is called with a valid base and relative path.

**Expected**: Returns the path equal to `Path.Combine(basePath, relativePath)`.

**Requirement coverage**: `NuGetCache-PathHelpers-SafePathCombine`.

##### PathHelpers_SafePathCombine_PathTraversalWithDoubleDots_ThrowsArgumentException

**Scenario**: `SafePathCombine` is called with `"../etc/passwd"` as the relative path.

**Expected**: `ArgumentException` is thrown with "Invalid path component" in the message.

**Requirement coverage**: `NuGetCache-PathHelpers-SafePathCombine`.

##### PathHelpers_SafePathCombine_DoubleDotsInMiddle_ThrowsArgumentException

**Scenario**: `SafePathCombine` is called with `"subfolder/../../../etc/passwd"`.

**Expected**: `ArgumentException` is thrown with "Invalid path component" in the message.

**Requirement coverage**: `NuGetCache-PathHelpers-SafePathCombine`.

##### PathHelpers_SafePathCombine_UnixAbsolutePath_ThrowsArgumentException

**Scenario**: `SafePathCombine` is called with `"/etc/passwd"` as the relative path.

**Expected**: `ArgumentException` is thrown.

**Requirement coverage**: `NuGetCache-PathHelpers-SafePathCombine`.

##### PathHelpers_SafePathCombine_WindowsAbsolutePath_ThrowsArgumentException

**Scenario**: `SafePathCombine` is called with `@"C:\Windows\System32"` as the relative path
(Windows only; test skips on non-Windows).

**Expected**: `ArgumentException` is thrown.

**Requirement coverage**: `NuGetCache-PathHelpers-SafePathCombine`.

##### PathHelpers_SafePathCombine_RootedPathInsideBase_ThrowsArgumentException

**Scenario**: `SafePathCombine` is called with a rooted `relativePath` that already resolves
inside `basePath` (for example, `basePath` combined with itself to form the rooted input).

**Expected**: `ArgumentException` is thrown with "Invalid path component" in the message, proving
the rooted-path rejection happens upfront rather than only after resolving whether the result
escapes `basePath`.

**Requirement coverage**: `NuGetCache-PathHelpers-SafePathCombine`.

##### PathHelpers_SafePathCombine_CurrentDirectoryReference_CombinesCorrectly

**Scenario**: `SafePathCombine` is called with `"./subfolder/file.txt"`.

**Expected**: Returns the path equal to `Path.Combine(basePath, relativePath)`.

**Requirement coverage**: `NuGetCache-PathHelpers-SafePathCombine`.

##### PathHelpers_SafePathCombine_NestedPaths_CombinesCorrectly

**Scenario**: `SafePathCombine` is called with a deeply nested relative path.

**Expected**: Returns the path equal to `Path.Combine(basePath, relativePath)`.

**Requirement coverage**: `NuGetCache-PathHelpers-SafePathCombine`.

##### PathHelpers_SafePathCombine_EmptyRelativePath_ReturnsBasePath

**Scenario**: `SafePathCombine` is called with an empty string as the relative path.

**Expected**: Returns the path equal to `Path.Combine(basePath, "")`.

**Requirement coverage**: `NuGetCache-PathHelpers-SafePathCombine`.

##### PathHelpers_SafePathCombine_DoubleDotPrefix_CombinesCorrectly

**Scenario**: `SafePathCombine` is called with `"..data/file.txt"` (a filename starting with
`..` but not a traversal component).

**Expected**: Returns the path equal to `Path.Combine(basePath, relativePath)`.

**Requirement coverage**: `NuGetCache-PathHelpers-SafePathCombine`.

##### PathHelpers_SafePathCombine_NullBase_ThrowsArgumentNullException

**Scenario**: `SafePathCombine` is called with `null` as the base path.

**Expected**: `ArgumentNullException` is thrown.

**Requirement coverage**: `NuGetCache-PathHelpers-NullArguments`.

##### PathHelpers_SafePathCombine_NullRelative_ThrowsArgumentNullException

**Scenario**: `SafePathCombine` is called with `null` as the relative path.

**Expected**: `ArgumentNullException` is thrown.

**Requirement coverage**: `NuGetCache-PathHelpers-NullArguments`.

##### PathHelpers_CreateParentDirectory_MissingFolder_CreatesFolder

**Scenario**: `CreateParentDirectory` is called with the path of a file two folder levels below a
folder that does not exist.

**Expected**: Both folders are created and the file itself is not.

**Requirement coverage**: `NuGetCache-PathHelpers-OutputFolder`.

##### PathHelpers_CreateParentDirectory_ExistingFolder_KeepsContents

**Scenario**: `CreateParentDirectory` is called with the path of a new file in an existing folder
that already holds a file.

**Expected**: No exception is thrown and the existing file is unchanged.

**Requirement coverage**: `NuGetCache-PathHelpers-OutputFolder`.

##### PathHelpers_CreateParentDirectory_FolderIsFile_ThrowsIOException

**Scenario**: `CreateParentDirectory` is called with the path of a file whose folder name is taken
by an existing file.

**Expected**: An `IOException` is thrown, so the caller can report the failure.

**Requirement coverage**: `NuGetCache-PathHelpers-OutputFolder`.

##### PathHelpers_CreateParentDirectory_NullPath_ThrowsArgumentNullException

**Scenario**: `CreateParentDirectory` is called with `null` as the file path.

**Expected**: `ArgumentNullException` is thrown.

**Requirement coverage**: `NuGetCache-PathHelpers-OutputFolder`.

##### PathHelpers_CreateParentDirectory_EmptyPath_ThrowsArgumentException

**Scenario**: `CreateParentDirectory` is called with an empty string and with a blank string.

**Expected**: `ArgumentException` is thrown for each.

**Requirement coverage**: `NuGetCache-PathHelpers-OutputFolder`.
