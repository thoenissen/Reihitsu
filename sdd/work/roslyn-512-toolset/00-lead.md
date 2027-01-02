# Run roslyn-512-toolset

- Issue: thoenissen/Reihitsu#2340 (`agent-filed`). Its comment of 2027-01-02 carries the agent footer, so it counts as agent text; it replaces the issue's approach and is adopted as the run's goal (decision 1).
- Branch: `claude/issue-2340-roslyn-512-toolset`. Pull request: #2591 (draft claim).
- Intake check (text goal, read on `main` at b919c8af): does not hold yet. `Directory.Build.props` references `Microsoft.Net.Compilers.Toolset` and sets `RoslynVersion` 5.13.0. `scripts/prepare.sh` installed SDK 11.0.101.
- Lane: **tooling**. The paths the goal names (`Directory.Build.props`, `binaries/**`, `scripts/**`, `.github/**`) are all tooling in the lane-check table.
- Roles: implementer, cleaner (a build file changes), spec checker, auditor, validator. Skipped: spec author and skeptic (not in the lane); test implementer (decision 2).

## Goal of the run

1. The repository builds on Roslyn 5.12.0, the version SDK 11.0.101 ships, in every place that names a Roslyn version.
2. The `Microsoft.Net.Compilers.Toolset` reference and its comment are gone, and so is the `DOTNET_ROLL_FORWARD` setting that goes with it, with its comments, in `scripts/lib/dotnet-env.sh`, `SonarCloud.yml`, `deploy-pages.yml`, and `release.yml`.
3. The four assemblies under `binaries/` reference Roslyn 5.12 and load in the SDK's compiler without `CS9057`; they otherwise stay the 1.11.0 analyzer (decision 3).
4. `scripts/build.sh --no-incremental` passes on SDK 11.0.101, with the analyzers loaded.
5. No documentation names a leftover toolset requirement. Existing notes and change docs are records and stay.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Wait for an SDK with Roslyn 5.13 (issue text) or go back to 5.12 (comment)? | Go back to 5.12 | The later comment replaces the issue's approach, and the run was started on it | Build configuration; no requirement names 5.13, and output changes would show in the unchanged tests | |
| 2 | Lane | Is a test implementer needed? | No | `RoslynPackageVersionTests` pins that every Roslyn package item uses the one version; the build pins the rest (`squad/coverage-first.md`) | No output changes | |
| 3 | Scope | Which source are the binaries built from? | The source of 1.11.0 (tag `v1.11.0`, whose current binaries carry `1.11.0+f6e47bf3`), with only the Roslyn version changed | A rebuild from `main` would also bring every rule merged since 1.11.0 into the self-hosting build, which belongs to the version bump | Binaries are internal to the build | |
| 4 | Lane | Is a change doc needed? | No | No intended behavior changes; the upgrade to 5.13 had none either | No requirement changes | |
| 5 | Validator | Nine Analyzer tests fail because the compiler adds CS9378 and CS9314 for each `#!` line; who repairs them? | Repair round 1, routed to the test implementer: the fixtures' compiler diagnostics only, no expected RH diagnostic or fixed source | The mismatch is in the compiler's own diagnostics under Roslyn 5.12 | Overruled by evidence (06-test-implementer.md): holds for seven tests (57399deb), not for the two RH5404 cases; see the open output question | 57399deb |

## Follow-up candidates

None.

## State

Waiting for the maintainer (escalation 1), asked in the chat. Question: a file with a `#!` line in a branch the build does not compile holds CS9378 and CS9314 as syntax errors under Roslyn 5.12, none under 5.13. Run by the lead: the CLI on this branch skips the file (`Skipped 1 file(s) with syntax errors.`, exit 0), on `main` it formats it; a plain `dotnet build` with SDK 11.0.101 fails on the file with both errors. RH5404 still reports, its fix is not offered. Options: A accept (recommended), B let formatter and fixes ignore the two errors, C keep Roslyn 5.13 and the toolset for 1.12.0.
After the answer, under A: fix the RH5404 test, decide the spec examples with an inactive `#!` (FMT-CLEAN-011, FMT-TAB-002) and the two DirectiveLineEndWhitespaceTests, then cleaner -> spec checker -> auditor (repair only) -> validator -> publish (section 8).
Audited SHA 5fd79bbd (pass); repair round 1 open. PR body: shipped packages load again on SDK 11.0.101; release and pages workflows are not covered by PR CI; the repaired tests depend on the Roslyn version.
