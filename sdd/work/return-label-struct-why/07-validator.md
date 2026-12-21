Role: validator
Commit: ceb3284 (tree validated; this handover is committed on top of it)
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present: /root/.dotnet/dotnet 11.0.101 |
| build-free check | not build-free | tests/Reihitsu.Formatter.Test/Regression/SwitchCaseBraces/SwitchCaseBraceRequirementTests.cs (plus sdd/ and spec .md files, which are not build inputs) |
| scripts/test.sh --project architecture | not run | not build-free, so the full run applies |
| Analyzer self-hosting tests | not run | covered by the default run below |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 17047/17047; Formatter 10723/10723; Core 1077/1077; Cli 639 passed, 1 skipped (640); ArchitectureTests 331/331; Tooling 485/485; Playground 175/175; 0 failed in every project |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16/16 passed |

Note: the Cli project's one skip is part of the default run's result; no failure.

## Failures
None.

## Log
/home/user/validator-out/test.log (default run), /home/user/validator-out/build.log (build), /home/user/validator-out/linecount.log (line-count rows)
