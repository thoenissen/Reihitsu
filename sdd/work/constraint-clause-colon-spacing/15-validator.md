Role: validator
Commit: 21274b5c80dcad03fac8f4056fa23d9f3b43187e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present in /root/.dotnet |
| build-free check | not build-free | src/ and tests/ paths and C# files changed; the check printed the list, no error |
| scripts/test.sh --project architecture | not run | not build-free |
| Analyzer self-hosting tests | not run | not build-free (the architecture-tests path does not apply) |
| scripts/build.sh | ok | Release; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Reihitsu.Analyzer.Test 29094/29094 passed; Reihitsu.Formatter.Test 15568/15568; Reihitsu.Core.Test 1292/1292; Reihitsu.Cli.Test 935 passed, 4 skipped (939 total); Reihitsu.ArchitectureTests 375/375; Reihitsu.Tooling.Test 653/653; Reihitsu.Playground.Test 332/332. Failed: 0 in every project |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16/16 passed (the diff adds lines to test C# files) |

Tree note: HEAD 21274b5 differs from the audited SHA f77fe5a only by the auditor's handover file 14-auditor.md (docs under sdd/work/). No code changed between them, so the run covers the audited code.

Scope note: the run used the default set as it is. scripts/README.md offers no split of the default run, so it was not split.

## Failures
None.

## Log
Default run: /tmp/validator-test.log
Build: /tmp/validator-build.log
Line-count rows: /tmp/validator-linecount.log
