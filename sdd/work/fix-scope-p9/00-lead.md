# Lead — fix-scope-p9

- Issue: thoenissen/Reihitsu#1140 — "Line-break and alignment fixes change only the code their diagnostic is about (P9)". Labels: enhancement, analyzer, **agent-filed** (goals are proposals). Milestone 1.8.0.
- Branch: `claude/peaceful-ritchie-3efy9y` (session-designated). Draft PR: thoenissen/Reihitsu#2316.
- Base at claim: `035a71b` (origin/main).
- Lane: **bug-fix** — reason: the issue reports observed outputs that differ from SHARED-FIX-006 (a fix changes only the code its diagnostic is about) and the rules' own fix requirements; the triage comment on the issue also names the bug-fix lane without a change doc, with rule requirements aligned to SHARED-FIX-006 as a clarification.
- Roles: spec author (only for a clarification: rule requirements that restate a wider scope than SHARED-FIX-006), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Issue manager before publishing if candidates are marked `issue`.

## Issue summary (agent text; no maintainer clarification beyond the issue body's P9 principle)

Principle P9 (maintainer decision, recorded in the issue body): a code fix changes only the code its diagnostic is about; the layout of code around it stays. Earlier runs (#1760, #2169) fixed RH5204, RH5206, RH5303–RH5308, RH5111, RH5113, the RH5112/RH5201 chain fallback, the target's leading trivia, and the interior of reported constructs (#1774). Comments of the issue name as still open: RH5110; the headers of RH5403/RH5404 (and RH5417 signature), including a lambda/anonymous method in the header; RH5412/RH5417 region blank-line cases; unmeasured instances of RH5401, RH5408, RH5412–RH5416 "where the fix still formats a whole member". The issue's output questions 1 and 2 are overtaken by #1760.

## Intake check (main @ 035a71b, `scripts/apply-fix.sh`, fixtures in /tmp/intake)

- RH5110 `class C<T> where T : class { int  x  =  1; }` → member reformatted to `int x = 1;` — **goal does not hold**.
- RH5110 `interface I<T> where T : class` / `{` / `}` → becomes `… where T : class;` (braces removed) — **does not hold**.
- RH5110 `public  sealed  class B<T> where T : class` → modifiers respaced — **does not hold**.
- RH5110 nested `public class Inner<T> where T : class { }` → becomes `where T : class;` — **does not hold**.
- RH5403 `if (Q(() => { return  1; })) { a++; }` → lambda block spread over lines and `return 1;` respaced — **does not hold**.
- RH5101 `M(` / `1+2,` / `3)` → `M(1+2,` / `3)` — holds.
- RH5417 `#region getters` above `int P { get { return _x; } }` → no blank line inserted — holds.
- RH5412 `[Obsolete]⏎#region legacy⏎#endregion⏎class A⏎{⏎}` → no fix offered — the comment's instance no longer reproduces as stated.
- Not measured by the lead: RH5404 header, RH5417 signature with a lambda, RH5401, RH5408, RH5412–RH5416 whole-member instances — left to the skeptic's premise check.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- Next: spawn the skeptic (premise check, reachability, failure-class enumeration of the remaining instances, current spec texts vs SHARED-FIX-006).
