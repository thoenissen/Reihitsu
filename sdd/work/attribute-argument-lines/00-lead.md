# Lead

- Issue: thoenissen/Reihitsu#1159 (`agent-filed`). No comments. PR #2587 (draft), branch `claude/issue-1159-attribute-argument-lines`, slug `attribute-argument-lines`.
- Intake check: none possible. The goal is a diagnostic of a rule that does not exist, so no script runs its input. On `main`, no rule reports the line breaks between the arguments of an attribute; RH5118 (closing parenthesis), RH5124 (opening parenthesis), and RH5125 (leading comma) cover attribute argument lists.
- Lane: `behavior-change` (new rule or rules). Roles run: all of the lane. Roles skipped: none.
- Maintainer's clarifications: the issue cites a maintainer decision of 2026-10-19 (question round 5c of #912, #1114 Q1 and #1115 Q1): RH5101 and RH5102 are not widened to attribute argument lists; those get their own rule or rules mirroring the two, with a code fix (P11). The new rule or rules are thereby asked for; whether one or two, the IDs, and the boundaries are open.

## State

- Last step finished: comment cleanup, proven text-only (`14-cleaner.md`), so no second audit. Next: the validator (`15-validator.md`); then publish (note, register entries, delete this folder). No issue manager: no candidate is marked `issue`.
- Audited SHA: ca0d52a84c65eb0a1691d4e0331925ced05ddd6a. Open worklist: none.

## Maintainer answers

The maintainer chose the recommended option for both shape questions of `01-spec-author.md`:

- 1A: two rules, as shown there: one for the first argument, reported on that argument, and one for the arguments' lines, reported on the whole list. A list that breaks both gets both diagnostics. The fix writes the same code from either.
- 2A: a multi-line list is reported whenever two neighbouring arguments share a line, also the last line of the argument in front. A list whose only flaw is a comma that starts a line stays RH5125's.

The maintainer chose option A for all five output questions of `02-spec-author.md`, as corrected by `03-skeptic.md`:

- 1A: neither rule reports anything in a file with a syntax error.
- 2A: the fix is offered when a comment or a directive stands inside an argument; it is withheld when one stands between the arguments, or when the fix would join or split the line a comment inside an argument stands on.
- 3A: RH5127 reports a list behind a comment or a directive only when its arguments themselves break the rule (`Three`), without a fix; not `[A( // c⏎1, 2)]`. RH5126 is silent behind a comment or a directive. `[A(/* c */ 1, 2)]` is not reported.
- 4A: the code of an argument stays as written, except that a line break the formatter removes is removed, and an argument that has no room when moved as one piece is formatted.
- 5A: the code-fix titles are those of RH5101 and RH5102; each message repeats its rule's title.

The maintainer asked whether an issue for a shared requirement on files with a syntax error exists: thoenissen/Reihitsu#2578 (open, vNext). No follow-up from this run.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Two new specs restate the fix's layout and guard and have drifted (architecture finding) | One of the two new specs states them, the other refers to it by ID; merging the older copies (RH5118, RH5124, RH5125) goes to the register as a cleanup | One statement cannot drift; the older specs are outside the run | Same outputs, other wording | |
| 2 | Skeptic | RH5126-004 and RH5127-004 word a `for` header and a tuple differently | RH5127-004's wording | It matches the observed output | Spec wording | |
| 3 | Skeptic | RH5127-002: the line break that ends a `///` comment | It counts as a line break, by SHARED-BLANK-008 | An unchanged requirement gives this output | An unchanged requirement decides it | |
| 4 | Skeptic | RH5127-002: interpolated strings | Named with the string literals | RH5127-001 already decides it | Clarification of wording | |
| 5 | Skeptic | `[A(1,⏎/* c⏎d */ 2)]` is not reported | Kept as drafted | The arguments share no line, as answer 2A states the rule; RH5102 is silent on the same call | Follows answer 2A | |
| 6 | Skeptic | Order of amendment and output questions | The questions are asked first, and answers and amendments are written in one pass | The amendments change no output the questions show | Process | |
| 7 | Spec checker | Does the cleaner run again in repair round 1 | No, unless the repair touches a C# or build file | A Markdown-only repair leaves it nothing to format or build | Process | |
| 8 | Spec checker | Does the audit wait for the spec check of repair round 2 | No, both run at the same time | The repair is one sentence in three places, and both roles only read; a finding of either is collected into one worklist | Process | |
| 9 | Validator | Does the default test set run in one call | No, in two lanes at the same time over one Release build, together covering every project of the default run | A session instruction asks for slow commands to be split into independent parts run at the same time; `squad/roles/validator.md` says never to split | Process | |

## Follow-up candidates

- RH5102 does not report an argument behind the last line of a multi-line argument (`01-spec-author.md`). No damage, no corpus hit: `register`, unless the maintainer asks for it.
- No rule reports the column of a wrapped attribute argument (`01-spec-author.md`). No damage, no corpus hit: `register`, unless the maintainer asks for it.
- Cleanup: the guard and the layout of the argument-list fixes are stated in RH5118, RH5124, and RH5125 (`03-skeptic.md`): `register`.
