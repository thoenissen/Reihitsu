Role: validator
Commit: 55e5ea5ce68cba35ccd895240092c413415427dc
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider.cs (the sdd/work .md files are docs) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff does not touch documentation/rules |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 17057/0 failed; Formatter 11745/0; Core 1071/0; Cli 668 passed, 1 skipped, 0 failed; ArchitectureTests 331/0; Tooling 506/0; Playground 175/0 |
| line-count rows | not run | diff adds no lines to a test project (only src/ changed in code) |

## Failures
None.

## Log
/tmp/rh8309-build.log (build)
/tmp/rh8309-test2.log (full default run, complete, exit 0)

Note: an earlier default run (/tmp/rh8309-test.log) was stopped by the harness time limit during the Tooling project; it was not a test result. The full run was repeated with the same command and completed green.
