Role: validator
Commit: 1fe06fa7e6fa251b92f28224a4cd06d806e6e444
Verdict: pass

## Issue thoenissen/Reihitsu#2011

Role: validator
Commit: 1fe06fa7e6fa251b92f28224a4cd06d806e6e444
Verdict: pass

| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | see Whole run |
| line-count rows | ok | 18 passed, 0 failed (diff adds lines to test files) |

## Issue thoenissen/Reihitsu#2013

Role: validator
Commit: 1fe06fa7e6fa251b92f28224a4cd06d806e6e444
Verdict: pass

The same run covers #2013; its diff touches only process files (`squad/**`, `sdd/policy.md`, `sdd/asking-the-maintainer.md`, `scripts/README.md`) and no test project. Results are the Whole run results below.

| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | as above |
| scripts/build.sh | ok | as above |
| scripts/test.sh --no-build | ok | as above |
| line-count rows | not run for #2013 alone | run once for the whole diff, see Whole run |

## Whole run

Role: validator
Commit: 1fe06fa7e6fa251b92f28224a4cd06d806e6e444
Verdict: pass

| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 12569/12569; Formatter 7683/7683; Core 935/935; Cli 473 passed, 1 skipped, 474 total; ArchitectureTests 281/281; Tooling.Test 288/288; Playground 103/103. Failed: 0 in every project |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

The one skipped test is in `Reihitsu.Cli.Test` and is not in the diff's scope; the run reports it as skipped, not failed.

## Failures

None.

## Log

Full default run output: /tmp/claude-0/-home-user-Reihitsu/d64dfc10-574d-57c8-9f51-47e5372b2f62/scratchpad/test-default.log
Build output: /tmp/claude-0/-home-user-Reihitsu/d64dfc10-574d-57c8-9f51-47e5372b2f62/scratchpad/build.log
Line-count rows output: /tmp/claude-0/-home-user-Reihitsu/d64dfc10-574d-57c8-9f51-47e5372b2f62/scratchpad/line-count.log
