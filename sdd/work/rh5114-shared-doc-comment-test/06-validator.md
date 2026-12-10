Role: validator
Commit: 73cd9f9f8c1224a27ec3f5ae87f08dd3e4a0b8bf
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.101 at /root/.dotnet); nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 14577 passed; Formatter 9150 passed; Core 1009 passed; Cli 482 passed, 1 skipped; ArchitectureTests 282 passed; Tooling 336 passed; Playground 175 passed. 0 failed in all projects |
| line-count rows | not run | `git diff --numstat origin/main...HEAD` adds 0 lines to any test file (only the production provider at +1/-2 and `sdd/work/` handovers) |

The code under test is the audited change (production file `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.cs`); the commits after b1b5275 only add `sdd/work/` handovers, so the tree that was built and tested is the audited tree.

## Failures
_None._

## Log
/tmp/validator-rh5114/test.log (build: /tmp/validator-rh5114/build.log; prepare: /tmp/validator-rh5114/prepare.log)
