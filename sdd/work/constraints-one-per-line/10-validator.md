Role: validator
Commit: 40a21b9892ca59d4d5d3bab0531fc8e75d41b3eb
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (RH5128 to RH5130 analyzers, code fixes, resources, SeparatedListLineUtilities, SyntaxNodeUtilities, src/Reihitsu.Analyzer.Package/README.MD, and test files); documentation/rules/RH5127.md to RH5130.md and sdd/specs/requirement-ids.txt also changed |
| scripts/test.sh --project architecture | not run | not build-free; the default run covers it |
| Analyzer self-hosting tests | not run | not build-free; the default run covers them |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | see counts below |
| line-count rows | ok | 16 passed, 0 failed (filter `Name~RH2008\|Name~RH2111`) |

Default run counts (passed/failed/skipped):
- Reihitsu.Analyzer.Test: 29640 / 0 / 0
- Reihitsu.Formatter.Test: 15570 / 0 / 0
- Reihitsu.Core.Test: 1292 / 0 / 0
- Reihitsu.Cli.Test: 935 / 0 / 4
- Reihitsu.ArchitectureTests: 375 / 0 / 0
- Reihitsu.Tooling.Test: 653 / 0 / 0
- Reihitsu.Playground.Test: 332 / 0 / 0

Note on the run: the first `scripts/test.sh --no-build` was started in the background with a 10-minute limit and was stopped by that limit after Analyzer.Test had passed, before the other projects ran. It was not a test failure. The full default run was then run again from the start with no build and no filter, and the counts above are from that complete run. Both runs used the same Release build of 40a21b9.

## Failures
None.

## Log
- Default run (full, complete): /tmp/validator-test2.log
- Interrupted first run, for reference only: /tmp/validator-test.log
- Build: /tmp/validator-build.log
- Line-count rows: /tmp/validator-linecount.log
- Timing log: /home/user/Reihitsu/sdd/work/constraints-one-per-line/timing.log
