# Run: one-owner-refactors

- Slug: `one-owner-refactors`
- Branch: `claude/zealous-tesla-x5fwap` (designated by the session)
- PR: thoenissen/Reihitsu#2017 (draft claim)
- Base at claim: `origin/main` af11578c40985d76222a1bfc99dedb4eb8c5c6b7
- Lane: **bug-fix**

## Issues (prompt order)

| Issue | agent-filed | Lane | Reason |
|---|---|---|---|
| thoenissen/Reihitsu#1517 | yes | bug-fix | Whitespace before a line break is removed by both the line-break phase and cleanup (FMT-CLEAN-001); move it to one owner, state FMT-BREAK-029's reach. Production paths, final output unchanged, no change doc. |
| thoenissen/Reihitsu#1519 | yes | bug-fix | Property/indexer accessor-list braces placed by two line-break rewriters; one owner, node-level formatting must place them as for a whole document. Production paths, no change doc. |
| thoenissen/Reihitsu#1654 | yes | bug-fix | Gap behind a parameter default's `=` decided by two rewriters; they differ at FMT-BREAK-015's exclusions (multi-line literal default). One owner plus a test. Production paths, no change doc. |
| thoenissen/Reihitsu#862 | yes | bug-fix | Auto-property accessor-list predicate copied in four places (two analyzers, formatter, Core); one owner in Core, outputs byte-identical. Production paths, no change doc. |
| thoenissen/Reihitsu#1937 | yes | bug-fix | One-element-per-line layout of delimited lists/patterns copied three times in indentation and in line breaks; closing-delimiter list stated twice. One implementation each, output unchanged. Production paths, no change doc. |
| thoenissen/Reihitsu#1989 | yes | bug-fix | FMT-BREAK-041 gaps inside a list element have two joiners (ContinuationJoinRewriter and ListElementInteriorJoinRewriter.IsOwnedGap). One owner, output byte-identical. Production paths, no change doc. |

All six are `agent-filed`: goals are proposals. All are ownership refactors that keep visible output; any output difference a role finds is an output question.

Roles: spec author (clarification only: the issues ask the specs to state the single owner / reach), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Maintainer clarifications (issue comments)

- The issue comments on #1937 and #1989 carry the agent footer, so they are agent text, not maintainer clarifications. Content: #1937 runs after #1935, so the unified closing-delimiter list already holds the positional pattern's `)`; the paths in the issue predate the move of the formatter sources, use the paths on `main`. #1989: the overlap is wider than the modifier gap — `ListElementInteriorJoinRewriter.IsOwnedGap` does not consult `JoinedGapUtilities`, so every FMT-BREAK-041 gap inside a list element has two joiners (e.g. the arrow in `Bar(x =>⏎x + 1)`).
- The maintainer placed all six in one 1.7.0 run (milestone triage); the batch was not proposed for a split.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Split the batch (different components)? | No split | The maintainer's triage already named these six as one "one-owner refactors" run; all share the mechanism "one owner per formatter decision" | Process only | – |

## Follow-up candidates

(none yet)

## Worklist / next step

- Done: claim, draft PR, prepare.sh.
- Next: spec author (clarification), then skeptic.
