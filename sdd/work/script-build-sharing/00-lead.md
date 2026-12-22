# Run: script-build-sharing

- Issues: thoenissen/Reihitsu#2421 (`agent-filed`), thoenissen/Reihitsu#2164 (`agent-filed`)
- Branch: `claude/cool-feynman-y49frg`; pull request thoenissen/Reihitsu#2433
- Lane: tooling. Both issues change only paths the lane-check table classifies as tooling (`scripts/**`, `src/Reihitsu.Tooling/**`, a `*.csproj`), with tests in `tests/Reihitsu.Tooling.Test`.
- Batch: both change the scripts that build a repository app before they run it; `scripts/apply-fix.sh` and `scripts/README.md` belong to both.
- Roles run: test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: spec author and skeptic (the lane has none).
- Next step: repair round 1 (audited a3b7807: findings, 05-auditor.md), then cleaner, spec checker, auditor on the repair, validator.

## Intake check (commit 3073d74)

### thoenissen/Reihitsu#2421

Holds on `main`: no.

- Shared compiled files: `src/Reihitsu.Cli/Program.cs` touched before each round, three `scripts/trace.sh src/Reihitsu.Cli/Program.cs --no-install` at once, 4 rounds: 1 of 12 runs failed, exit code 2, `error MSB4018: The "CreateAppHost" task failed unexpectedly.` (`Microsoft.NET.Sdk.targets(860,5)`). The issue reports `MSB3030` for the same input, so the failing step varies.
- Analyzer package: `flock <package> scripts/build.sh --no-install` with the package dated 2020-01-01: exit code 1, `NuGet.Build.Tasks.Pack.targets(232,5): error : The process cannot access the file ... Reihitsu.Analyzer.1.8.0.nupkg`.

### thoenissen/Reihitsu#2164

Holds on `main`: no. `scripts/apply-fix.sh RH8402 <dir>` on a file without a header ends as `no-diagnostic` in both arms with exit code 0; `--config <file>` is refused as `unknown argument '--config'`.

## Clarifications

None from the maintainer. The triage comment on #2421 is agent text; #2417 and #2418, which it names as predecessors, are merged.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | #2164 leaves open: a `--config <file>` option or a README sentence that states the limit | The option, in both modes of `apply-fix.sh`: the named file reaches the analyzers as an additional file named as the configuration file is recognized; the README states the option and the limits that remain (RH2109, RH0002) | It removes the limit for RH8402, RH0001, and RH4009 instead of describing it | Repository tooling, no shipped surface | |
| 2 | Test implementer | Protection where `flock` is missing (macOS) | None required: the scripts keep working there as today, and the README says that builds take turns only where `flock` exists | A lock built from other means leaves stale locks behind killed builds; the scripts' cloud and CI use is Linux | Repository tooling | |
| 3 | Test implementer | Builds of the scripts take turns, instead of separate output directories per run | Taking turns, limited to the build: no script waits for another script's running app or test run | Keeps one incremental output tree; separate directories would build everything per run | Repository tooling | |
| 4 | Test implementer | Texts of the `--config` errors, and RH0001 listed at its position in the configuration file | As the tests state them | Modelled on the existing options; the position is the one the analyzer reports | Repository tooling | |
| 5 | Implementer | `squad/lead.md` still asks for separate worktrees for parallel roles | Left unchanged | A build still replaces outputs another role's running tests load, so separate worktrees stay right | Agent process | |
| 6 | Implementer | `FixtureRunner` holds a copy of the configuration file name | Kept | The original is internal to `Reihitsu.Analyzer`; the `--config` tests fail when the two differ | Repository tooling | b5c5a2b |

## Open worklist, repair round 1

- 05-auditor.md finding 1 (README limit without `flock`): implementer.
- Finding 4 (two methods per entry point in `FixtureRunner`): implementer, with the call sites in the tests, no assertion changed.
- Finding 2 (tests wait for the checkout's real build lock): test implementer.
- Finding 3 (argument split of `test.sh` untested): test implementer.
- The two owners touch separate files; the test implementer works in its own worktree, merged by the lead.

## Follow-up candidates

- `test.sh` logs wrong test counts in the timing log when the caller adds `--logger "console;verbosity=normal"` (01-test-implementer.md) — `issue` (script follow-up, not filtered).
