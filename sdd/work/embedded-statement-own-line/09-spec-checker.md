Role: spec checker
Commit: 036bf3f5
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/shared/code-fixes.md`, SHARED-FIX-007 | It requires that formatting the result changes nothing in the changed code, and the diff names one new departure (the RH5121 `else` under a closing brace). The RH5120 fix departs too and is not named: it adds no braces (RH5120-004, FMT-PIPE-045), which formatting the result adds around the moved statement and inside it, and behind an owner that does not start its line formatting puts the statement elsewhere (RH5120-004, `Why:`). The two requirements contradict each other. | spec author |
| 2 | 1 | `sdd/changes/2026-12/embedded-statement-own-line.md`, `Affected requirements` | SHARED-FIX-007 is changed in the diff and not listed. Every other changed requirement heading is listed. | spec author |
| 3 | 5 | `documentation/rules/RH5120.md`, `Description`, second paragraph | "a body that is only `;` [is covered] by RH3102" is a page note about an exception, which the rule-page format keeps in the spec (RH5120-002 states it). | spec author |
| 4 | 6 | `00-lead.md`, *Open output questions*; change doc `Decisions` | `01-spec-author.md`, *Output questions*, proposed the two rule titles as open to change. No recorded answer names them, and the diagnostic messages (`RH5120MessageFormat`, `RH5121MessageFormat`, equal to the titles) are in no question. Only the two code-fix titles are on the open list. Titles and messages are visible output. | spec author (lead's batch) |

## Checked
1. Change doc required and present, `Accepted`, with `Visible output changes`, no task list: finding 2. Items 1 to 7, 9 have batch 1 to 3 answers in `Decisions`; item 8 (withheld fixes) is the lead's decision 3 on a rare input class, which is no output question; item 10 (rule pages) repeats the answered behavior.
2. Specs against the diff: finding 1. Read: both new specs, every changed requirement, `src/` diff; the analyzer, fix, and formatter conditions match the requirements I compared them with. `sdd/formatter-architecture.md` matches.
3. IDs: ok (RH5120-001 to -008, RH5121-001 to -007, FMT-PIPE-045, in sorted position, nothing removed).
4. Code owners and `specs/README.md`: ok (architecture run).
5. User documentation: finding 3. `RuleDocumentation*` analyzer tests, which execute the Violation/Correction pairs: 7 passed. Package README rows, `.editorconfig`, and solution entries present.
6. Output questions: finding 4. Batches 1 to 3 cover the questions of `01`, `02`, `03`, `04`; `05` raises none; decisions 6 and 7 record the answered patterns; follow-up candidates of `01` and `03` are in `00-lead.md`.
7. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`. Coverage of new requirements: ok.
8. Requirement tags: ok. A script compared the `Tests` table of `06` with the attributes of the added and newly tagged test methods in the 16 changed test files: no mismatch, no tagged or added method missing from the table.
9. Only `sdd/work/embedded-statement-own-line/` exists: ok.

`scripts/lane-check.sh behavior-change`: confirmed.

The prompt carried no intended fix, cause, or hoped-for verdict.
