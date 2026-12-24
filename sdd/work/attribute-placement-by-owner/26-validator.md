Role: validator
Commit: 553f89c
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (e.g. src/Reihitsu.Analyzer.CodeFixes/Base/ReihitsuCodeFixProviderBase.cs, tests/Reihitsu.Analyzer.Test/Formatting/ParamAndTypevarAttributeListSources.cs) |
| scripts/test.sh --project architecture | not run | diff is not build-free; architecture tests ran in the default run |
| Analyzer self-hosting tests | not run | diff is not build-free; they ran in the default run and in the line-count rows |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | two parallel streams on one build: stream 1 analyzer; stream 2 formatter, core, cli, architecture, tooling, playground (sequential). Together they cover the all) list exactly. No project failed, so no rerun was made |
| line-count rows | ok | 16 passed, 0 failed, 0 skipped of 16 (`scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`). The diff adds lines to test files, so the rows ran |

Validated tree: 553f89c (repair round 3: 18b0052 builds the mark pattern of ParamAndTypevarAttributeListSources.cs at run time). The later HEAD 882c218 adds only 25-auditor.md, so the tree is unchanged.

Counts per project (default run; passed / failed / skipped; from the streams' logs and the timing log):
- Reihitsu.Analyzer.Test: 20790 / 0 / 0
- Reihitsu.Formatter.Test: 13743 / 0 / 0
- Reihitsu.Core.Test: 1151 / 0 / 0
- Reihitsu.Cli.Test: 703 / 0 / 1
- Reihitsu.ArchitectureTests: 368 / 0 / 0
- Reihitsu.Tooling.Test: 636 / 0 / 0
- Reihitsu.Playground.Test: 179 / 0 / 0

Line-count rows (Reihitsu.SelfHosting.Test): 16 / 0 / 0 of 16.

Build: 0 warnings, 0 errors.

## Failures
None.

## Log
Outside the repository, under /tmp/valrun3/:
- build.log (Release build)
- stream1-analyzer.log, stream1.exit
- stream2-formatter.log, stream2-core.log, stream2-cli.log, stream2-architecture.log, stream2-tooling.log, stream2-playground.log, stream2.exit
- linecount.log (line-count rows)
- prepare.log

Timing lines: sdd/work/attribute-placement-by-owner/timing.log (role=validator, entries from 18:21 onward).
