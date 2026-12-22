# Run: script-build-sharing

- Issues: thoenissen/Reihitsu#2421 (`agent-filed`), thoenissen/Reihitsu#2164 (`agent-filed`)
- Branch: `claude/cool-feynman-y49frg`; pull request thoenissen/Reihitsu#2433
- Lane: tooling. Both issues change only paths the lane-check table classifies as tooling (`scripts/**`, `src/Reihitsu.Tooling/**`, a `*.csproj`), with tests in `tests/Reihitsu.Tooling.Test`.
- Batch: both change the scripts that build a repository app before they run it; `scripts/apply-fix.sh` and `scripts/README.md` belong to both.
- Roles run: test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: spec author and skeptic (the lane has none).
- Next step: test implementer.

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

## Follow-up candidates

None.
