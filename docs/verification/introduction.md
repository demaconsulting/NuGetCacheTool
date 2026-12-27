# Introduction

This document provides the verification design for the NuGet Cache Tool, a .NET command-line
application for caching NuGet packages in the global packages folder.

## Purpose

The purpose of this document is to describe how each requirement for the NuGet Cache Tool is
verified. For every software item — system, subsystem, and unit — this document names the
verification approach, identifies the test scenarios (including boundary conditions and error
paths), describes what is mocked or stubbed, and maps each requirement to at least one named
test scenario. The document does not restate design; it explains how the design is proven correct.

## Scope

This document covers the verification design for the same software items described in the
*NuGet Cache Tool Software Design Document*:

- **NuGetCacheTool** — the system as a whole
- **CLI** — command-line interface subsystem
  - **Context** — argument parser and I/O owner
  - **HelpCommand** — built-in help command
- **SelfTest** — self-validation subsystem
  - **Validation** — self-validation test runner
- **Utilities** — shared utilities subsystem
  - **TemporaryDirectory** — disposable temporary directory
  - **PathHelpers** — safe path combination utilities
- **Program** — entry point and execution orchestrator

The following runtime OTS items are covered, matching the *NuGet Cache Tool Software Design Document*:

- **DemaConsulting.NuGet.Caching** — integration and usage verification.
- **DemaConsulting.TestResults** — integration and usage verification.
- **DemaConsulting.HelpCards** — integration and usage verification.

These runtime OTS packages ship with the tool and are called directly by its source code, so each has
requirement-linked verification design here. The OTS tools (BuildMark, CanvasNet, FileAssert, LintMark,
PrintMark, ReqStream, ReviewMark, SarifMark, SbomMark, SonarMark, SonarScanner, SysML2Tools, TextLint, VersionMark,
xUnit, and YamlLint) never ship; they are verified by the evidence they produce in CI (their
self-validation results, FileAssert assertions, or the test run itself), documented in *OTS Verification*
(`docs/verification/ots.md`) and `docs/verification/ots/tools/`.

The following topics are out of scope:

- The `DemaConsulting.NuGet.CacheTool.Tests` test project itself (its source is the verification
  mechanism, not a verified software item)
- Test infrastructure (xUnit framework, test helpers, Runner utility)
- Build pipeline and CI/CD configuration itself (as distinct from the OTS tooling it invokes,
  which is covered by *OTS Verification* as described above)

## Companion Artifact Structure

Each local software item has corresponding artifacts in parallel directory trees:

- Requirements: `docs/reqstream/nuget-cache-tool.yaml`, `docs/reqstream/nuget-cache-tool/.../{item}.yaml`
- Design: `docs/design/nuget-cache-tool.md`, `docs/design/nuget-cache-tool/.../{item}.md`
- Verification: `docs/verification/nuget-cache-tool.md`, `docs/verification/nuget-cache-tool/.../{item}.md`
- Source: `src/DemaConsulting.NuGet.CacheTool/.../{Item}.cs`
- Tests: `test/DemaConsulting.NuGet.CacheTool.Tests/.../{Item}Tests.cs`

Runtime OTS items have integration/usage verification documentation parallel to system folders:

- Requirements: `docs/reqstream/ots/{ots-name}.yaml`
- Verification: `docs/verification/ots/{ots-name}.md`

OTS tools have the same artifacts under `ots/tools/`: `docs/reqstream/ots/tools/{tool-name}.yaml` and
`docs/verification/ots/tools/{tool-name}.md`.

Review-sets: defined in `.reviewmark.yaml`

## References

- [REF-1] NuGet Cache Tool Releases, available at the demaconsulting/NuGetCacheTool GitHub repository releases page.
