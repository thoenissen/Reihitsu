# Lead — rh5107-fix-title

- Issues: thoenissen/Reihitsu#2268 (`agent-filed`; labels enhancement, analyzer; milestone 1.8.0)
- Slug: rh5107-fix-title
- Branch: claude/relaxed-ritchie-7y7upg (session-designated)
- Draft PR: #2297
- Lane: wording — the issue asks only whether the RH5107 code-fix title (`RH5107Title` in `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx`) changes; no other path is named.
- Roles: spec author, spec checker, validator (wording lane); skeptic, test implementer, implementer, cleaner, auditor skipped by the lane table.

## Intake check

- Text goal read on `main` (851157a): `RH5107Title` is still "Move comma"; `RH5109Title` is "Normalize parameter layout". The goal (a title that names the whole-list layout) does not hold yet.
- The issue's premise that the fix lays out the whole list was run through `scripts/apply-fix.sh RH5107`: `void M(int a, int b\n , int c)` becomes three parameters on their own lines, so the fix does more than move the comma.
- No localized variant of `CodeFixResources.resx` exists; no test, rule page, or spec quotes the code-fix title (rg over the tree, notes excluded).
- Maintainer clarifications: none; the only comment is the triage agent's milestone note (agent text).

## Maintainer answers

(open) Output question 1 — RH5107 code-fix title: A keep "Move comma" / B "Normalize parameter layout".

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | When to ask the issue's output question | Ask it at once, before the spec author | The whole issue is the output question; option A leaves nothing to write, so drafting B first would be wasted work | The question itself goes to the maintainer | — |

## Follow-up candidates

None.

## Next step

Wait for the maintainer's answer to output question 1. A: escalation 4-style close question is moot — the maintainer closes the issue; drop it from the run and close draft PR #2297. B: spawn the spec author for the wording change.
