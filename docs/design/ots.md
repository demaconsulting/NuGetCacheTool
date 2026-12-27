# OTS Integration Design

## Selection Criteria

OTS items are selected for the NuGet Cache Tool based on the following criteria:

- **Functionality alignment**: the OTS item must provide the exact capability required, avoiding any
  need to re-implement the feature within the NuGet Cache Tool codebase
- **License compatibility**: the OTS item must be published under a license compatible with the MIT
  License used by the NuGet Cache Tool
- **Organizational provenance**: preference is given to OTS items published by DEMA Consulting, which
  provides full visibility into the implementation, release process, and compliance evidence
- **Minimal API surface**: the OTS item should expose a small, well-defined API that is directly
  callable without wrapper or adapter layers

`DemaConsulting.NuGet.Caching`, `DemaConsulting.TestResults`, and `DemaConsulting.HelpCards` satisfy
all four criteria: they are purpose-built libraries published by DEMA Consulting under the MIT
License, each exposing a minimal, stable API that meets the NuGet Cache Tool's exact needs.

`SysML2Tools` is a build-time dotnet local tool rather than a runtime NuGet package dependency. It
is selected against the same criteria: it is published by DEMA Consulting, licensed compatibly, and
exposes a minimal command-line surface (`lint`, `render`, and `query`) with no wrapper code
required. The CI pipeline invokes `lint` and `render`; the `query` subcommand is used interactively
by AI agents (see the `sysml2tools-query` skill) rather than by any automated pipeline step.

`PrintMark` and `SbomMark` are also published by DEMA Consulting and consumed without wrapper code:
`PrintMark` is a dotnet local tool that compiles each documentation collection to PDF, and `SbomMark` is a
build-time MSBuild package with a companion dotnet local tool that embeds and checks the SBOMs of the package.

## Version Management Policy

OTS package versions are declared as exact NuGet package references in the project file
(`src/DemaConsulting.NuGet.CacheTool/DemaConsulting.NuGet.CacheTool.csproj`). Version information is managed in the
SBOMs that SbomMark embeds in the package, outside of design documentation. Dependabot monitors published OTS packages
and raises pull requests for version upgrades. Each upgrade pull request is evaluated against the full CI/CD test suite
before merging; major-version upgrades additionally require a design review to confirm that the API surface used by the
NuGet Cache Tool remains compatible. `DemaConsulting.HelpCards` is pinned to an exact version; upgrading it requires
re-running the help tests and a review of its integration design.

`SysML2Tools` is pinned to an exact version in `.config/dotnet-tools.json`
(`demaconsulting.sysml2tools.tool`) and restored with `dotnet tool restore` at the start of each
CI job, providing the same reproducibility and audit trail as the other pipeline tools.

## General Integration Approach

The runtime OTS libraries are consumed as NuGet packages declared in the project file. No wrapper classes or abstraction
interfaces are introduced; OTS APIs are called directly from the units that require them. This keeps the integration
surface minimal and directly traceable from source to design:

- `DemaConsulting.NuGet.Caching` is called directly from `Program.RunToolLogic`
- `DemaConsulting.TestResults` serializers are called directly from `Validation.Run`
- `DemaConsulting.HelpCards` is called only from `HelpCommand`, which answers the `help` command
  before a `Context` exists and therefore reports its errors itself

Error handling follows the conventions of the calling unit: exceptions thrown by OTS APIs are caught
at the call site and reported via `context.WriteError`, which sets the process exit code to 1.

`SysML2Tools` is a dotnet local tool invoked as a command-line executable from `lint.ps1` and
`build.yaml`; no wrapper code is written, and it is not referenced by the main project file. A
non-zero exit code from a `sysml2tools` invocation fails the build immediately, consistent with
the GitHub Actions default `fail-fast` behavior.

## Qualification Strategy

