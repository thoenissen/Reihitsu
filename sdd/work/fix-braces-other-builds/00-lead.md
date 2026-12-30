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
| 2 | spec author | Withhold for all three conditional-directive conditions of FMT-STRUCT-003, or only for the `#if` behind the body as the issue says | All three | They break another build in the same way; refuse by the cause (`squad/findings.md`) | The recorded answer *What cannot be formatted safely is not formatted* (`sdd/changes/2026-12/brace-embedded-statements.md`) covers every owner and further shapes of this kind; withholding for a rare class is no output question. The cases are listed in the pull request | c1a1269 |
| 3 | spec author | A requirement of its own (SHARED-BRACE-004) instead of a case in SHARED-BRACE-003 | Accepted | The reason differs: another build, not a body that cannot be wrapped as written | Spec structure only | c1a1269 |
| 4 | spec author | SHARED-BRACE-004 refers to FMT-STRUCT-003; the SHARED-FIX-008 example goes without a replacement | Accepted | One statement of the rule; the example is stale | Spec text only | c1a1269 |
| 5 | spec author (architecture finding) | The formatter and the brace fixes share the decision which body next to a conditional directive stays unbraced | Change the structure in this run: one owner in `Reihitsu.Core`, inside an existing type, used by the formatter transform and the code-fix base; no second copy, no new type | The narrow fix would itself add a copy. The code is moved, far below 100 added lines, so no escalation 9 | The formatter's output does not change | 58a05a5 |
| 6 | skeptic | Amendments 1 to 3 of `02-skeptic.md` | All accepted. The SHARED-FIX-008 example is replaced by the RH7107 input, which revises the example half of decision 4; `NoFixIsOfferedForAnotherLineBreakInsideDisabledTextOfTheBody` (RH5406) is removed, because it no longer tests its own reason and RH7107 tests pin both sides | The skeptic ran the inputs | Spec text, change-doc completeness, and a test only; no output beyond row 2 | bde993b, 1208f37 |
| 7 | implementer | `FixIsOfferedInFrontOfTheElifAndTheEndIfDirectiveOfTheOwnGroup` expects a fix where a further `#if` stands directly behind the group's `#endif` | The test is wrong and is corrected so that no further group stands directly behind the first one | SHARED-BRACE-004 (*Directly behind the body*, last sentence) and FMT-STRUCT-003 count that `#if`; a second test asserts it | The requirement gives exactly one output | db85b67 |
| 8 | implementer | The shared check has no direct Core test | Add focused ones to the Core test project | The owner now exists and has two callers | Tests only | db85b67 |
| 9 | spec checker | The new SHARED-FIX-008 example has no new test | Closed without a change | Two existing RH7107 tests tagged SHARED-FIX-008 pin both variants (`squad/coverage-first.md`) | No output changes | none |

## Follow-up candidates

- Cleanup, from `09-auditor.md`: the private helper `VerifyRemainingDiagnostics` stands in the three new `RH540x…ConditionalDirectiveTests` classes — `register`.

## State

Done: 01 to 09 (full audit passed). Audited SHA: 937b5506d72014c83f7c4d8c32c30210accab46a. Next step: validator (10), then publish (section 8). No issue manager: no candidate is marked `issue`.
