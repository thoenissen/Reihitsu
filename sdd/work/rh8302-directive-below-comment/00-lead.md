# 00 — Lead

- **Run:** `rh8302-directive-below-comment`, branch `claude/cool-wozniak-5zxmvc`, PR thoenissen/Reihitsu#2489
- **Issue:** thoenissen/Reihitsu#2447, `agent-filed` (its goals are proposals). Its named predecessor, thoenissen/Reihitsu#2452, is merged and is in the base.
- **Lane:** `bug-fix` — a code fix produces code that does not compile, against the unchanged SHARED-FIX-003.
- **Roles run:** spec author (clarification: `sdd/policy.md` asks that a deliberate gap of a fix is recorded in the rule's spec), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none; the issue manager runs only if a candidate is marked `issue`.
- **Base:** `c0c1e29`

## Intake check

`scripts/apply-fix.sh RH8302` on the issue's input, on `main` at `c0c1e29`: `invalid-result` under LF and CRLF. The same input without the `#pragma` line: `fixed` under both. The goal does not hold yet; the run goes on.

## Maintainer clarifications

None. Both comments on the issue carry the agent footer and concern the order of runs only.

## Maintainer answers

1. Escalation 10, declaring unsupported a `///` comment that documents nothing behind a `/* */` on its line, with a blank line and a directive or comment below it: **A**, not declared; the formatter's output stays as it is. Nothing to carry out.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Is a change doc required? | No | SHARED-FIX-003 already forbids the result; the spec change is a clarification | An unchanged requirement demands the withheld fix | the spec commit after `11e48e1` |
| 2 | Spec author | Withhold only in front of a directive, or for the whole class of SHARED-BLANK-011 (any comment, directive, or disabled text below the run)? | The whole class | One existing cheap check serves every reader; a finer one would be a second statement for a rare shape | Withholding a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*); named under the PR's `Review notes` | same |
| 3 | Skeptic | RH8302-004 says the fix is offered for every other reported run, which is false (a tab on the blank line withholds it too) | State only the refusal; correct the same sentence in RH5022-004 in the same edit | The sentence contradicts SHARED-FIX-015 and SHARED-FIX-012 | Spec wording only | `0578fea` |
| 4 | Skeptic | Correction to a fresh spec author instead of continuing the first | Fresh | Its context grew by about 114 thousand tokens and its cache is cold | Internal | — |
| 5 | Implementer | RH8302's fix now runs on the owner of SHARED-WS, whose spec asks each such rule to name the requirements its fix follows; RH8302-004 names none | Add the reference, next to the cleaner | The spec asks for it | Reference only, same output | `06c6ac4` |
| 6 | Spec checker | RH5023 to RH5028, RH6004, and `shared/region-directive-blank-lines.md` also say "offered for every reported ..." (`03-spec-author.md`) | No change and no follow-up | The shared requirements that withhold a fix apply to every rule; the author recommended no change | Spec wording only | — |

## Follow-up candidates

1. RH8302 reports nothing below a one-line `/* b */ /// c` (`01-spec-author.md`, *Follow-up candidates* 1) — `register`: damages no user code, no corpus hit. The skeptic agrees.
2. The RH3201 fix gives code that does not compile by the same mechanism (`02-skeptic.md`, *Follow-up candidates* 1) — `issue`: it damages user code. Another rule's component, so no adjacent fix.
3. `scripts/apply-fix.sh` peaked at 5.3 GB of memory for 100 fixtures and 6.2 GB for 199, and the kernel killed one sweep that ran next to other scripts, leaving output without its summary line (`09-auditor.md`, *Follow-up candidates* 1) — `issue`: tooling, not filtered.

## State

Full audit passed on `23fe80c`; base `c0c1e29`. Running: validator, and issue manager for candidates 2 and 3. Then publish (`squad/lead.md`, section 8): note, register entry for candidate 1, delete this folder, trigger commit, PR text, ready, watch CI.
