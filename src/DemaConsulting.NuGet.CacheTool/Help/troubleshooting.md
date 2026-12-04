---
title: Errors and exit codes
summary: What the exit codes mean, and how to fix the common error messages.
aliases:
  - errors
  - exit-codes
tags:
  - troubleshooting
order: 6
see-also:
  - command-line
  - caching
  - nuget-config
examples:
  - name: unknown-option
    kind: command
    language: shell
    description: An unknown argument. Exits 1.
    content: '{{tool}} --unknown'
    exit: 1
    expect: "Error: Unsupported argument '--unknown'"
  - name: silent-error
    kind: command
    language: shell
    description: An invalid version is printed even with --silent. Exits 1.
    content: '{{tool}} --silent Newtonsoft.Json:latest'
    exit: 1
    expect: 'is not a valid version string'
  - name: no-log-file
    kind: command
    language: shell
    description: --log without a file name. Exits 1.
    content: '{{tool}} --log'
    exit: 1
    expect: 'Error: --log requires a filename argument'
  - name: unknown-topic
    kind: command
    language: shell
    description: A help topic that does not exist. Exits 2.
    content: '{{tool}} help no-such-topic'
    exit: 2
    expect: "Unknown help card 'no-such-topic'"
---
Find the message you see, then apply the fix after it. Errors are printed to standard error and set the exit code.

- `Unsupported argument`: A misspelled option, a package without :VERSION, or help that is not the first argument.
  Check the spelling (more in [[command-line]]; example: [[#unknown-option]]).
- `requires a filename argument` and similar: The option before it needs a value ([[#no-log-file]]).
- `Failed to open log file`: The folder of --log cannot be created, for example because a file has its name, or the
  file is locked or not writable. A missing folder is created.
- `is not a valid version string`: Use an exact version (more in [[caching]]).
- `was not found in any configured NuGet source`: No enabled feed has that id and version. Check the spelling and
  the feeds (more in [[nuget-config]]). Lines that start with `-` name feeds that failed.
- `HTTP 401 (Unauthorized)` or `HTTP 403 (Forbidden)`: The feed needs credentials, or rejected them. Check
  packageSourceCredentials or the credential provider (more in [[nuget-config]]).
- `'NUGET_PACKAGES' must contain an absolute path`: Set NUGET_PACKAGES to an absolute folder, such as
  `$PWD/.offline-cache` (more in [[nuget-config]]).
- `Unsupported results file format`: --results takes .trx or .xml.
- `Failed to write results file`: The folder of --results cannot be created, or the file is locked or not writable.
- `Unknown help card`: The topic does not exist. The message lists the topics ([[#unknown-topic]]).

## Exit codes

- 0: Success.
- 1: An error, a package not cached, or a failed self-test.
- 2: A wrong help argument or an unknown help topic.

An invalid nuget.config or a relative NUGET_PACKAGES path also prints `Error: ...` and exits 1. Only a defect in
the tool ends with `Unexpected error:`, an unhandled exception, and another non-zero code.

## Silent runs and the log file

Errors found during a run, such as a package that is not found, are hidden by --silent and kept in the --log file.
Errors in the arguments, an invalid version, a log file that cannot be opened, and an invalid NuGet configuration
stop the tool at once: they are always printed and never reach the log file ([[#silent-error]]).
