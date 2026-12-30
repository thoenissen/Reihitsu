Role: validator
Commit: 3961b048222a156221da35557ea58545d5f9bb68
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (Analyzer, Analyzer.Package README, resources, config, tests, solution, .editorconfig) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; the default run covers them inside Reihitsu.Analyzer.Test |
| scripts/build.sh | ok | Release, 0 warning(s), 0 error(s) |
| scripts/test.sh --no-build | ok | Analyzer 25368 passed; Formatter 15302; Core 1236; Cli 930 passed, 4 skipped; ArchitectureTests 368; Tooling 642; Playground 332; 0 failed in all |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed |

Notes on the run: the first default-run attempt was stopped by the background time limit after the first three projects; it was not used as a result. The default run was repeated from the start with full output; that repeat is the result above. Both line-count and default runs use the Release build of this tree.

Scope of the run: `scripts/test.sh --no-build` runs the default set, which excludes `Reihitsu.SelfHosting.Test`; the RH2008/RH2111 rows are the only self-hosting rows run, as the line-count step requires. The RH2010 self-hosting rows and the other self-hosting rows (including the RH2010 exemption check) were not run by the script; the Analyzer self-hosting tests inside Reihitsu.Analyzer.Test passed as part of the default run.

## Failures
_None._

## Log
- Default run, full output: /tmp/validator-test-full.log (exit 0)
- Line-count rows: /tmp/validator-linecount.log (exit 0)
- Build: /tmp/validator-build.log (exit 0)
- Killed first default attempt, not a result: /tmp/validator-test.log
- Timing log: sdd/work/test-data-row-limit/timing.log
