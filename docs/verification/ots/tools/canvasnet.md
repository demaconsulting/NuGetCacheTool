## CanvasNet Verification

This document provides the verification evidence for the `CanvasNet` OTS software item.

### Required Functionality

DemaConsulting.CanvasNet.Tool renders diagram blocks of the Markdown documents through the Pandoc filter
`docs/filters/canvasnet.lua`, which every document definition runs.

### Verification Approach

The CI build-docs job runs `dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx`
before the first document is compiled, exercising the tool's built-in self-validation suite and recording
the results for ReqStream. Every Pandoc step of the job then runs the CanvasNet filter, and FileAssert
checks each generated document.

### Test Scenarios

#### CanvasNetTool_PandocFilter

**Scenario**: Self-validation runs the tool as a Pandoc filter over a document with a diagram block.

**Expected**: The diagram block is replaced by the rendered image.

**Requirement coverage**: `NuGetCache-OTS-CanvasNet-PandocFilter`.

#### CanvasNetTool_RenderMermaid

**Scenario**: Self-validation renders a Mermaid diagram.

**Expected**: An image of the diagram is written.

**Requirement coverage**: `NuGetCache-OTS-CanvasNet-PandocFilter`.

#### CanvasNetTool_RenderSvg

**Scenario**: Self-validation renders a drawing to SVG.

**Expected**: A well-formed SVG file is written.

**Requirement coverage**: `NuGetCache-OTS-CanvasNet-PandocFilter`.
