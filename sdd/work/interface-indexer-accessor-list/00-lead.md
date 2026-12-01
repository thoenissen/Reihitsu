# Lead — interface-indexer-accessor-list

- Issue: thoenissen/Reihitsu#1653 — `agent-filed` (goals are proposals). Milestone 1.7.0.
- Slug: `interface-indexer-accessor-list`
- Branch: `claude/epic-ramanujan-wbsfto` (session-designated). Draft PR: thoenissen/Reihitsu#2054.
- Lane: **tests**.
  - Reason: the issue asks, as an output question, whether an interface indexer wrapped before `[` (`int this⏎[int a] { get; }`) keeps its accessor list on the declaration's line once joined, and recommends option A (it stays). The lead ran `scripts/format.sh` on `main` (e6602900): the input already becomes `int this[int a] { get; }`, identical to the unwrapped baseline. Nothing visible changes; the run pins existing behavior with a spec statement (where none decides it yet) and tests. The issue's "a change doc is needed" is a proposal that does not hold, as no behavior changes.
- Roles run: spec author (writes the spec text when the run adds one), skeptic (spec against the code), test implementer, cleaner, spec checker, validator. Skipped: implementer and auditor (not in the tests lane).
- Maintainer clarifications: none. The one issue comment is an agent-written coordinator note (agent footer) and is a proposal, not a clarification: it observed option A already on `main` and proposed pinning it with a test and closing the issue.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Behavior change (issue's proposal) or tests | Tests | `main` already gives option A | Output unchanged; pinned as it is | claim |
| 2 | Lane | Change doc required? | No | No behavior changes | Same | — |
| 3 | Spec author | New requirement or clarify FMT-BREAK-024 | Clarify FMT-BREAK-024 (no new ID), as the spec author proposed | The accessor-list layout already belongs to FMT-BREAK-024; one owner | States today's output | 1570f16 |

## Follow-up candidates

- An auto accessor list behind a declaration that stays over several lines (`int this[int a,⏎int b] { get; }`, `int⏎P { get; }`): no requirement decides whether the list stays on the last line; today it is expanded. Carries an open output question with readings A/B — `01-spec-author.md`.

## Worklist / next step

- Spec author done (1570f16, spec written). Next: skeptic.
