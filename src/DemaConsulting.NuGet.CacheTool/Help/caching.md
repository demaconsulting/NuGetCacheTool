---
title: Caching packages
summary: Cache packages by id and version, and read the folder that each run prints.
aliases:
  - cache
  - packages
  - package
tags:
  - reference
order: 3
see-also:
  - nuget-config
  - troubleshooting
examples:
  - name: one
    kind: snippet
    language: shell
    save-as: cache-one.sh
    description: Cache one package from nuget.org.
    content: |
      {{tool}} Newtonsoft.Json:13.0.3
  - name: many
    kind: snippet
    language: shell
    save-as: cache-many.sh
    description: Cache two packages in one run.
    content: |
      {{tool}} Newtonsoft.Json:13.0.3 NuGet.Common:6.12.1
  - name: no-version
    kind: command
    language: shell
    description: A package without a version is an unknown argument. Exits 1.
    content: '{{tool}} Newtonsoft.Json'
    exit: 1
    expect: "Error: Unsupported argument 'Newtonsoft.Json'"
  - name: latest
    kind: command
    language: shell
    description: Only exact versions are accepted. Exits 1.
    content: '{{tool}} Newtonsoft.Json:latest'
    exit: 1
    expect: 'is not a valid version string'
---
Give each package as one ID:VERSION argument, with an exact version. The tool downloads the packages that are not
yet in the global packages folder and prints the folder of each one:

```shell
{{tool}} Newtonsoft.Json:13.0.3 NuGet.Common:6.12.1
```

This needs nuget.org, or the feeds of your nuget.config (more in [[nuget-config]]).

## Output

After the banner, the tool prints one line per package: the folder of the package in the global packages folder,
CACHE/ID/VERSION with the id in lower case. A build script can read the files of the package from there, for
example a tool in its tools folder.

## Packages and versions

- Argument: Split at the first `:`; both parts must be present. A package without a version is an unknown argument
  ([[#no-version]]).
- Dependencies: Only the packages named on the command line are cached. Their dependencies are not resolved and not
  downloaded, so list every package that you need, each with its exact version.
- Version: Must be exact, such as `13.0.3` or `2.0.0-beta.1`. Ranges, wildcards such as `13.*`, and `latest` are not
  accepted ([[#latest]]). A short version is normalized: `1.0` is cached as `1.0.0`.
- Already cached: A package that is already in the global packages folder is not downloaded again, and no feed is
  contacted for it. Running the same command twice is safe and fast.

## Failures

A package that cannot be downloaded prints `Error caching ID:VERSION: ...`; the tool goes on with the other packages
and exits 1. An invalid version stops the run at once and, like an argument error, is printed even with --silent and
is not logged (more in [[troubleshooting]]).
