# Lead — rh5102-page-spec-wording

- Issues: thoenissen/Reihitsu#2204 (agent-filed), thoenissen/Reihitsu#2205 (agent-filed), in that order.
- Branch: `claude/nice-ride-x9lplo` (designated by the session). Draft PR: thoenissen/Reihitsu#2258.
- Slug: `rh5102-page-spec-wording`.
- Lane: **docs**. Both issues change only text: #2204 the `How to fix it` section of `documentation/rules/RH5102.md`, #2205 the wording of RH5102-003 in `sdd/specs/analyzer/RH5102.md`. No behavior change is requested; they share the rule and its spec, so one run.
- Roles: spec author (writes all text) → spec checker. Skipped: skeptic, test implementer, implementer, cleaner, auditor (docs lane). Validator only if a compiled file changes.
- Output questions: one batch after the spec author, before the spec checker — the new rule-page text is a visible surface (rule page); the RH5109 approval was in another run, so it is not an answered pattern of this run.

## Intake check (on `main` 268afcf)

- #2204: goal does not hold yet — the page still says "The code fix applies the one-argument-per-line form." The run goes on.
- #2205: goal does not hold yet — RH5102-003 still reads "once it has made the joins inside an argument that FMT-BREAK-012 names". The run goes on.

## Maintainer clarifications

- Both issues carry an agent-footered triage comment (milestone 1.8.0, one docs run for both); agent text, not a maintainer clarification.

## Maintainer answers

- Q1 (RH5102 rule page, `How to fix it`): the maintainer chose A — the new paragraph as written in 68ad3a9.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | No change doc? | None | Only wording of a page and a requirement; no behavior changes | The page text itself is asked as output question 1 | 68ad3a9 |
| 2 | Spec author | "keeps" vs "puts" the list on one line | Keep "keeps", matching the approved RH5109 page | Consistency between sibling pages | Part of the text asked in output question 1 | 68ad3a9 |
| 3 | Spec author | Add a Violation/Correction pair for the one-line result | No; prose only, as on RH5109 | Smallest change matching the sibling page | Part of output question 1 | 68ad3a9 |
| 5 | Spec checker | The page's one-line-result sentence is a corner-case note that `create-rule-doc` keeps off rule pages | Keep it | The maintainer approved this exact text (Q1 A); the RH5109 page carries the same sentence | The text is the maintainer's answer | 477aa5a |
| 4 | Spec author | #2204's example `M(x, x +⏎ 2, 3)` is wrong (fix puts one argument per line) | Drop the example; the goal (describe both results) still holds | agent-filed goal adjusted on evidence | The page text does not use that example | 68ad3a9 |

## Follow-up candidates

(none yet)

## State

- Last step: spec author done (68ad3a9, handover 01), lane check confirms docs.
- Q1 answered (A). No change doc, so no status follow-up.
- Spec checker: one finding (decision 5), no repair. Lane check confirmed docs. No follow-ups. No compiled file: no validator.
- Next: note, delete sdd/work, trigger commit, PR body, ready.
