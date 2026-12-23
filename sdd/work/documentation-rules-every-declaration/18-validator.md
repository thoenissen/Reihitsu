Role: validator
Commit: 7d48035da8e6d94713bbe686318ea83ab65938f6
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (DocumentationAnalysisUtilities.cs, RH8102/8103/8109/8110/8202 analyzers, 11 test files), plus non-Markdown paths (specs, requirement-ids.txt, change doc, work docs) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; the default run includes the Analyzer project's self-hosting tests |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | default set, see the per-project list below |
| line-count rows | ok | `--no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed |

Per-project results of the default run (`--no-build`, tree 7d48035):
- Reihitsu.Analyzer.Test: 18104 passed, 0 failed, 0 skipped
- Reihitsu.Formatter.Test: 13382 passed, 0 failed, 0 skipped
- Reihitsu.Core.Test: 1126 passed, 0 failed, 0 skipped
- Reihitsu.Cli.Test: 703 passed, 0 failed, 1 skipped
- Reihitsu.ArchitectureTests: 367 passed, 0 failed, 0 skipped
- Reihitsu.Tooling.Test: 629 passed, 0 failed, 0 skipped
- Reihitsu.Playground.Test: 179 passed, 0 failed, 0 skipped
- Exit code of the default run: 0

## Failures
None.

## Log
Build output: /tmp/validator18-build.log
Default run (exit 0): /tmp/validator18-test.log
Line-count rows (exit 0): /tmp/validator18-linecount.log
Timing log: sdd/work/documentation-rules-every-declaration/timing.log (not staged)
