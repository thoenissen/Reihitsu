# Run 2290-comments-withhold-fixes

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2290 (`agent-filed`: its goals are proposals; the general rule it reports is described there as the maintainer's decision, its scope as not decided) |
| Branch | `claude/charming-thompson-teot3b` |
| Pull request | #2487 (draft) |
| Lane | behavior-change — a new general condition for offering code fixes, with a change doc |
| Roles | all of the lane, none skipped |

## Intake check

Run on `main` at c0c1e29 with `scripts/apply-fix.sh`, LF and CRLF alike. The goal does not hold yet.

| Input | Rule | Result on `main` |
|---|---|---|
| `a++; /* note */ if (a > 0) { }` | RH5002 | fix offered: `a++; /* note */`, blank line, `if (a > 0) { }` |
| `a++; a += 2; // sum` | RH5103 | fix offered: `a++;` / `a += 2; // sum` |
| both lines, and `int _count; // number of items` | RH5104 | fix offered for each; every comment moves above its line |

RH5103 also leaves `a++; /* note */ if (a > 0) { }` reported without a fix today.

## Context

- The sibling rule for tabs (thoenissen/Reihitsu#2291) is on `main`: `sdd/changes/2026-12/tabs-withhold-fixes.md`, SHARED-FIX-015 and SHARED-FIX-016.
- The triage comment on the issue is agent text. It says the run asks the scope question (A: only the lines the fix changes; B: the whole document).

## Maintainer answers

Batch 1 (shape questions 1 to 7 of `01-spec-author.md`, same numbers and labels): the maintainer took every recommendation, so 1A, 2A, 3A, 4A, 5A, 6A, 7A. This also confirms the general rule the issue reports.

| # | Answer |
|---|---|
| 1A | A comment withholds only the fixes that change its line |
| 2A | Every kind of fix is withheld, renames and fixes within a line included |
| 3A | A line that is only moved or re-indented does not count as changed |
| 4A | Every comment RH5104 reports counts, also one RH5104 has no fix for; no other comment counts |
| 5A | The same holds where RH5104 is turned off |
| 6A | Complete list of fixes that stay offered: RH5104, RH5601, RH6025, RH8401, RH3201 |
| 7A | Only comments in the file of the diagnostic count, on every line the fix changes there |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## Next step

Fresh spec author: full draft from the answers and `01-spec-author.md`, handover `02-spec-author.md`. Then the skeptic (`03-skeptic.md`).
