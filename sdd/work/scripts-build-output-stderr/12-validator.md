Role: validator
Commit: b2fd8cb1e3b47bcf93684825ce57aeb93301a650
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths and scripts/ paths changed (tests/Reihitsu.Tooling.Test, scripts/*.sh) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 17232/0 failed; Formatter 12090/0; Core 1071/0; Cli 683 passed, 1 skipped, 0 failed; ArchitectureTests 331/0; Tooling 572/0; Playground 175/0 |
| line-count rows | ok | selfhosting filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

Diff adds lines to test files (InjectedBuildDiagnostic.cs, StandInDotnetFixture.cs, ScriptBuildWarningTests.cs, ScriptOutputStreamTests.cs, TraceScriptBuildOutputTests.cs), so the default run and the line-count rows both ran.
Commit b2fd8cb1e3b47bcf93684825ce57aeb93301a650 is the audited tree 9919716 plus handover-only commits (10-spec-checker, 11-auditor, 00-lead); no code change since the audit.

## Failures
None.

## Log
/tmp/val-prepare.log, /tmp/val-build.log, /tmp/val-test.log, /tmp/val-linecount.log (outside the repository)
