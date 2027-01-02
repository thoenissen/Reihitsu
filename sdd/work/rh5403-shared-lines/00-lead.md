# Run rh5403-shared-lines

- Issue: thoenissen/Reihitsu#2613 · branch `claude/issue-2613-rh5403-shared-lines` · draft PR #2633
- Lane: behavior-change. The issue names an output question (which output the RH5403 fix gives inside one-line code), and withholding a fix today's RH5403-003 offers changes a requirement.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates marked `issue`. Skipped: none.

## Intake check

`scripts/apply-fix.sh` on `main` (fdd8624), LF and CRLF, one fixture per member of the issue: the goal does not hold yet.

- RH5403 on `F`, `G`, `H`: fixed, with exactly the outputs the issue quotes.
- RH5417 on `F`, `G` and RH5405 on `H`: reported and fixed when they run first.
- RH5405, RH5406, RH5402 on the original input otherwise as the issue states; the diagnostics on the output of the RH5403 fix were not run separately.

## Maintainer clarifications

None in this session's chat. The issue's sentence about a maintainer decision is a proposal (`sdd/policy.md`, *Issue intake*).

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Let the fix lay out the surrounding code too? | No, it waits | SHARED-FIX-006 forbids formatting code around the node | resolved by SHARED-FIX-006 | - |
| 2 | spec author | Change `DocumentOrderFixAllProvider`? | No | SHARED-FIX-002 | resolved by SHARED-FIX-002; only matters under option B | - |
| 3 | spec author | Change the rule page? | No | a withheld fix does not change it (`sdd/policy.md`) | the page stays as it is | - |
| 4 | skeptic | Take its five corrections to the table | Yes, all | each backed by a run or a contradiction in the table | the corrected table is what is asked | - |

## Follow-up candidates

- RH3208 fix takes away the RH5417 report in one-line code (01-spec-author): no damage, no corpus hit -> `register`.

## State

Output batch 1 (question 1: options and rows of 01 as corrected by 02, standing offer included) is asked; the run waits for the maintainer's answer in the chat. Next: record the answer, then the spec author writes the full draft (fresh agent: the first one is large), then the skeptic.
