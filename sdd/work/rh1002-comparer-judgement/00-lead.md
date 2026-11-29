# Lead — rh1002-comparer-judgement

Branch: `claude/admiring-sagan-cax9hi` (designated by the session). Draft PR: thoenissen/Reihitsu#2018.

## Issues

| Issue | agent-filed | Lane on its own | Reason |
|---|---|---|---|
| thoenissen/Reihitsu#1290 | yes | behavior change | New reports (P16 extension: parentheses, `!`, `throw` arms are transparent for argument/initializer values, RH1001/RH1002); the maintainer reads it as an extension; SHARED-EQUAL-002 leaves these forms unspecified, so a change doc is needed. The issue's agent comment adds a `default(T)`-of-type-parameter instance (proposal, agent text, not a maintainer clarification). |
| thoenissen/Reihitsu#1295 | yes | behavior change | New reports: look through `Nullable<S>` and tuples, recognize collection expressions (`with(comparer)` counts, `[...]` converted to `HashSet<S>` is a creation without comparer). |
| thoenissen/Reihitsu#1296 | yes | behavior change | RH1002 method list extended (CountBy, AggregateBy, LeftJoin, RightJoin, ImmutableHashSet.Create/CreateRange, ImmutableDictionary.CreateRange) and query clauses `group`/`join` reported at the clause keyword. |
| thoenissen/Reihitsu#1297 | yes | bug fix | SHARED-EQUAL-002 already covers a comparer parameter only when its `T` is the compared type; the value comparer of `ToImmutableDictionary` is taken as key comparer. |

Run lane: **behavior change** (maintainer answer 1). Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when there are follow-up candidates. No role skipped.

Blocker thoenissen/Reihitsu#1260 is closed (merged as #1359), so SHARED-DIAG-005/-007 wording is on `main`.

## Maintainer answers

1. Escalation 8 (lanes differ: #1297 bug fix, the rest behavior change) — answer **A**: one run, one PR, all four issues in the behavior-change lane.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Open worklist / next step

- Spec author (01, de01edb) handed over a shape question. Asked batch 1 (Q1–Q3 from 01 plus Q4 default(T) constraints and Q5 recursive Nullable/tuple, from its internal choices, as neighbours). Waiting for the answers; then continue the spec author for the full draft.
