Role: validator
Commit: 786f63f
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present, nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.cs, tests/Reihitsu.Analyzer.Test/Formatting/RH5104CommentsMustBeOnTheirOwnLineDirectiveTests.cs (and the non-Markdown sdd/specs/requirement-ids.txt) |
| scripts/test.sh --project architecture | not run | full default run covers it |
| Analyzer self-hosting tests | not run | full default run instead of the build-free case |
| scripts/build.sh | ok | Release, 0 warning(s), 0 error(s) |
| scripts/test.sh --no-build | ok | per project, see below |
| line-count rows | ok | 16 passed, 0 failed, 0 skipped |

Default run, one `scripts/test.sh --no-build --project <name>` per project, no filter, three at a time, analyzer started first:

| Project | Result line |
|---|---|
| Reihitsu.Analyzer.Test | Passed! - Failed: 0, Passed: 21684, Skipped: 0, Total: 21684, Duration: 10 m 28 s |
| Reihitsu.Formatter.Test | Passed! - Failed: 0, Passed: 14660, Skipped: 0, Total: 14660, Duration: 3 m 41 s |
| Reihitsu.Core.Test | Passed! - Failed: 0, Passed: 1195, Skipped: 0, Total: 1195, Duration: 19 s |
| Reihitsu.Cli.Test | Passed! - Failed: 0, Passed: 703, Skipped: 1, Total: 704, Duration: 2 m 15 s |
| Reihitsu.ArchitectureTests | Passed! - Failed: 0, Passed: 368, Skipped: 0, Total: 368, Duration: 2 m 34 s |
| Reihitsu.Tooling.Test | Passed! - Failed: 0, Passed: 636, Skipped: 0, Total: 636, Duration: 8 m 46 s |
| Reihitsu.Playground.Test | Passed! - Failed: 0, Passed: 627, Skipped: 0, Total: 627, Duration: 1 m 21 s |

Line-count rows: `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`, Passed! - Failed: 0, Passed: 16, Skipped: 0, Total: 16.

No test failed, so no project was rerun.

## Failures
None.

## Log
Per-project output: /tmp/validator-logs/<project>.log (analyzer, formatter, core, cli, architecture, tooling, playground), line-count rows: /tmp/validator-logs/linecount.log, exit codes: /tmp/validator-logs/exit-codes.txt. Build output: /tmp/validator-build.log. Timing log: sdd/work/directive-behind-moved-comment/timing.log
