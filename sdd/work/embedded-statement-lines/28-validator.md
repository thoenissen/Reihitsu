Role: validator
Commit: 3a1d7c14a1d7263ebe0ed356e63b7b74e238b1da
Verdict: pass

## thoenissen/Reihitsu#2250

Covered by the single run of the branch below (one pull request, one tree). No per-issue split was run.

## thoenissen/Reihitsu#2232

Covered by the single run of the branch below (one pull request, one tree). No per-issue split was run.

## Whole run

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present at /root/.dotnet (11.0.101), nothing installed |
| build-free check | not build-free | Changed paths under src/ and tests/ (for example src/Reihitsu.Formatter/ReihitsuFormatter.cs, tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineLabelTests.cs), plus non-Markdown files sdd/specs/requirement-ids.txt and .cs files. Full run required. |
| scripts/test.sh --project architecture | not run | Not a build-free diff |
| Analyzer self-hosting tests | not run | Not a build-free diff (the documentation/rules check printed nothing) |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 17124/0 failed; Formatter 11784/0; Core 1071/0; Cli 668 passed, 1 skipped, 0 failed; ArchitectureTests 331/0; Tooling 506/0; Playground 175/0. Total 0 failed. |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16/16 passed. The diff adds 1050 lines to EmbeddedStatementLineBreakTests.cs and other test files, so the rows ran. |

## Failures
None.

## Log
Default run output: /tmp/val-test.log
Build output: /tmp/val-build.log
Line-count rows output: /tmp/val-linecount.log
Timing log: /home/user/Reihitsu/sdd/work/embedded-statement-lines/timing.log

Notes on the run: no failure, no rerun, no filter or project narrowing other than the line-count rows that the role requires. The Cli skip (1) was not investigated; it is reported as the run printed it.
