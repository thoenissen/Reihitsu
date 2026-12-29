Role: validator
Commit: f72de02e469e1796605490fa7a367d17ab230852
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (Reihitsu.Analyzer, CodeFixes, Core, Formatter, Analyzer.Test); full run applies |
| scripts/test.sh --project architecture | not run | not build-free |
| Analyzer self-hosting tests | not run | not build-free (the rule pages are also in the diff, covered by the full run) |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer.Test 24345/0 failed/0 skipped; Formatter.Test 15169/0/0; Core.Test 1236/0/0; Cli.Test 930/0/4; Tooling.Test 637/0/0; ArchitectureTests 368/0/0; SelfHosting.Test 16/0/0; Playground.Test 633/0/0 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

## Failures
None.

## Log
/tmp/validator-out/build.txt, /tmp/validator-out/test.txt, /tmp/validator-out/linecount.txt
