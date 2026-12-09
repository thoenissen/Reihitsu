Role: validator
Commit: acf763f67604ca1f3639f3af469436a5ba2975e7
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 14365/14365; Formatter 9144/9144; Core 1003/1003; Cli 482 passed, 1 skipped (483 total), 0 failed; ArchitectureTests 282/282; Tooling 309/309; Playground 175/175. 0 failed in all projects |
| line-count rows (`scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`) | ok | 18/18 passed. Run after the default run, because the diff adds 653 lines to `tests/Reihitsu.Analyzer.Test/Design/RH2004AccessModifierMustBeDeclaredAnalyzerTests.cs` |

Note on order: I first started the line-count rows while the default run was still in progress, which the role does not allow. I killed that process and discarded it. Its result is not in this handover; the rows above are from the separate run made after the default run finished.

## Failures
None.

## Log
- Default run: /tmp/rh2004-test.log
- Build: /tmp/rh2004-build.log
- Line-count rows: /tmp/rh2004-linecount.log
