Role: spec checker
Commit: 07d8636
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2120

### Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 6 | `sdd/changes/2026-12/tuple-types-and-wrapped-heads.md`, *Visible output changes* 7 and `Decisions` | Section 7 lists new texts on the pages of RH5401, RH5408, and RH5419. No entry of `Decisions` records a maintainer answer for them or names the answer they follow; `00-lead.md`, *Maintainer answers*, names none either. Concerns both issues (RH5408's page). | spec author (the lead decides whether an answered pattern covers it) |
| 2 | 1, 2 | same file, header `Affected requirements` | FMT-BREAK-059 is changed by the diff (`formatter/line-breaks-joins.md`, "of a tuple expression or a tuple type") and is not listed. | spec author |
| 3 | 8 | `05-test-implementer.md`, `Tests` table | Added tests carry `FMT-BREAK-001`, `FMT-BREAK-014`, `FMT-BREAK-099`, `FMT-INDENT-012`, and `FMT-INDENT-034` (in `FunctionPointerAndArrayBracketJoinTests` and `TupleTypeLayoutTests`); the table names none of them. Handover only, no test is missing a tag. | test implementer |

## thoenissen/Reihitsu#2124

### Findings

_None of its own._ Finding 1 covers the RH5408 page.

## Whole run

### Checked

1. Change doc required and present, `Accepted`, has `Visible output changes`, no task list: findings 1 and 2.
2. Specs against the diff: ok apart from finding 2. The `before`/`after` blocks of the change doc, sections 1 to 6, were run on this commit with `scripts/format.sh` (sections 1, 2, 6) and `scripts/apply-fix.sh` (sections 3 to 5): every *after* matches (apart from the final newline), and the reported members and withheld fixes match. All `csharp` blocks of `sdd/specs/` were formatted with this commit and with `origin/main`; the 16 blocks that differ are inputs of requirements this diff changes. RH5408-003's comment cases were spot-checked with `scripts/apply-fix.sh`.
3. IDs: ok (FMT-BREAK-102 and SHARED-JOIN-003 are next free and sorted).
4. Code owners: ok (`SpecConsistencyTests` in the run below; no owner added, renamed, or removed).
5. Rule pages RH5401, RH5408, RH5419: ok; no formatter mention, footer present, examples and `Correction` blocks unchanged.
6. Open questions: ok apart from finding 1. The questions of 01 to 03 are answered, 04's is decision 13, the other cases are decisions 3 to 6 and 14 to 17; the `new[]` / `stackalloc[]` candidate stands under *Follow-up candidates*.
7. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367`.
8. Requirement tags: finding 3. Every requirement under `Examples for the tests` has a test the diff adds or changes; for FMT-BREAK-058, FMT-BREAK-076, and FMT-BREAK-097 these are existing tagged tests with a new expected value or name, not new tags.
9. `sdd/work/`: only this run's folder.
