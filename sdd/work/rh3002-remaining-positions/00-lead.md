# Lead — rh3002-remaining-positions

- Issue: thoenissen/Reihitsu#2076 — RH3002: decide and report redundant parentheses in the remaining delimited and operator positions. Label `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/adoring-noether-vqbvsv` (session-designated). Draft PR: #2249.
- Comments: two triage comments carry the agent footer (agent text, not maintainer clarifications); they only order this run after #2075, #2077, #2092, #2093 — all four are closed.
- Claim check: no open linked PR or branch for #2076 (PR #2069 is a closed, unrelated earlier RH3002 change).

## Intake check

Ran `scripts/apply-fix.sh --diagnostics-only RH3002` on `main` (268afcf) over one fixture holding every position the issue lists: `using ((d))`, `checked((a))`, query clauses `from x in (xs) where (c) select (x)`, `[(a), b]`, `new int[(a)]`, `new { V = (a) }`, `(c) ? a : b`, `^(a)`, `arr[(a)..(b)]`, `(a) switch {...}`, `(r!) with { }`, and in an unsafe method `&(a)`, `*(p)`. Result: 0 diagnostics. The goal does not hold yet; the run goes on.

Observation for the run (fact, not a fix): `(r) with { }` with `r` a simple identifier does not compile — the parser reads `(r)` as a cast (CS0118/CS1002), so that shape was tested as `(r!) with { }`.

## Lane

behavior-change — the issue requests new behavior of an analyzer and its code fix (new reported positions), which needs a change doc. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. No role skipped.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Audited SHA: —
- Repair rounds: 0
- Last step finished: spec author 01 (shape question, 6b8844c); six output questions asked as the first batch.
- Next step: wait for the maintainer's answers to questions 1-6 of 01-spec-author.md; then continue the spec author (agent a34fc8c8e8a252097, or fresh if cold/large) with the answers quoted for the full draft.
