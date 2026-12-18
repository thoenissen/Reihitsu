# Run test-unused-usings-everywhere

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2327 (`agent-filed`, labels `maintenance`) |
| Branch | `claude/relaxed-einstein-jsghoc` (session-designated) |
| Draft PR | thoenissen/Reihitsu#2328 |
| Lane | behavior-change (widened from the issue's proposed `tooling`, see Decisions taken #1) |
| Audited SHA | — |

## Issue and intake

- #2327 asks that an unused `using` directive (IDE0005) fail the build of every test project, as it already does for `Reihitsu.Analyzer.Test`. Its goals are proposals (`agent-filed`).
- Intake check (lead, scratch worktree off `origin/main` d6bc83d, Debug build with IDE0005 raised to warning in every `.cs` file and `EnforceCodeStyleInBuild` in every project): the goal does not hold yet. IDE0005 sites reported per project: `src/Reihitsu.Analyzer.CodeFixes` 36, `src/Reihitsu.Analyzer` 27, `src/Reihitsu.Formatter` 36, `src/Reihitsu.Core` 3, `src/Reihitsu.Tooling` 1, `tests/Reihitsu.Formatter.Test` 84, `tests/Reihitsu.Cli.Test` 11, `tests/Reihitsu.Tooling.Test` 2, `tests/Reihitsu.ArchitectureTests` 1, `tests/Reihitsu.SelfHosting.Test` 1 (counts are files, from one build; a build that fails earlier may hide further sites). `Reihitsu.Cli`, `Reihitsu.Playground`, `Reihitsu.Core.Test`, `Reihitsu.Playground.Test` reported none in that build.

## Maintainer clarification (prompt of the run)

The maintainer wants the rule active everywhere: an unused `using` directive is to fail the build in every project of the repository, the `src/` projects included, not only the test projects the issue lists.

## Roles

| Role | Runs | Why |
|---|---|---|
| Spec author | yes | The lane needs a change doc; process change doc, no spec diff expected |
| Skeptic | yes | Premise check |
| Test implementer | yes | Decision #6: a green build cannot show the rule is on (skeptic, FC-017); `BuildConfigurationTests` in `Reihitsu.SelfHosting.Test` already checks root build files |
| Implementer | yes | |
| Cleaner | yes | |
| Spec checker | yes | |
| Auditor | yes | |
| Validator | yes | |

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane | behavior-change instead of the issue's `tooling` | The maintainer's clarification puts the `src/` projects in scope; removing their unused directives changes production paths next to tooling paths, which the lane check admits only with a change doc | Build configuration and removed `using` directives are internal; no shipped behavior changes | — |
| 2 | Claim | Test implementer | skipped | See Roles | Internal | — |
| 3 | Spec author | Owner of the setting | Accept the change doc's choice: one owner in the root `Directory.Build.props` and one root `.editorconfig` section for all C# files, per-project copies removed | One statement of the rule instead of sixteen copies; new projects are covered without a further edit | Build configuration only | 7f66b31 |
| 4 | Spec author | Other `:error` code-style options become enforced by the build in every project | Accept | The spec author's build found no site of any of them today | Build configuration only | 7f66b31 |
| 5 | Spec author (superseded by #8) | Script apps under `scripts/` | Out of scope: "everywhere" read as every project of `Reihitsu.sln` | They are not in the solution and are cut off from the root props on purpose | Internal tooling | 7f66b31 |

| 6 | Skeptic | Test implementer (revokes #2) | Runs: a test pins the central setting, and a one-time recorded check shows a planted unused directive fails a `src/` and a `tests/` build in Debug and Release | A green build looks the same with the rule off (FC-017) | Tests and build configuration are internal | — |
| 7 | Skeptic | Severity `error` also in Debug, which stops `scripts/format.sh` and the script apps on a leftover directive | Keep `error`; the change doc states the effect on the scripts | The maintainer wants the rule active everywhere; Debug already fails on other `:error` style options | Developer tooling only | — |
| 8 | Skeptic | Script apps under `scripts/` (revokes #5) | Included, through one shared owner rather than one copy per app | The maintainer said everywhere; zero sites today, so it is cheap | Internal tooling | — |
| 9 | Skeptic | Change-doc corrections (dependency on `DocumentationFile` per configuration, `.razor` `@using` not checked by IDE0005, script-app coverage) | Route to the spec author; accept the doc after the amendment | Record facts the skeptic established | Change-doc text is internal | — |

| 10 | Spec checker | Repair round 1 for the count finding (07) | Route to a fresh spec author; skip the cleaner for this round | The repair touches only the change doc, a Markdown file: nothing to format or build | Change-doc text is internal | — |

## Follow-up candidates

None yet.

## Worklist / next step

Cleaner 06: clean. Spec checker 07 (cdd6672): one text finding (change doc counts diagnostics, not directive lines). Repair round 1: spec author 08, then spec checker 09, then auditor.