OTS items are qualified through integration-test evidence produced by the CI/CD pipeline. The
NuGet Cache Tool's self-validation tests (`--validate`) exercise two of the runtime OTS items
end-to-end in the deployment environment:

- `DemaConsulting.NuGet.Caching` is exercised by `NuGetCache_CachePackage`, which calls
  `NuGetCache.EnsureCachedAsync` against the live NuGet feed
- `DemaConsulting.TestResults` is exercised by `--results` output from `Validation.Run`, which
  invokes `TrxSerializer` or `JUnitSerializer` and asserts the structure of the produced file

`DemaConsulting.HelpCards` is not exercised by self-validation; it is qualified by the help tests of
the tool, which validate the shipped cards and run every command example against the built tool.

Self-validation results are emitted as machine-readable test result files (TRX or JUnit XML)
consumed by the ReqStream traceability tool, providing traceable OTS qualification evidence.
See each OTS item's verification document for the specific test scenarios and pass/fail criteria.

`SysML2Tools` is qualified through its own built-in self-validation mode
(`dotnet sysml2tools --validate --results <trx-file>`), which exercises `lint` and
`render --format svg` against known model fixtures and emits a TRX file consumed by ReqStream.
The pipeline additionally exercises `SysML2Tools` against the real NuGetCacheTool model via
`lint.ps1` and the build-docs job's render step — see *SysML2Tools OTS Design* and
*SysML2Tools Verification*.

## Integration Strategy

### Runtime OTS Items

Runtime OTS items are linked into the tool and ship with it. They are parts of the system in
`docs/sysml2/model/ots.sysml`, and each unit that uses one declares a dependency on it:

| OTS Package | Purpose | Used by |
| --- | --- | --- |
| `DemaConsulting.NuGet.Caching` | NuGet package caching to the global packages folder | `Program` |
| `DemaConsulting.TestResults` | Serializes self-validation results to TRX and JUnit XML | `Validation` |
| `DemaConsulting.HelpCards` | Serves the built-in `help` command from embedded help cards | `HelpCommand` |

They are consumed as NuGet packages declared in the main project file
(`src/DemaConsulting.NuGet.CacheTool/DemaConsulting.NuGet.CacheTool.csproj`).
No wrapper layers or abstraction interfaces are introduced; the OTS APIs are called
directly from the units that need them. See *DemaConsulting.NuGet.Caching Integration Design*,
*DemaConsulting.TestResults Integration Design*, and *DemaConsulting.HelpCards Integration Design*.

### OTS Tools

OTS tools build, test, lint, and document the tool but never ship. They are installed as dotnet
local tools from `.config/dotnet-tools.json` (xUnit as test-project packages) and are parts of the
`Toolchain` in `docs/sysml2/model/tools.sysml`. Their requirements and verification documents are
in `ots/tools/`; PrintMark, SbomMark, and SysML2Tools, which compile this document, embed the SBOMs, and
generate its diagrams, also have a design document there (*PrintMark*, *SbomMark*, and *SysML2Tools OTS Design*):

![OTS Tools](ToolchainView.svg)

- BuildMark — build-notes documentation tool
- CanvasNet — hero image rendering and comparison tool
- FileAssert — document assertion tool
- LintMark — Markdown lint and auto-fix tool
- PrintMark — Markdown-to-PDF document compiler
- ReqStream — requirements traceability tool
- ReviewMark — file review enforcement tool
- SarifMark — SARIF report conversion tool
- SbomMark — package SBOM generation and checking tool
- SonarMark — SonarCloud quality report tool
- SonarScanner — SonarCloud static analysis scanner
- SysML2Tools — architecture model validation and diagram rendering tool
- TextLint — spell-checking tool
- VersionMark — tool-version documentation tool
- xUnit — unit-testing framework
- YamlLint — YAML lint and auto-fix tool

OTS items are verified by evidence from the CI/CD pipeline. Each OTS item's verification document
lists the scenarios that demonstrate the item functions correctly in the deployment environment.
