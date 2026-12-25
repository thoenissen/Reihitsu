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

Waiting: the four output questions of `01-spec-author.md`, asked as the first batch with the handover's option labels.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | The issue proposes `bug-fix` | Claim behavior-change | FMT-USING-003's statement about the gap in front of the block contradicts the requested output | The lane decides no output; output questions are asked | dbc4226 |

## Follow-up candidates

None.

## State

Last step: spec author handed over a shape question (01). Next: record the maintainer's answers, then continue the spec author for the full draft and the change doc, then the skeptic.
