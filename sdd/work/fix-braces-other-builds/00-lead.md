# Lead — fix-braces-other-builds

- Issue: thoenissen/Reihitsu#2553 (`agent-filed`: goals are proposals)
- Branch: `claude/jolly-pasteur-38rnwz`; pull request 2557 (draft claim)
- Lane: `behavior-change`. SHARED-BRACE-002 demands the fix wherever SHARED-BRACE-003 does not withhold it, so a further withholding case changes a requirement and needs a change doc.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager only when a candidate is marked `issue`. None skipped.

## Intake check

Run on `main` (1facd33) with `scripts/apply-fix.sh`, LF and CRLF:

- RH5406, the issue's input (`if (a)` / `if (b) { }` / `#if X else { } #endif`): the fix is offered, the closing brace stands in front of `#if X`. The goal does not hold yet.
- RH5406, the same with `try { } catch { }` and `#if X finally { } #endif`: the fix is offered, the closing brace stands in front of `#if X`. The goal does not hold yet.
- RH5405, `if (a)` / `if (b) M(a, b);` / `#if X else M(b, a); #endif`: the fix is offered and both bodies are wrapped. The goal does not hold yet.
- RH5407: one input tried (`else` / `if (a) { }` on the next line / `#if X else`) is not reported, because it is an `else if` (SHARED-BRACE-001). No reported RH5407 input was run yet.

## Maintainer answers

- Standing principle for braces (given for the formatter in the run of #2412, repeated in the issue): what cannot be formatted safely is not formatted; adding braces is a service, not a duty.
- Issue comment of 2026-12-30 (agent text): #2412 has merged; #2233 runs after this run and is not part of it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | claim | Bug fix or behavior change | Behavior change, with a change doc | SHARED-BRACE-002 with SHARED-BRACE-003 demands the fix for these bodies today | The withheld class is rare and unsafe (SHARED-FIX-003; `sdd/policy.md`, *Code-fix coverage*), so withholding is not an output question | claim |

## Follow-up candidates

None yet.

## State

Next step: spec author.
