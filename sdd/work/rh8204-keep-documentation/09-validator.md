Role: validator
Commit: 44a6f480c7ceef596edba51b7a40bf0fd530607d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present in /root/.dotnet |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8204DoNotUsePlaceholderElementsCodeFixProvider.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8204DoNotUsePlaceholderElementsAnalyzerTests.cs |
| scripts/test.sh --project architecture | not run | not build-free; the architecture project runs inside the default run (368 passed) |
| Analyzer self-hosting tests | not run | not build-free; the default run covers them (Analyzer project, 23614 passed) |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 23614 passed / 0 failed / 0 skipped; Formatter 14913 / 0 / 0; Core 1234 / 0 / 0; Cli 930 / 0 / 4; ArchitectureTests 368 / 0 / 0; Tooling 637 / 0 / 0; Playground 633 / 0 / 0 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed / 0 failed / 0 skipped |

Notes on the run:
- The first default run was stopped by the background time limit during the Cli project, so its output is incomplete and is not counted. The whole default run was then repeated from the start and passed (exit 0). Both attempts were the same command; the reported counts are from the complete second run.
- Commits after 44a6f48 (157e7fc through de87c38 are records only, `[skip ci]`) add no source or test change; de87c38 adds only 10-issue-manager.md. The validated tree is 44a6f48.
- The audited SHA in 00-lead.md (157e7fc) differs from 44a6f48 only by the spec checker and audit records; no code changed between them.

## Failures
None.

## Log
/tmp/rh8204-test2.log (default run, complete), /tmp/rh8204-build.log (build), /tmp/rh8204-linecount.log (line-count rows), /tmp/rh8204-test.log (first, interrupted run; not counted)
