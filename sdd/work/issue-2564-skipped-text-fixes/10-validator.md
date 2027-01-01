Role: validator
Commit: 7f50206d37905304306f453d24654fc2e5e7792b
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet |
| build-free check | not build-free | src/ and tests/ paths changed (CodeFixes base, RH7303 provider, RH3201 tests, three new Shared test files); non-Markdown paths also changed |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (the default run includes them) |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 27554/27554; Formatter 15501/15501; Core 1292/1292; Cli 934 passed, 4 skipped, 0 failed (938 total); ArchitectureTests 375/375; Tooling 653/653; Playground 332/332 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16/16 passed |

## Failures
None.

## Log
Default run: /tmp/val/test.log (exit 0)
Build: /tmp/val/build.log
Line-count rows: /tmp/val/linecount.log
Timing log: /home/user/Reihitsu/sdd/work/issue-2564-skipped-text-fixes/timing.log
