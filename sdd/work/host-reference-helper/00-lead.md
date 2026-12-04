# Lead — host-reference-helper

- Issue: thoenissen/Reihitsu#2038 — `agent-filed` (goals are proposals). Labels: analyzer, maintenance, agent-filed. No comments.
- Slug: `host-reference-helper`
- Branch: `claude/peaceful-clarke-24gryk` (session-designated)
- PR: thoenissen/Reihitsu#2078 (draft, claim)
- Lane: **tests** — the issue changes only test code under `tests/Reihitsu.Analyzer.Test/` (seven private copies of the host-reference-set helper consolidated into one shared helper in `Base/`); no production, spec, or change-doc path. The issue's own `Lane:` line also proposes tests.
- Roles run: skeptic (premise check: are the seven copies identical or different on purpose, does any reach a visible surface), test implementer (performs the test-code consolidation), cleaner, spec checker, validator.
- Roles skipped: spec author (the run adds no spec), implementer (no production code in the tests lane), auditor (not part of the tests lane).
- Maintainer clarifications: none.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Behavior when `TRUSTED_PLATFORM_ASSEMBLIES` is missing | Majority behavior: empty set (`?? []`) | Keeps the change a pure consolidation; the variable is always set under `dotnet test` | Test code only | — |
| 2 | Skeptic | Shape the helper returns | A materialized collection (array or `ImmutableArray`), not a lazy sequence | Keeps RH4109's one shared reference set per multi-project solution; every call site still compiles | Test code only | — |
| 3 | Skeptic | Cache the set in a static field | No | No site caches today; beyond the issue | Test code only | — |
| 4 | Skeptic | Issue goal "a site that must differ says why" | Kept; no site must differ, so no site states an exception | Skeptic found only drift, no intended difference | Test code only | — |

## Follow-up candidates

- Five further private copies of the host-reference-set helper outside `Reihitsu.Analyzer.Test` (`tests/Reihitsu.Formatter.Test/Unit/Pipeline/PipelineInvariantTests.cs:277`, `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs:773`, `tests/Reihitsu.SelfHosting.Test/Analyzers/AnalyzerViolationReportTests.cs:234`, `tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingSolution.cs:534`, `src/Reihitsu.Tooling/FixtureRunner.cs:521`) — cross-project consolidation; named by `01-skeptic.md`.

## State

- Audited SHA: n/a (no auditor in this lane)
- Last step finished: skeptic (proceed, 01-skeptic.md)
- Next step: test implementer
