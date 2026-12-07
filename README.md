# NuGet Cache Tool

[![GitHub forks][badge-forks]][link-forks]
[![GitHub stars][badge-stars]][link-stars]
[![GitHub contributors][badge-contributors]][link-contributors]
[![License][badge-license]][link-license]
[![Build][badge-build]][link-build]
[![Quality Gate][badge-quality]][link-quality]
[![Security][badge-security]][link-security]
[![NuGet][badge-nuget]][link-nuget]

![NuGet Cache Tool banner: the NuGetCacheTool name with the tagline 'Every package, cached. Every build, offline.'
and the command 'nuget-cache Newtonsoft.Json:13.0.3'. Package:version arguments, NuGet feeds serving .nupkg files,
and the --log and --silent options flow on curved arrows into the nuget-cache .NET tool, and arrows lead out to the
packages cached in the global packages folder, one cache path per package on standard output, a pass or fail exit
code, and a log file][hero]

DEMA Consulting NuGet cache management tool for .NET developers.

## Overview

NuGet Cache Tool is a .NET global tool that ensures NuGet packages are cached in the
global packages folder. It is designed for CI/CD pipelines and build environments where
packages need to be pre-populated to enable offline or air-gapped operations. The tool
accepts one or more `package:version` arguments, downloads each package to the global
NuGet cache if not already present, and optionally outputs the resolved cache path.

The workflow below shows how to use it: install the tool and choose the packages to cache, run `nuget-cache` on a
build machine or in a CI job, and use the cached packages, their printed paths, and the exit code in later build
steps, offline builds, and CI gates.

![NuGet Cache Tool workflow: install the tool and choose package:version arguments and NuGet feeds, run nuget-cache
with one or more packages and the optional log and silent options, get the packages cached in the global packages
folder, one cache path per package, errors on stderr, and a pass/fail exit code, then use them in later build steps,
offline builds, scripts and pipelines, or as a CI gate][workflow]

## Features

This tool provides:

- **NuGet Package Caching**: Cache NuGet packages to the global packages folder
- **Multiple Packages**: Specify multiple packages in a single command
- **Package Path Output**: Output the path to each cached package
- **Self-Validation**: Built-in validation tests with TRX/JUnit output
- **Built-in Help**: `nuget-cache help` serves Markdown help cards ([DemaConsulting.HelpCards][link-helpcards])
  with runnable examples, search, and JSON output for AI agents
- **Multi-Platform Support**: Builds and runs on Windows, Linux, and macOS
- **Multi-Runtime Support**: Targets .NET 10 and 11

## Installation

Install the tool globally using the .NET CLI:

```bash
dotnet tool install -g DemaConsulting.NuGet.CacheTool
```

## Usage

```bash
# Cache a specific NuGet package
nuget-cache DemaConsulting.NuGet.Caching:0.1.0

# Cache multiple packages
nuget-cache Newtonsoft.Json:13.0.3 NuGet.Common:6.12.1

# Display version
nuget-cache --version

# Display help
nuget-cache --help

# List the built-in help topics, then read one
nuget-cache help
nuget-cache help getting-started

# Run self-validation
nuget-cache --validate

# Save validation results
nuget-cache --validate --results results.trx

# Silent mode with logging
nuget-cache --silent --log output.log
```

## Building

```pwsh
pwsh ./build.ps1 -All
```

## Command-Line Options

| Option | Description |
| ------------------------- | ------------------------------------------------------------ |
| `-v`, `--version` | Display version information |
| `-?`, `-h`, `--help` | Display help message |
| `--silent` | Suppress console output |
| `--validate` | Run self-validation |
| `--results <file>` | Write results to file (`.trx`=TRX, `.xml`=JUnit XML) |
| `--log <file>` | Write output to log file |
| `[package]:[version]` | Cache the specified NuGet package |

## Documentation

Generated documentation includes:

- **Build Notes**: Release information and changes
- **User Guide**: Comprehensive usage documentation
- **Code Quality Report**: CodeQL and SonarCloud analysis results
- **Requirements**: Functional and non-functional requirements
- **Requirements Justifications**: Detailed requirement rationale
- **Trace Matrix**: Requirements to test traceability

## User Guide

The NuGet Cache Tool User Guide is available on the
[NuGet Cache Tool releases page](https://github.com/demaconsulting/NuGetCacheTool/releases).

## Contributing

See [CONTRIBUTING.md](https://github.com/demaconsulting/NuGetCacheTool/blob/main/CONTRIBUTING.md) for contribution
guidelines.

## License

Copyright (c) DEMA Consulting. Licensed under the MIT License. See [LICENSE][link-license] for details.

By contributing to this project, you agree that your contributions will be licensed under the MIT License.

## Support

- [Report a bug or request a feature](https://github.com/demaconsulting/NuGetCacheTool/issues)
- [Ask a question or start a discussion](https://github.com/demaconsulting/NuGetCacheTool/discussions)

<!-- Badge References -->
[badge-forks]: https://img.shields.io/github/forks/demaconsulting/NuGetCacheTool?style=plastic
[badge-stars]: https://img.shields.io/github/stars/demaconsulting/NuGetCacheTool?style=plastic
[badge-contributors]: https://img.shields.io/github/contributors/demaconsulting/NuGetCacheTool?style=plastic
[badge-license]: https://img.shields.io/github/license/demaconsulting/NuGetCacheTool?style=plastic
[badge-build]: https://img.shields.io/github/actions/workflow/status/demaconsulting/NuGetCacheTool/build_on_push.yaml?style=plastic
[badge-quality]: https://sonarcloud.io/api/project_badges/measure?project=demaconsulting_NuGetCacheTool&metric=alert_status
[badge-security]: https://sonarcloud.io/api/project_badges/measure?project=demaconsulting_NuGetCacheTool&metric=security_rating
[badge-nuget]: https://img.shields.io/nuget/v/DemaConsulting.NuGet.CacheTool?style=plastic

<!-- Link References -->
[hero]: https://raw.githubusercontent.com/demaconsulting/NuGetCacheTool/main/docs/images/hero.png
[workflow]: https://raw.githubusercontent.com/demaconsulting/NuGetCacheTool/main/docs/images/workflow.png
[link-forks]: https://github.com/demaconsulting/NuGetCacheTool/network/members
[link-stars]: https://github.com/demaconsulting/NuGetCacheTool/stargazers
[link-contributors]: https://github.com/demaconsulting/NuGetCacheTool/graphs/contributors
[link-license]: https://github.com/demaconsulting/NuGetCacheTool/blob/main/LICENSE
[link-build]: https://github.com/demaconsulting/NuGetCacheTool/actions/workflows/build_on_push.yaml
[link-quality]: https://sonarcloud.io/dashboard?id=demaconsulting_NuGetCacheTool
[link-security]: https://sonarcloud.io/dashboard?id=demaconsulting_NuGetCacheTool
[link-nuget]: https://www.nuget.org/packages/DemaConsulting.NuGet.CacheTool
[link-helpcards]: https://www.nuget.org/packages/DemaConsulting.HelpCards
