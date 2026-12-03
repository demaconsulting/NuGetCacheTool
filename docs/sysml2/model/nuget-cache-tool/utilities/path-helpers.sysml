package NuGetCacheTool_PathHelpers {
    private import SoftwareItemMetadata::*;

    part def PathHelpers {
        doc /* Path utility: safe path combination that prevents path-traversal attacks, and creation of the folder of an output file. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.NuGet.CacheTool/Utilities/PathHelpers.cs");
            testFiles = ("test/DemaConsulting.NuGet.CacheTool.Tests/Utilities/PathHelpersTests.cs");
            designFiles = ("docs/design/nuget-cache-tool/utilities/path-helpers.md");
            verificationFiles = ("docs/verification/nuget-cache-tool/utilities/path-helpers.md");
            requirementFiles = ("docs/reqstream/nuget-cache-tool/utilities/path-helpers.yaml");
        }
    }
}
