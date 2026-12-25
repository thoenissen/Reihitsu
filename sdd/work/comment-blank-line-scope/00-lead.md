# 00 — Lead

| | |
|---|---|
| Slug | comment-blank-line-scope |
| Issue | thoenissen/Reihitsu#1148 (`agent-filed`; all five comments carry the agent footer, so they are proposals too) |
| Branch / PR | `claude/charming-mccarthy-oa9qd5` / #2485 (draft) |
| Lane | behavior-change |
| Reason | The issue changes FMT-BLANK-011 and, with it, RH5020 and RH8303; a change doc is needed and output questions are named |
| Roles | all of the lane; none skipped so far |

## Intake check

Run on `origin/main` c0c1e29 with `scripts/format.sh` and `scripts/apply-fix.sh --diagnostics-only`. The goal does not hold yet.

- The formatter still writes a blank line above an own-line comment: behind the comma of an argument list; between `}` and `else`; in front of a wrapped `?`; in front of a wrapped `.Length`; between `[Obsolete]` and the method; above `/** c */` behind the comma of an indexer's parameter list.
- RH5020 reports each of the ordinary comments without the blank line, RH8303 the `/** c */`.
- Refused by the formatter as unsupported today, so its output there is not in question, while RH5020 still reports them: a comment behind `=` of an assignment or a declaration (FMT-UNSUP-020, FMT-UNSUP-004).

## Maintainer's earlier decisions

- 2026-10-19 (thoenissen/Reihitsu#1119 Q2, #1123 Q1 shape 2, recorded by an agent): the blank line only between statements and members, not inside a declaration header or an argument list.
- 2026-11-16 (`sdd/changes/2026-11/first-comment-behind-opening-token.md`, *Decisions*; later than the one above): no blank line behind an opening `(`, `[`, or generic `<`; a comment behind a comma keeps its blank line. For the comma, this contradicts the issue. Which one holds is open.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

Last: spec author handed over `shape question` (01-spec-author.md). Batch 1 is asked in the chat, with the handover's option labels: questions 1 to 5 of the handover, and 6 (6A: RH5020 stops for a glued comment inside a construct, recommended; 6B: it keeps reporting), which the handover lists as an internal choice but which changes a diagnostic.
Next: record the answers above, then continue the spec author with them for the full draft.
