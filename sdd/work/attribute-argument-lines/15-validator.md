Role: validator
Commit: e23f3c9 (tree of audited SHA ca0d52a plus run-state commit)
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed, plus non-Markdown files (.editorconfig, Reihitsu.sln, sdd/specs/requirement-ids.txt, C# sources) |
| scripts/test.sh --project architecture | not run | diff is not build-free; architecture tests ran in lane 2 of the default run |
| Analyzer self-hosting tests | not run | not a build-free diff; SelfHosting project ran in the line-count rows |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | two lanes at the same time, together covering every project of the all) branch (analyzer, formatter, core, cli, architecture, tooling, playground); see below |
| line-count rows | ok | diff adds lines to test C# files; `--no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed |

Default-run counts (passed / failed / skipped):
- Reihitsu.Analyzer.Test: 28996 / 0 / 0 (lane 1)
- Reihitsu.Formatter.Test: 15568 / 0 / 0 (lane 2)
- Reihitsu.Core.Test: 1292 / 0 / 0 (lane 2)
- Reihitsu.Cli.Test: 935 / 0 / 4 (lane 2)
- Reihitsu.ArchitectureTests: 375 / 0 / 0 (lane 2)
- Reihitsu.Tooling.Test: 653 / 0 / 0 (lane 2)
- Reihitsu.Playground.Test: 332 / 0 / 0 (lane 2)
- Reihitsu.SelfHosting.Test, line-count rows only: 16 / 0 / 0 (lane 1)

Lane 1 ran analyzer, then the line-count rows. Lane 2 ran formatter, core, cli, architecture, tooling, playground in that order. Together they cover every project of the all) branch of scripts/test.sh.

## Failures
None.

## Log
/tmp/validator-run-all.log (per-project output of both lanes and the line-count rows; build output in /tmp/validator-build.log)
