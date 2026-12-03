## SonarScanner Verification

This document provides the verification evidence for the `SonarScanner` OTS software item.

### Required Functionality

dotnet-sonarscanner wraps the CI build and test run, collects the analyzer results and OpenCover coverage,
and submits them to SonarCloud, whose quality gate SonarMark reports in the Code Quality document.

### Verification Approach

SonarScanner has no self-validation, so it is verified by the evidence of its CI run. After the
`dotnet dotnet-sonarscanner end` step, the CI build job runs
`dotnet fileassert --results artifacts/fileassert-sonarscanner-{os}.trx sonarscanner`, which asserts that the
scanner wrote its `report-task.txt` file with the identifier of the analysis task it submitted to
SonarCloud.

### Test Scenarios

#### SonarScanner_AnalysisSubmitted

**Scenario**: The CI build job runs the SonarScanner `begin` and `end` steps around the build and tests.

**Expected**: The scanner writes `.sonarqube/**/report-task.txt` containing `ceTaskId=`.

**Requirement coverage**: `NuGetCache-OTS-SonarScanner`.
