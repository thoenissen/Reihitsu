# Lead — attribute-join-list-unwrap

- Issue: thoenissen/Reihitsu#2148 (`agent-filed`; goals are proposals). FMT-BREAK-012: a parameter list whose only line break is inside a parameter's attribute list (`[A]⏎int a`), which the line-break phase joins into the line, stays wrapped today; the issue proposes that the list returns to one line (option A) or keeps today's output (option B). It is itself an open output question and names an open point: the pinned test `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALambdaParameterList` (`([A]⏎[B] int x, int y) => x` wraps both lists) — whether that case goes with this one.
- Maintainer clarification (issue comment, triage 2026-12-07, agent footer — so agent text, recorded as context only): milestone 1.8.0, own run, before #2149 and #2146, because its answer decides the one case a single judgment of "element spans lines" would change.
- Slug: `attribute-join-list-unwrap`. Branch: `claude/dreamy-knuth-bztiej` (session-designated). Draft PR: thoenissen/Reihitsu#2167.
- Lane: behavior change — requested changed formatter output. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; none skipped.

## Intake check

Ran the issue's input through `scripts/format.sh` on `main` (f487f27) in `/tmp/intake`: output equals the issue's "Today's output" (`void P([A] int a,⏎int b)`, `M(([A] int a) => a,⏎y);`). Merged-lists case `M(([A]⏎[A] int x, int z) => x, y)` gives `M(([A, A] int x,⏎int z) => x,⏎y);`. The goal does not hold yet; the run goes on.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Last step: spec author handed over `shape question` (01-spec-author.md, c49f49a); asked questions 1 and 2 as the run's first batch.
- Next: route the maintainer's answer to the spec author (continue its agent) for the full draft.
