Role: validator
Commit: de943f5
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (e.g. src/Reihitsu.Analyzer.CodeFixes/Base/ReihitsuCodeFixProviderBase.cs, src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs, src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs, and others) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; the line-count rows below run the same self-hosting project |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | two parallel streams on one build: stream 1 analyzer; stream 2 formatter, core, cli, architecture, tooling, playground (sequential). Together they cover the all) list exactly. No project failed, so no rerun was made. Counts below |
| line-count rows | failed | 14 passed, 2 failed of 16 (`scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`). The diff adds lines to test files, so the rows ran |

Counts per project (default run, from the timing log; passed / failed / skipped):
- Reihitsu.Analyzer.Test: 20790 / 0 / 0
- Reihitsu.Formatter.Test: 13743 / 0 / 0
- Reihitsu.Core.Test: 1151 / 0 / 0
- Reihitsu.Cli.Test: 703 / 0 / 1
- Reihitsu.ArchitectureTests: 368 / 0 / 0
- Reihitsu.Tooling.Test: 636 / 0 / 0
- Reihitsu.Playground.Test: 179 / 0 / 0

Line-count rows (Reihitsu.SelfHosting.Test): 14 / 2 / 0 of 16.

## Failures
Both failures are `AnalyzerReportsNoViolationsOnOwnSourceCode`, on the rows of the two rules (RH2008 and RH2111), and both stop at the same compilation error, not at a line-count violation:

- `AnalyzerReportsNoViolationsOnOwnSourceCode ("RH2008MethodsShouldNotExceedTheLineLimitAnalyzer")`
  Assertion failed.
  Self-hosting compilation for project 'Reihitsu.Analyzer.Test' reported 1 error(s). This usually indicates missing references or invalid source:
  tests/Reihitsu.Analyzer.Test/Formatting/ParamAndTypevarAttributeListSources.cs:305 [CS8795] Partial method 'ParamAndTypevarAttributeListSources.MarkRegex()' must have an implementation part because it has accessibility modifiers.

- `AnalyzerReportsNoViolationsOnOwnSourceCode ("RH2111TypesShouldNotExceedTheLineLimitAnalyzer")`
  Assertion failed.
  Self-hosting compilation for project 'Reihitsu.Analyzer.Test' reported 1 error(s). This usually indicates missing references or invalid source:
  tests/Reihitsu.Analyzer.Test/Formatting/ParamAndTypevarAttributeListSources.cs:305 [CS8795] Partial method 'ParamAndTypevarAttributeListSources.MarkRegex()' must have an implementation part because it has accessibility modifiers.

The line-count rows are not part of the default run, so the default streams are unaffected. The rows were not rerun: a compile error reported by the same file in both rows is not a flake, and a rerun is not a verdict (validator rule).

## Log
Outside the repository, under /tmp/valrun/:
- build.log (Release build)
- stream1-analyzer.log, stream1.exit
- stream2-formatter.log, stream2-core.log, stream2-cli.log, stream2-architecture.log, stream2-tooling.log, stream2-playground.log, stream2.exit
- linecount.log (line-count rows)
- prepare.log

Timing lines: sdd/work/attribute-placement-by-owner/timing.log (role=validator).

Note: HEAD advanced to 58e74e9 (spec checker handover only, 22-spec-checker.md) during the run; the validated tree is de943f5, and the two differ only in that file.
