# Lead

- Issue: thoenissen/Reihitsu#1159 (`agent-filed`). No comments. PR #2587 (draft), branch `claude/issue-1159-attribute-argument-lines`, slug `attribute-argument-lines`.
- Intake check: none possible. The goal is a diagnostic of a rule that does not exist, so no script runs its input. On `main`, no rule reports the line breaks between the arguments of an attribute; RH5118 (closing parenthesis), RH5124 (opening parenthesis), and RH5125 (leading comma) cover attribute argument lists.
- Lane: `behavior-change` (new rule or rules). Roles run: all of the lane. Roles skipped: none.
- Maintainer's clarifications: the issue cites a maintainer decision of 2026-10-19 (question round 5c of #912, #1114 Q1 and #1115 Q1): RH5101 and RH5102 are not widened to attribute argument lists; those get their own rule or rules mirroring the two, with a code fix (P11). The new rule or rules are thereby asked for; whether one or two, the IDs, and the boundaries are open.

## State

- Last step finished: spec author, shape questions (`01-spec-author.md`). Next: the maintainer answers shape questions 1 and 2 (asked in the chat); then the spec author writes the full draft, which also drafts the output questions on files with a syntax error and on a comment inside an argument.
- Audited SHA: none. Open worklist: none.

## Maintainer answers

Open: 1 (one rule or two; recommended 1A, two rules), 2 (an argument behind the last line of a multi-line argument; recommended 2A, reported).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- RH5102 does not report an argument behind the last line of a multi-line argument (`01-spec-author.md`). No damage, no corpus hit: `register`, unless the maintainer asks for it.
- No rule reports the column of a wrapped attribute argument (`01-spec-author.md`). No damage, no corpus hit: `register`, unless the maintainer asks for it.
