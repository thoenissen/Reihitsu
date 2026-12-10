# Lead — core-dead-code-removal

- Issues: thoenissen/Reihitsu#1475 (`agent-filed`), thoenissen/Reihitsu#1740 (`agent-filed`) — goals are proposals.
- Branch: `claude/sweet-archimedes-1c4fdk` (session-designated). Draft PR: #2212.
- Slug: `core-dead-code-removal`.
- Lane: **bug-fix**.

## Issues and intake

- #1475 — remove `DocumentationCommentUtilities.ShiftContinuationExteriorMarkers` (src/Reihitsu.Core) and its unit test `ShiftContinuationExteriorMarkersAppliesColumnOffset`. Issue proposes `Lane: tooling`.
- #1740 — remove `UsingDirectiveOrderingUtilities.OrderUsings` (src/Reihitsu.Core) and the tests that exist only for it; move any canonical-order assertion no other test covers to the members production code calls. Issue proposes `Lane: tests`.
- Intake check: the goal is a code removal, an input no repository script runs, so no intake check ran. A `rg` on `main` (29cc728) shows both methods still present, referenced only from `tests/Reihitsu.Core.Test`. The skeptic keeps the premise check (no caller, including reflection, analyzers, code fixes, formatter, CLI, tooling).

## Lane and reason

Both issues delete a public member of a production assembly (`src/Reihitsu.Core/**`) plus Core tests, with no spec touched and no intended behavior changed, so no change doc is required (`sdd/README.md`, *When a change doc is required*: a PR that touches no spec). Production without a change doc is `bug-fix` by the lane-check rules; the issues' `Lane:` lines (tooling, tests) are proposals and do not match the paths. Both issues share one mechanism (dead public members in Reihitsu.Core), so they batch.

Roles: skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. Spec author skipped: the bug-fix lane runs it only for a clarification, and no spec covers these members.

## Maintainer answers

(none)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane: issues propose tooling / tests | bug-fix | Diff deletes production code in `src/Reihitsu.Core`, no change doc | Core API is internal; no surface output changes | claim |
| 2 | Claim | Change doc required? | No | No spec covers the members; no intended behavior changes | Same | claim |

## Follow-up candidates

(none)

## Progress

- Claim pushed, draft PR #2212 open, `prepare.sh` green.
- Next: skeptic.
