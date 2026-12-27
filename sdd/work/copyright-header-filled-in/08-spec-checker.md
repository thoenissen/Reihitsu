Role: spec checker
Commit: 9f408076
Verdict: findings

No prompt text carried an intended fix, a suspected cause, or a hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2, 8 | `sdd/specs/analyzer/RH8402.md` RH8402-002, `sdd/specs/analyzer/RH0001.md` RH0001-006; test `PlaceholderInsideAPlaceholderValueIsFilledInInTheOrderOfTheSettings` | No requirement says how a placeholder inside a value is filled in. The test, tagged RH0001-006, pins that it depends on the order of the settings: `"// {a}"` with `"a": "{b}", "b": "X\nY"` is reported, with `"b"` in front of `"a"` it is valid and `{b}` stays as written. RH8402-002 ("replacing every placeholder `{name}` that has a setting") also reads as filling in `{b}` in the second case. `{fileName}` inside a value is filled in (settings first, file name last), which `FixIsWithheldForAFileNameInsideAPlaceholderValue` relies on and no requirement states. `ResolveHeader` did this before the diff for RH8402; the diff makes it decide what RH0001 reports. Whether the order dependence is written down as a clarification or is an open question is the lead's decision. | spec author |
| 2 | 2 | `sdd/specs/analyzer/RH8402.md` RH8402-005 | The requirement now holds two decisions with different reasons (where and how the header is written; when no fix is offered), one `Why:` for both, and a title that names only the first. `sdd/README.md`, *Spec format*: two decisions with different reasons are two requirements. `00-lead.md`, *Decisions taken* row 1, placed the refusal in RH8402-005; `02-spec-author.md` names a requirement of its own as the alternative (it would need a new ID and retagged tests). | spec author |

## Checked
1. ok: change doc required and present, `Accepted`, has `Visible output changes` and `Decisions`, no task list; changes 1 to 3 have the maintainer's answer or follow an answered pattern recorded there; change 4 is a withheld fix for a rare class.
2. findings 1, 2. Otherwise the diff's behavior is stated: the two forms, the parse of a `/* */` header, the white space at the ends (`Trim()` agrees with FMT-CLEAN-012's definition), `{fileName}` and unset placeholders left as written, the withheld RH8402 fix.
3. ok: no ID added, removed, or renumbered.
4. ok: `SpecConsistencyTests` and `SpecStructureTests` passed in the architecture run; `CopyrightHeaderTemplateResolver` stays owned by RH0001; `Uses` rows match; `sdd/specs/README.md` needs no change.
5. ok: `documentation/rules/RH0001.md` and `RH8402.md` are unchanged and contradict nothing in the diff; no message, title, ID, or help link changed.
6. ok: batches 1 and 2 are answered and recorded; the skeptic's follow-up candidate is under `Follow-up candidates`.
7. ok: `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368, Duration: 1 m 10 s - Reihitsu.ArchitectureTests.dll (net11.0)`. No new requirement; both changed ones have tagged tests.
8. ok apart from finding 1: the added test methods carry the tags the `Tests` table lists; each example of RH0001-006 and of the new part of RH8402-005 has a test row for its input or an equivalent one (`{company}` where the example says `{header}`).
9. ok: the only folder under `sdd/work/` in the diff is this run's.

`scripts/lane-check.sh behavior-change`: confirmed.
