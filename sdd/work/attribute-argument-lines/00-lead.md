# Lead

- Issue: thoenissen/Reihitsu#1159 (`agent-filed`). No comments. PR #2587 (draft), branch `claude/issue-1159-attribute-argument-lines`, slug `attribute-argument-lines`.
- Intake check: none possible. The goal is a diagnostic of a rule that does not exist, so no script runs its input. On `main`, no rule reports the line breaks between the arguments of an attribute; RH5118 (closing parenthesis), RH5124 (opening parenthesis), and RH5125 (leading comma) cover attribute argument lists.
- Lane: `behavior-change` (new rule or rules). Roles run: all of the lane. Roles skipped: none.
- Maintainer's clarifications: the issue cites a maintainer decision of 2026-10-19 (question round 5c of #912, #1114 Q1 and #1115 Q1): RH5101 and RH5102 are not widened to attribute argument lists; those get their own rule or rules mirroring the two, with a code fix (P11). The new rule or rules are thereby asked for; whether one or two, the IDs, and the boundaries are open.

## State

- Last step finished: spec author, full draft (`02-spec-author.md`). Next: the skeptic (`03-skeptic.md`), then amendments, then the output questions of `02-spec-author.md` in one batch, then the numbers from the coordinator.
- Audited SHA: none. Open worklist: none.

## Maintainer answers

The maintainer chose the recommended option for both shape questions of `01-spec-author.md`:

- 1A: two rules, as shown there: one for the first argument, reported on that argument, and one for the arguments' lines, reported on the whole list. A list that breaks both gets both diagnostics. The fix writes the same code from either.
- 2A: a multi-line list is reported whenever two neighbouring arguments share a line, also the last line of the argument in front. A list whose only flaw is a comma that starts a line stays RH5125's.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- RH5102 does not report an argument behind the last line of a multi-line argument (`01-spec-author.md`). No damage, no corpus hit: `register`, unless the maintainer asks for it.
- No rule reports the column of a wrapped attribute argument (`01-spec-author.md`). No damage, no corpus hit: `register`, unless the maintainer asks for it.
