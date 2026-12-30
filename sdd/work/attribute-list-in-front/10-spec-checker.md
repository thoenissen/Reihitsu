Role: spec checker
Commit: 977cf14
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | `sdd/changes/2026-12/attribute-list-in-front.md`, *Visible output changes* 6 | The diff changes the fix output of lists that are reported already, for more shapes than the doc shows. A list with code in front of it and its declaration behind it now gets the front line break also behind a using or extern alias directive or a file-scoped namespace head, in front of an accessor (`get => 1; [A] set;`), and in front of a local function behind a statement or a `case` label (`i++; [A] void K()`). There the old fix broke only behind the list (the directive break was for lists of the file only, the member separation for member siblings only). Change 6 gives before and after for an enum member, a brace, a namespace brace, and an empty statement; changes 1 and 3 use inputs with the declaration on the next line. Nothing is undecided: the first batch's answers cover these outputs, and SHARED-ATTR-032 states them. | spec author |

## Checked
1. Change doc: required, present, `Accepted`, has `Visible output changes` and `Decisions`, no task list; the listed changes have a recorded answer, or are withheld fixes for rare classes, or follow from an answer. `Affected requirements` equals the set of requirement sections the diff changes. Finding 1.
2. Specs match the diff: ok. SHARED-ATTR-026, 031, 032, and 033 against the two analyzer and fix base classes and `BlankLineCodeFixUtilities`; FMT-BREAK-006, 007, and 035 against the two line-break rewriters. Spec examples were not run again here.
3. IDs: ok. SHARED-ATTR-033 is the next free number, at its sorted position; nothing removed or renumbered.
4. Code owners: ok. No owner added, renamed, or removed; `SpecConsistencyTests` is part of the architecture run below.
5. User documentation: ok. The twelve pages change only *How to fix it*, consistent with the specs, with no formatter mention and no corner-case note; examples unchanged.
6. Open questions: ok. The questions of 01, 02, 03, and 04 are answered in `00-lead.md` and the change doc's `Decisions`; 05 and 06 raise none; follow-ups are listed in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Tags: ok. The tags of the 133 rows of the `Tests` table equal the `[Requirement]` attributes in source, and every requirement named under `Examples for the tests` is tagged. RH5527-004, which now also names SHARED-ATTR-033, is tagged by no test of this run; it is not one of the named "fix requirements" (what the fix writes), so not counted.
9. Nothing left behind: ok. `sdd/work/` holds only this run.
