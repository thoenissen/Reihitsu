Role: validator
Commit: b66f6f5de258a00af16de5c82cff7e090af047ce
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed: tests/Reihitsu.Analyzer.Test/Formatting/RH7309RegionsShouldFollowCategoryOrderRegionDirectiveTests.cs (also non-Markdown) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; covered by the default run |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 20255/0 failed (0 skipped); Formatter 13743/0; Core 1122/0; Cli 703/0 failed (1 skipped); ArchitectureTests 367/0; Tooling 629/0; Playground 179/0 |
| line-count rows | ok | 16/16 passed (RH2008/RH2111 filter, Reihitsu.SelfHosting.Test) |

Diff against origin/main (be7b598), HEAD b66f6f5: the test file above adds 186 lines; the sdd/work handover files add lines only under sdd/work/ and are not built.

## Failures
None.

## Log
Default run: /tmp/rh7309-test.log (exit 0)
Build: /tmp/rh7309-build.log (exit 0)
Line-count rows: /tmp/rh7309-linecount.log (exit 0)
Timing: sdd/work/rh7309-header-region/timing.log
