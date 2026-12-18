# Run test-unused-usings-everywhere

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2327 (`agent-filed`, labels `maintenance`) |
| Branch | `claude/relaxed-einstein-jsghoc` (session-designated) |
| Draft PR | thoenissen/Reihitsu#2328 |
| Lane | behavior-change (widened from the issue's proposed `tooling`, see Decisions taken #1) |
| Audited SHA | 0baac96 (repair audit 15, 223ff16: findings #3 architecture, #4, #5); earlier 3b9c5a8 (10) |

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

| 11 | Auditor | Repair round 2, finding #1 (tests miss other ways of switching IDE0005 off) | Widen the checks (the auditor's first option), routed to a fresh test implementer; not narrowing the summaries | Decision #6 asks the tests to show the rule cannot be switched off silently; the checks are cheap file reads | Tests are internal | — |
| 12 | Auditor | Repair round 2, finding #2 (`scripts/README.md` says the scripts build in Debug) | Route to a fresh spec author (documentation); the cleaner is skipped for that file, Markdown only | Text fix | Developer documentation | — |

| 13 | Auditor 15 | Finding #3 repeats #1 (the tests enumerate ways to switch IDE0005 off; more exist: an unimported nested `Directory.Build.props`, `DiscoverEditorConfigFiles=false`, `generated_code`, response-file switches, included rulesets) — architecture finding | Refuse the class by its cause: no file-reading test can prove that the build reports IDE0005, which MSBuild and Roslyn compute (FC-044). Narrows #6 and #11: the tests pin the owners of the setting and the listed common channels and claim nothing more; the proof that the build reports IDE0005 is the one-time planted-directive check recorded in 05. No further channel tests are added; the existing ones stay as cheap guards, and every summary is narrowed to what it checks | Enumerating channels only finds the next one; reading the computed result needs a build per project | Tests are internal | — |
| 14 | Auditor 15 | Findings #4 (stale `ResolveBuildFilePath` summary) and #5 (two readers each for `#:property` lines and for the list of MSBuild files) | Repair both in the same pass as #13, to the test implementer: one reader per input | #5 is a drift risk inside the run's own new code | Tests are internal | — |

## Follow-up candidates

None yet.

## Worklist / next step

Repair round 3: test implementer 16 (5e12029), cleaner 17 clean (25b5c88, no change besides its handover), spec checker 18 consistent (5170334; it ran in parallel with the cleaner and did not see 17, which changed no file it checks). Next: auditor 19 (repair 0baac96..head), validator 20.
