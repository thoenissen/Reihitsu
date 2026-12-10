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
| 3 | Skeptic | #1740: delete or retarget `UsingHelpersReorderCompilationUnitAndNamespaceUsings` | Retarget to `ComputeCanonicalOrder` (skeptic's recommendation); delete the other two `OrderUsings` tests, whose assertions are pinned elsewhere (01-skeptic) | Only Core-level test of `GetUsings` on a namespace and `WithUsings` | Test-only, internal | test implementer |
| 4 | Skeptic | Take in the six further uncalled Core public statics as adjacent fixes? | No — one follow-up candidate | Spans four more files, not a few lines, and the name-only scan may be incomplete; a class-level cleanup (possibly with an architecture test) is a run of its own | Internal API | — |
| 5 | Skeptic | Bug-fix lane has no bug to reproduce | Test implementer runs for the test deletions/retarget only, before the implementer, so each commit builds | Keeps the lane's order | Internal | test implementer |
| 6 | Skeptic | Issues name `src/Reihitsu.Core.Test/...` | Real path is `tests/Reihitsu.Core.Test/...`; no goal changes | Typo in agent-filed issue | Internal | — |

## Follow-up candidates

- Six further `Reihitsu.Core` public static methods without a production caller (01-skeptic): no references — `LineEndingUtilities.CountLineTerminators`, `SyntaxTriviaUtilities.GetLineIndentationTrivia`, `RegionDirectiveBlankLineUtilities.IsAdjacentToNonFormattableLine`, `SyntaxNodeUtilities.SpanContainsComment`; test-only — `SyntaxTriviaUtilities.HasCommentDirectlyAbove`, `TokenGapAnalysis.OfLeadingTrivia`. Name-only scan, may be incomplete; an architecture test guarding the class is an option.

## Progress

- Claim pushed, draft PR #2212 open, `prepare.sh` green.
- Skeptic done (01-skeptic, proceed, no output questions).
- Test implementer done (02-test-implementer, bd65974): test deletions and retarget; Core tests green.
- Implementer done (03-implementer, 43c6dd2): both members and private `OrderSubset` removed; Debug build clean, Core tests green.
- Cleaner done (04-cleaner, d6c397b): no format changes, Release build 0 warnings.
- Spec checker done (05-spec-checker, da5db2e): consistent, no findings.
- Pre-audit: main 29cc728 merged (up to date), Release build green on da5db2e. No open output questions.
- Auditor done (06-auditor, c3e5440): pass, no findings. Audited SHA 5c84b83617a5bb02b7bb54fe76bd2e93f6fed372.
- Validator done (07-validator, fcc6f6d): pass, full default set green.
- LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix.
- Issue manager done (08-issue-manager): created #2220.
- Next: note + publish.
