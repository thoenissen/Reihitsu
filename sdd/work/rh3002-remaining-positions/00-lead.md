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

- Batch 1 (shape questions 1-6 of 01-spec-author.md): the maintainer answered "as recommended", i.e. 1A (delimited positions incl. siblings spread operand, stackalloc size, multi-dim sizes, goto case: report around any content; `[(..a)]` and initializer elements `{ (a) }` stay unreported; list complete), 2A (`?:` condition: primary content only), 3A (prefix `&`, `*`, `^`: primary content), 4A (range operands: primary content), 5A (in front of `switch`/`with`: primary content), 6B (postfix `++`, `--`, `!` operand: primary content — departs from the issue's proposal).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author 02 | `select (from b in ys select b) into g select g`: is the pair in front of `into` kept although 1A reports query-clause pairs around any content? | Kept (RH3002-014); decided as a case covered by the answered pattern of batch 1 | The reason behind keeping `[(..a)]` under 1A — a pair whose removal makes the code mean something else is not redundant — gives exactly one output here; removing it would also change executable meaning (safety rail) | Output equals `main` (not reported there); covered by the answer's pattern; listed in PR Review notes as Before/After | a174e51 |
| 2 | Spec author 02 | Rule page unchanged, two new requirements (013, 014) rather than extending RH3002-004 | Accepted | Spec structure is internal; rule page wording already covers the positions | Spec wording only | a174e51 |

## Follow-up candidates

(none yet)

## State

- Audited SHA: —
- Repair rounds: 0
- Last step finished: spec author 02 (spec written, a174e51). Change doc `sdd/changes/2026-12/rh3002-remaining-positions.md`, accept after skeptic.
- Next step: skeptic (03).
