# NuGet Cache Tool Design Introduction

## Purpose

This document provides the design overview for the NuGet Cache Tool, a .NET global
tool that ensures NuGet packages are cached in the global packages folder. It serves
as the entry point for design documentation, guiding reviewers and maintainers through
the software structure and folder layout.

## Scope

This design documentation covers the following software items:

Local items:

- **NuGetCacheTool**: system, subsystem, and unit design for all local components.

Runtime OTS items:

- **DemaConsulting.NuGet.Caching**: integration and usage design.
- **DemaConsulting.TestResults**: integration and usage design.
- **DemaConsulting.HelpCards**: integration and usage design.

OTS tools:

- **PrintMark**, **SbomMark**, and **SysML2Tools**: integration and usage design (the OTS tools with a dedicated
  design document: PrintMark compiles this document, SbomMark embeds the SBOMs of the package, and SysML2Tools
  generates the SysML2 model and diagrams referenced below).
- The other OTS tools are listed with the `Toolchain` in *OTS Integration Design*.

It applies to the current release and all subsequent releases until superseded.

The following topics are out of scope:

- External library internals
- Build pipeline configuration
- Test projects (`DemaConsulting.NuGet.CacheTool.Tests`)
- The integration design of the other OTS tools (BuildMark, CanvasNet, FileAssert, LintMark,
  ReqStream, ReviewMark, SarifMark, SonarMark, SonarScanner, TextLint, VersionMark, xUnit,
  and YamlLint); see *OTS Verification* in the verification documentation for their requirements and
  verification coverage

## Software Structure

The software structure is modeled in SysML2 under `docs/sysml2/` and rendered to the
diagram below by SysML2Tools as part of the build pipeline. AI agents should query the
SysML2 model directly (see the `sysml2tools-query` skill) rather than parsing this
diagram or the prose below. The system captures the shipped runtime composition only: its
subsystems, units, and the runtime OTS libraries (`docs/sysml2/model/ots.sysml`). The OTS tools
never ship; they are parts of the `Toolchain` in `docs/sysml2/model/tools.sysml`, drawn in
*OTS Integration Design*.

![Software Structure](SoftwareStructureView.svg)

The diagram below complements the structure view by showing how data flows at run time: the
`nuget-cache` Program entry point passes the command-line flags to the Cli subsystem, whose Context
owns the output streams and exit code; for each `package:version` argument Program calls the
DemaConsulting.NuGet.Caching OTS library, which ensures the package is in the global packages folder
and returns its cache path; SelfTest runs the built-in checks using the Utilities helpers.

![NuGet Cache Tool architecture: the nuget-cache Program entry point passes flags to the Cli subsystem,
hands each package:version argument to the DemaConsulting.NuGet.Caching library which downloads it from
the NuGet feeds into the global packages folder only if missing, and the tool produces the cached package,
its cache path, and an exit code, with Utilities and SelfTest providing helpers and built-in checks](architecture.svg)

## Folder Layout

- **src/** - source files and projects
  - **DemaConsulting.NuGet.CacheTool/** - NuGetCacheTool system source
    - **Cli/** - CLI subsystem (`Context.cs` and `HelpCommand.cs`)
    - **Help/** - built-in help cards, embedded in the tool assembly
    - **SelfTest/** - SelfTest subsystem
    - **Utilities/** - Utilities subsystem

## Companion Artifact Structure

Each local software item has corresponding artifacts in parallel directory trees:

- Requirements: `docs/reqstream/nuget-cache-tool.yaml`, `docs/reqstream/nuget-cache-tool/.../{item}.yaml`
- Design: `docs/design/nuget-cache-tool.md`, `docs/design/nuget-cache-tool/.../{item}.md`
- Verification: `docs/verification/nuget-cache-tool.md`, `docs/verification/nuget-cache-tool/.../{item}.md`
- Source: `src/DemaConsulting.NuGet.CacheTool/.../{Item}.cs`
- Tests: `test/DemaConsulting.NuGet.CacheTool.Tests/.../{Item}Tests.cs`

Runtime OTS items have integration/usage design documentation parallel to system folders:

- Requirements: `docs/reqstream/ots/{ots-name}.yaml`
- Design: `docs/design/ots/{ots-name}.md`
- Verification: `docs/verification/ots/{ots-name}.md`

OTS tools have the same artifacts under `ots/tools/`: requirements in
`docs/reqstream/ots/tools/{tool-name}.yaml`, verification in `docs/verification/ots/tools/{tool-name}.md`,
and, for SysML2Tools only, design in `docs/design/ots/tools/sysml2tools.md`.

Review-sets: defined in `.reviewmark.yaml`

## References

- [REF-1] NuGet Cache Tool Releases, available at the demaconsulting/NuGetCacheTool GitHub repository releases page.
