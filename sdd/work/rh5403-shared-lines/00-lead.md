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

- Question 1 (batch 1; options and rows of `01-spec-author.md` with the replacements of `02-skeptic.md`): answered "as recommended", that is option A for every row, rows 3a, 3b, 4b, 5, and 6 included. The RH5403 fix waits, whether or not the other rule offers a fix there, inside a function or accessor body that RH5417 reports and inside an `if`/`else` body without braces that RH5405 reports and that starts on the last line of its header. A block inside another RH5403 block is fixed as today.
- Standing offer: not accepted ("as recommended" alone answers only the questions of its message, `squad/maintainer.md`). Later output questions are asked.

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

Batch 1 answered. Running: fresh spec author for the full draft (03; the first one is large and its cache cold). Next: skeptic on the full draft (04), then the test implementer.
