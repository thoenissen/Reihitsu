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

1. Output question: a file with a `#!` line in a branch the build does not compile, which Roslyn 5.12 reports as a syntax error (CS9378, CS9314) and 5.13 does not. Answer: **A** — the file is skipped like any other file with a syntax error (CLI skips it, fixes that format through the formatter are not offered, rules that stay silent in such files report nothing). The maintainer expects it to be formatted again with the next Roslyn update, so no special case is built.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Wait for an SDK with Roslyn 5.13 (issue text) or go back to 5.12 (comment)? | Go back to 5.12 | The later comment replaces the issue's approach, and the run was started on it | Build configuration; no requirement names 5.13, and output changes would show in the unchanged tests | |
| 2 | Lane | Is a test implementer needed? | No | `RoslynPackageVersionTests` pins that every Roslyn package item uses the one version; the build pins the rest (`squad/coverage-first.md`) | No output changes | |
| 3 | Scope | Which source are the binaries built from? | The source of 1.11.0 (tag `v1.11.0`, whose current binaries carry `1.11.0+f6e47bf3`), with only the Roslyn version changed | A rebuild from `main` would also bring every rule merged since 1.11.0 into the self-hosting build, which belongs to the version bump | Binaries are internal to the build | |
| 4 | Lane | Is a change doc needed? | No | No intended behavior changes; the upgrade to 5.13 had none either | No requirement changes | |
| 5 | Validator | Nine Analyzer tests fail because the compiler adds CS9378 and CS9314 for each `#!` line; who repairs them? | Repair round 1, routed to the test implementer: the fixtures' compiler diagnostics only, no expected RH diagnostic or fixed source | The mismatch is in the compiler's own diagnostics under Roslyn 5.12 | Overruled by evidence (06-test-implementer.md): holds for seven tests (57399deb), not for the two RH5404 cases; see the open output question | 57399deb |
| 6 | Repair 1 | How do the specs carry answer 1? | A clarification without a change doc: the specs state that such a line is a syntax error under the Roslyn version in use and what follows; the examples of FMT-CLEAN-011 and FMT-TAB-002 stay and name the condition they hold under | The rule for files with a syntax error is unchanged, and the examples hold again with the next update | Answer 1 decides the output | |
| 7 | Repair 1 | What becomes of the RH5404 test and of the two `DirectiveLineEndWhitespaceTests` that call the phase directly? | RH5404: the `#!` line moves into a test that asserts the reported diagnostic without a fix; the rest of the test keeps its asserted output. The two phase tests stay | The withheld fix is pinned, so the next update shows itself as a failing test; the phase tests pin the phase, whose output is unchanged | Answer 1 decides the output | |

## Follow-up candidates

- `register` (cleanup): `StripMarkup` and `RemoveMarkup` in `tests/Reihitsu.Analyzer.Test/Base/` do the same job (11-auditor.md).

## State

Repair round 1 audited and passed: audited SHA 40940a49 on main bbc7731b. Next: validator (12-validator.md), then publish (section 8).
PR body: answer 1 with its before/after; the next Roslyn update has to revise the version clauses of FMT-PIPE-005, FMT-CLEAN-011, FMT-TAB-002, which no test flags; shipped packages load again on SDK 11.0.101; release and pages workflows are not covered by PR CI.
