Role: validator
Commit: 7452fe997b98989218888ff6a246fb2db51f7eaa
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | 927 changed paths under `src/` or `tests/` (the check printed them) |
| scripts/test.sh --project architecture | not run | not build-free; the architecture project ran in the default set below |
| Analyzer self-hosting tests | not run | not build-free and not a rule-page diff; the default set's analyzer project covers the analyzer rows |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build (default set, split per project) | ok | see the table below; no project and no test dropped |
| cost tests (`--project cost`, alone) | ok | analyzer 33 passed; formatter 35 passed; 0 failed |
| line-count rows (`--project selfhosting --filter "Name~RH2008|Name~RH2111"`) | ok | 16 passed, 0 failed |

Default set, each project run with `--no-build`, three at a time (analyzer, formatter, core in one wave; cli, architecture, tooling in the second; playground alone). Exit codes all 0:

| Project | Result |
|---|---|
| analyzer | 17341 passed, 0 failed, 0 skipped |
| formatter | 13113 passed, 0 failed, 0 skipped |
| core | 1071 passed, 0 failed, 0 skipped |
| cli | 703 passed, 0 failed, 1 skipped (`OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory`, a platform skip) |
| architecture | 367 passed, 0 failed, 0 skipped |
| tooling | 629 passed, 0 failed, 0 skipped |
| playground | 179 passed, 0 failed, 0 skipped |

`WorkingDocumentsDirectoryContainsNoFiles` is in `Reihitsu.SelfHosting.Test`, which the default run leaves out, so it did not run here. It would fail while this run's documents exist in `sdd/work/wrap-remaining-constructs/`; that is expected and not a result of this validation.

## Failures
None.

## Log
Outside the repository: `/tmp/valrun/` (`analyzer.log`, `formatter.log`, `core.log`, `cli.log`, `architecture.log`, `tooling.log`, `playground.log`, `cost.log`, `linecount.log`, each with its `.exit` file where written; `/tmp/val-build.log` for the build, `/tmp/val-prepare.log` for prepare).
