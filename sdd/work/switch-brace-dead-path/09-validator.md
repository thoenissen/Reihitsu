Role: validator
Commit: 27d562e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (SwitchExpressionContributor.cs, SwitchCaseBraceRewriter.cs, SwitchCaseBracePhase.cs, IndentationTests.cs, SwitchCaseBraceRewriterTests.cs); non-Markdown paths also changed |
| scripts/test.sh --project architecture | not run | not build-free, so the full run applies |
| Analyzer self-hosting tests | not run | covered by the default run below |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16944/0 failed; Formatter 10636/0; Core 1007/0; Cli 639 passed, 1 skipped, 0 failed; ArchitectureTests 331/0; Tooling 485/0; Playground 175/0 |
| line-count rows | ok | selfhosting filter Name~RH2008|Name~RH2111: 16 passed, 0 failed (the diff adds lines to test files) |

## Failures
None.

## Log
- Default run output: /tmp/val-test.log
- Build output: /tmp/val-build.log
- Line-count rows output: /tmp/val-linecount.log
- Timing log: /home/user/Reihitsu/sdd/work/switch-brace-dead-path/timing.log
