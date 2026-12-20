# 00-lead — test-duration

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2342 — analyze the Analyzer and Formatter test duration and move slow suites out of the default run where they fit |
| `agent-filed` | yes — goals, "Done when" items, and the proposed steps are proposals |
| Labels | maintenance, tests, agent-filed |
| Slug | `test-duration` |
| Branch | `claude/charming-turing-bkue2p` (designated by the session) |
| Draft PR | thoenissen/Reihitsu#2351 |
| Lane | tooling |

## Intake check

No script runs this issue's input: its goal is a test-run duration and the composition of the default test run, not a formatter output, a diagnostic, or a text. No intake check; recorded here as `sdd/lead.md` section 3 requires.

## Lane and reason

Tooling. The issue changes how the test suites run: the default test run's composition (`scripts/test.sh`, `scripts/README.md` *The default test run*, `Reihitsu.ArchitectureTests`), CI workflows under `.github/workflows/`, test project files, and shared test infrastructure under `tests/`. None of these is production code; the lane check classifies `.github/**`, `scripts/**`, and `*.csproj` as tooling and `tests/**` as test, which the tooling lane admits. No visible surface (`squad/maintainer.md`) is touched.

Roles: test implementer (the default-run selection has tests: `TestScriptProjectSelectionTests`), implementer, cleaner (C# and build files change), spec checker, auditor, validator. Skipped: spec author and skeptic (the tooling lane runs neither).

## Maintainer's clarifications

None in the issue's comments. The issue body states that the maintainer named moving tests out of the default run into their own CI workflow (as `Reihitsu.SelfHosting.Test` was moved) explicitly as an option.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Order of the tooling lane: the issue's first step is a profile whose result decides what the run changes, and the test implementer cannot derive tests before that is known | The implementer runs first for a measurement pass only (profile, figures, and a recommendation; no change committed besides its handover); the lead then decides the run's goals, and the lane continues in its order from the test implementer | The tests depend on which suites move and what is shared; a measurement is not a test or a fix | Only test infrastructure and CI are concerned | — |
| 2 | After profile | Which of the issue's proposed steps the run takes | (a) Share the host metadata references of the test helpers (`HostMetadataReferences`) across tests, without shared mutable state; (b) take the 11 serial cost-test classes (10 in `Reihitsu.Analyzer.Test`, `LongExpressionCostTests` in `Reihitsu.Formatter.Test`) out of the default run and out of the SonarCloud test step, and run them in CI on every pull request in a workflow of their own, as `Reihitsu.SelfHosting.Test` is; the two parallel precheck cost classes stay; (c) the PR records the figures before and after | Profile (01-implementer-profile.md): (a) −27 % of the analyzer parallel phase, kernel CPU 6 m 23 s → 20 s; (b) 194 s of serial analyzer time and 52 s of serial formatter time; together 739 s → 414 s for the analyzer run, under the issue's 8-minute target. The issue's three named classes are widened to all 11 serial cost classes, same mechanism; the sharing is the issue's step 2 | Test infrastructure, scripts, and CI only | — |
| 3 | After profile | Mechanism for leaving the cost tests out: a new test project or a test category filtered out of the default run | A test category in the existing projects, filtered out of the default run and the SonarCloud step and selected by a separate `scripts/test.sh` selection and the new workflow | The cost tests use formatter internals visible only to the existing test assemblies; a new project needs an `InternalsVisibleTo` in `src/*/Properties/AssemblyInfo.cs`, a production path, which next to tooling paths without a change doc fits no lane | Test infrastructure, scripts, and CI only | — |
| 5 | After tests | Details the test implementer chose where decisions 2–3 left them open (see Log) | Accepted as chosen | They follow decisions 2–3 and keep focused runs unchanged apart from the exclusion | Test infrastructure, scripts, and CI only | 0b269c1 |
| 4 | After profile | Profile candidate "`Reihitsu.Cli.Test` not profiled" | Dropped: it reports no find, only an unmeasured area | Not a follow-up candidate | — | — |
| 6 | After implementer | A focused `--project analyzer`/`formatter` run no longer reaches a cost test; should the role files (`squad/roles/implementer.md` step 7, `validator.md`) say so | No change: `scripts/README.md` states it, and the cost tests run in CI on every pull request like the self-hosting scans, which the role files already treat as outside a local run | One statement of the default run stays in `scripts/README.md` | Process text only | — |
| 7 | Audit 1 | Classification of audit finding #1 (cost category guarded only in Analyzer and Formatter test assemblies, excluded from all projects) — the auditor marked it a new mechanism | PR-introduced: the run introduced the category and its guard, so the guard's reach is the run's; repaired in the run (round 1) together with #2 | A follow-up for a gap the run creates would ship the gap | Test infrastructure only | — |
| 8 | Audit 2 | Auditor hints after a passing repair audit | The over-broad XML summary of `CostAssembliesAreTheProjectsOfTheCostSelection` goes to the cleaner as a comment fix, proven text-only; the `scripts/README.md` hint (guard described as two-project only) is not taken — the text is incomplete, not false, and the README states which projects the category is run in; the Playground build added to an unbuilt `--project architecture` run is accepted | A comment that claims more than the code does misleads (FC-031); the README carries no false statement | Comment and test infrastructure only | — |

## Follow-up candidates

| Candidate | Handover | Decision |
|---|---|---|
| The warning-wave check of the code-fix verifier rebuilds source and fixed compilations per verification (+27 ms of 61 ms per trivial verification) | 01-implementer-profile.md | issue — tooling, not filtered → #2355 |
| Every `dotnet test` run prints the `VSTEST_ARTIFACTS_DIRECTORY … outdated Microsoft.NET.Test.Sdk` warning | 01-implementer-profile.md | issue — tooling, not filtered → #2356 |
| `Reihitsu.Cli.Test` not profiled | 01-implementer-profile.md | dropped (decision 4) |
| `RewriteBindingUtilitiesTests` (Core.Test) and `FixtureRunner` build their own reference set from `TRUSTED_PLATFORM_ASSEMBLIES`, a copy of `HostMetadataReferences` | 03-implementer.md | register — cleanup (a private copy of a shared helper) |
| The `test.sh` project-selection branches are parsed by the same regex in three architecture-test places, and project paths extracted in two | 13-auditor.md | register — cleanup (duplicate) |

## Worklist

- [x] Claim, draft PR, `scripts/prepare.sh`
- [x] Implementer: measurement pass → `01-implementer-profile.md` (baseline at 94789eb: analyzer 739 s, formatter 118–129 s, build 122 s)
- [x] Lead: decide the run's goals from the profile
- [x] Test implementer (02)
- [x] Implementer (03, 1233a9d): analyzer 739→370 s (16,887 tests), formatter ~121→51 s (10,411), `--project cost` 204 s (33+26); CI not measured
- [x] Cleaner (04, ac4b0b0): clean, no changes
- [x] Spec checker (05, 0ffde7f): consistent
- [x] Merge origin/main (6ad0a9e) at c52ba2a: conflicts in `TimingLogFixture.cs` (test implementer, 06) and `scripts/test.sh` (implementer, 07), both sides kept; tooling 443 passed
- [x] Cleaner after merge (08): clean; Release build green
- [x] Auditor (full, 09, audited 0018863 against main 6ad0a9e): findings #1 medium, #2 low
- [x] Repair round 1: test implementer (10, 93ed8c5): guard covers every default-run project, trigger check rewritten; ArchitectureTests now references Playground.Test. Then cleaner, spec checker, auditor on the repair
- [x] Cleaner (11): clean; spec checker (12): consistent
- [x] Auditor on the repair (13): pass; audited SHA 2ef1305892034ae8f48b19018dd01921b9642f93 (main 6ad0a9e)
- [x] Cleaner comment fix (14, e72ad80): TEXT-ONLY PROOF: PASS against 2ef1305
- [x] Issue manager (16): #2355, #2356
- [x] Validator (15, at 207c2e2): default run green (analyzer 16,887 in 6 m 11 s, formatter 10,411 in 1 m 07 s), cost 59 passed; FAIL in the line-count rows: `AnalyzerReportsNoViolationsOnOwnSourceCode` RH2008/RH2111 — "Project 'Reihitsu.ArchitectureTests' references undiscovered project '.../Reihitsu.Playground.Test.csproj'" — PR-introduced by repair round 1's project reference
- [x] Repair round 2: test implementer (17, c4e6410): reference made build-order only, guard loads assemblies by path, self-hosting loader skips `ReferenceOutputAssembly=false`; line-count rows 16 passed, architecture 311 passed
- [x] Round 2: cleaner (18, 60c4a68): clean, no change; spec checker (19, acc8aaa): consistent — it ran concurrently with the cleaner and saw no 18, which is harmless because the cleaner changed nothing
- [x] Auditor on repair 2 (20, 77a2a38): pass; audited SHA e4555d307f0f9e8b8ef447731752a995940f32ed (main 6ad0a9e)
- [ ] Validator (21)
- Deferred entries written, uncommitted: `trusted-platform-reference-set-copies.md`, `test-script-selection-parsed-in-several-architecture-tests.md`
- PR review notes to carry: the cost tests no longer run under SonarCloud's coverage instrumentation (auditor hint)
- [ ] Validator
- [ ] Publish

## Next step

Repair round 2 — test implementer (17) for the validator's line-count failure, then cleaner, spec checker, auditor on the repair, validator.

## Log

- 02-test-implementer (0b269c1): tests written. Details the tests choose, accepted by the lead (decision 5): category `Cost`; the default run and `--project analyzer`/`formatter` exclude it; `--project cost` selects it; a caller filter combines as `(X)&TestCategory!=Cost`; SonarCloud loop carries `--filter TestCategory!=Cost`; one new workflow runs `--project cost` on pull requests; `HostMetadataReferences.Create()` returns shared instances in a set the caller cannot change for the next caller. Open for the validator: `--project cost` must run 33 analyzer + 26 formatter tests, `--project analyzer` 16,887.
