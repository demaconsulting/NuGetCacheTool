---
title: Command-line options
summary: Every option of the tool, and the order in which a run handles them.
aliases:
  - options
  - flags
  - usage
tags:
  - reference
order: 2
see-also:
  - caching
  - self-validation
  - troubleshooting
examples:
  - name: usage
    kind: command
    language: shell
    description: Print the short usage text. It ends with a pointer to this help.
    content: '{{tool}} --help'
    expect: "Run '{{tool}} help' for topics and examples."
  - name: silent-log
    kind: command
    language: shell
    description: Hide the console output and keep it in a log file.
    content: '{{tool}} --silent --log output.log --version'
  - name: unknown-option
    kind: command
    language: shell
    description: An unknown argument is an error, printed even with --silent. Exits 1.
    content: '{{tool}} --silent --unknown'
    exit: 1
    expect: "Error: Unsupported argument '--unknown'"
---
Every operation is an option or a package to cache, given as ID:VERSION. The only command is `{{tool}} help`,
which must be the first argument. Common runs:

```shell
{{tool}} Newtonsoft.Json:13.0.3 NuGet.Common:6.12.1
{{tool}} --silent --log cache.log Newtonsoft.Json:13.0.3
{{tool}} --validate --results validation.trx
```

## Options

Options may be given in any order, mixed with the packages to cache.

- ID:VERSION: Cache a package; repeat for more (more in [[caching]]).
- --silent: Hide console output. Errors still set exit code 1.
- --log FILE: Also write the output to a file. A missing folder is created.
- --validate: Run the self-tests (more in [[self-validation]]).
- --results FILE: With --validate, write the self-test results as .trx or .xml.
- -v, --version: Print only the version.
- -?, -h, --help: Print the short usage text.

## Order of a run

--version, when all arguments are valid, prints only the version and caches nothing. Without it, the tool prints a
banner, then handles the first of --help, --validate, or caching the packages. With no packages, it prints only the
banner and exits 0. So `{{tool}} --silent --log output.log --version` writes the version to the log file only
([[#silent-log]]).

## Errors

An unknown argument (anything that is not an option and has no :VERSION), an option without its value (or with
another option in its place, as in `--log --silent`), or a log file that cannot be opened prints `Error: ...` and
exits 1 ([[#unknown-option]]). These errors are found before --silent and --log take effect, so they are always
printed and never logged. Errors found later, such as a results file that cannot be written, follow --silent and
--log, and also exit 1.

## Help

`{{tool}} help` is a command, not an option, and help must be the first argument; anywhere else it is an unknown
argument. --silent and --log are not help options: `{{tool}} help caching --silent` exits 2, as does an unknown
topic.
