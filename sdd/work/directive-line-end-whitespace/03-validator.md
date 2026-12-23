Role: validator
Commit: 19543689ef36d2829eb7f06ae84b63715d74e679
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present at /root/.dotnet (11.0.101); nothing installed |
| build-free check | not build-free | src/ and tests/ paths and sdd/specs/requirement-ids.txt, plus .cs/.txt files, changed |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 Warning(s), 0 Error(s), exit 0 |
| scripts/test.sh --no-build | ok | one run of the default set, exit 0 (see per-project counts below) |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed, exit 0 |

Default run, per project (passed / failed / skipped):
- Reihitsu.Analyzer.Test: 17355 / 0 / 0
- Reihitsu.Formatter.Test: 13207 / 0 / 0
- Reihitsu.Core.Test: 1071 / 0 / 0
- Reihitsu.Cli.Test: 703 / 0 / 1
- Reihitsu.ArchitectureTests: 367 / 0 / 0
- Reihitsu.Tooling.Test: 629 / 0 / 0
- Reihitsu.Playground.Test: 179 / 0 / 0

Deviations from the prompt: the prompt asked to split the default set into projects and run two at a time. The role file says the default run is never split and forbids narrowing with --project, so the default set ran as one `scripts/test.sh --no-build` call, in the background, with no timing rerun needed (no failures). Timing tests did not fail, so no alone-rerun was performed.

Timing: the timing log is at sdd/work/directive-line-end-whitespace/timing.log.

## Failures
None.

## Log
/tmp/validator-build.log (build), /tmp/validator-test.log (default run), /tmp/validator-linecount.log (line-count rows)
