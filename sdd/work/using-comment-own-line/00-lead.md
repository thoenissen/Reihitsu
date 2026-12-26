# Run using-comment-own-line

- Issue: thoenissen/Reihitsu#2483 (`agent-filed`; its goals are proposals)
- Branch: `claude/funny-sagan-bamh4r`, pull request thoenissen/Reihitsu#2498
- Lane: behavior-change. Roles: all.
- Lane reason: FMT-USING-003 states that the output of FMT-PIPE-030 keeps the gap in front of the block as written, while FMT-USING-008 and the issue want the comment on its own line above its directive. The existing text has to change for the reported shapes, and the fixes' output with it.

## Intake check

Run on `main` at 0aabc44, with the issue's inputs for `{`, an extern alias `;`, and a file-scoped namespace `;`, each with `// v` and `/// v`: the goal does not hold.

- `scripts/apply-fix.sh RH7207`: all six put the comment on the line of the token in front (`{ // v`, `extern alias X; // v`, `namespace N; /// v`), under LF and CRLF. RH7201 reports the two `{` inputs only.
- `scripts/format.sh`: `{ // v`, `{ /// v`, `extern alias X; /// v`, and `namespace N; /// v` stay behind the token. `// v` behind either `;` ends on its own line. A second run changes none of the six, so on this head the misplacement is stable.

## Maintainer answers

The maintainer chose the recommended option of all four questions in `01-spec-author.md`:

- Question 1: A. Question 2: A. Question 3: A. Question 4: A.

The maintainer also chose the recommended option of all three questions of the second batch:

- Question 5 (columns behind a `;` in the fixes): A, the comment keeps its column and the directive that shared the line takes it.
- Question 6 (blank line above the comment, worded in `03-skeptic.md` as question 2): B, the author's blank line stays.
- Question 7 (a comment that starts the directive's own line, worded in `03-skeptic.md` as question 3): A, it starts its own line, and the code fixes are offered for input 1's class.
- Question 8 (several blank lines above the comment behind a `;`, code fixes; question 1 of `04-spec-author.md`): A, exactly one blank line stays.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | The issue proposes `bug-fix` | Claim behavior-change | FMT-USING-003's statement about the gap in front of the block contradicts the requested output | The lane decides no output; output questions are asked | dbc4226 |
| 2 | Spec | How the requirement is stated | By its cause, not as a list of the three tokens | A list misses the case of question 4 | Questions 1 and 4 decide the outputs | 15bf664 |
| 3 | Spec | Whitespace behind the token in front of the block | The line break replaces it, as an exception in FMT-PIPE-030 | `cleanup.md` makes a component without a cleanup phase behind it remove such whitespace itself | No visible text differs beyond trailing whitespace of a line the answers already change | 15bf664 |
| 4 | Spec | Change doc and rule pages | Change doc required; rule pages unchanged | FMT-USING-003 changes; what is reported does not | Follows the answers | 15bf664 |
| 5 | Spec | Where the rule is stated | A requirement of its own, FMT-USING-013, stated by its cause (the text in front does not end its line) | One statement for formatter and fixes | Wording only | 15bf664 |
| 6 | Spec | Code fixes behind `{`: a directive that shares the line of the comment's directive | It takes the comment's column too | Answered pattern of question 2 (A): the directives of the block line up as the formatter lays them out | Covered by the answer; the pull request lists it with input and output | 15bf664 |
| 7 | Spec | Several comments above the directive | Only the first gets the line break; the others stay as written | FMT-USING-008 keeps them above their directive, and they already start lines | The answers move only the comment that would join a line | 15bf664 |
| 8 | Skeptic | Change 4 of the change doc, behind a `;` | Correct the text: a blank line stands between `namespace N; /* h */` and `// v` (FMT-BLANK-011); add an example | The skeptic's run shows it | An unchanged requirement gives it | 8c0b97e |
| 9 | Skeptic | Overclaiming or contradicting `Why:` texts, ambiguous condition for a comment that ends on the directive's line, FMT-USING-011's one-token list | Reword with the answers to the second batch | Wording follows the answers | The answers decide the outputs | 8c0b97e |
| 10 | Skeptic | "Done when" of the issue | Cover all four comment kinds and a comment in front of the first directive; drop the statement about a second formatter run | Answered in 1A and 4A; the statement is stale | Covered by the answers | - |
| 11 | Spec | Blank line above the comment when the block's first directive starts its own line | Left out of the specs; register candidate | `sdd/README.md` keeps behavior that looks wrong out of specs | Output unchanged from `main`, as question 6 showed | 8c0b97e |
| 12 | Spec | Several comments above the directive in different columns | The directives that shared a line take the first comment's column | Answered pattern of questions 2 (A) and 5 (A): they take the column of the comment that gets the line break | Covered by the answers; the pull request lists it with input and output | 8c0b97e |
| 13 | Audit | Two formatter outputs behind the `;` of an extern alias directive that change 7 of the change doc denies | Correct and extend the change doc; name both in the pull request | The outputs are right | FMT-BLANK-018 (unchanged) and the answers to questions 6 and 7 give them | 8e163f3 |
| 14 | Validation | The default run is one long sequential command | Run its projects through `scripts/test.sh --project`, in two groups at the same time, covering the same set | The session's harness asks for slow test suites to run in independent parts; a failure is re-run alone before it counts | Same tests, same build | this one |

## Open output questions

None.

## Follow-up candidates

- Fixes of RH7201 to RH7207, first directive on a line of its own in column 0, comment and its directive indented: comment in column 0, directive in column 4 (02, 03). No damage, no corpus hit: `register`.
- Blank line above the comment that takes the first position is lost when the first directive starts its line (03). No damage, no corpus hit: `register`. The batch showed it as unchanged in both options of question 6.
- RH5020 on `/* v */ using System;` in formatter output (03): `register`, a sighting in `squad/deferred/glued-comment-in-front-of-statement-rh5020.md`.
- A blank line between two `///` comments below `{ /// h` goes only in the second formatter run when sorting moved them there (10). Same on `main`, no damage, no corpus hit: `register`, a sighting in `squad/deferred/doc-comments-separated-by-blank-line-at-end-of-file.md`.

## State

Last step: text cleanup (11, 12) proven text-only against audited SHA e2b27d4a424cb20b03592a9d665adf96c3a6d176. Next: validator (13), then publish (register entries, note, delete work folder, trigger commit, PR body).
