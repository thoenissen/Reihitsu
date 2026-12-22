# Run: wrap-engine

- Issue: thoenissen/Reihitsu#2228, `agent-filed`. PR #2423 (draft claim). Branch `claude/amazing-goldberg-3ku34v` (designated by the session).
- Intake check: goal does not hold yet. `scripts/format.sh --max-line-length 80` on the issue's example leaves both statements on one line.
- Prerequisite thoenissen/Reihitsu#2227 is closed (merged); the limit reaches the formatter context.
- Lane: behavior-change — requested new formatter output, with a change doc.
- Roles run: all of the lane. Skipped: none.

## Maintainer clarifications

From the comment on thoenissen/Reihitsu#2176 and the "Decided output" of thoenissen/Reihitsu#2228 (question round 1.9.0, questions 2 to 4, option A each):

- The limit is `formatting.maximumLineLength`, default 150; `--max-line-length` overrides. No analyzer reports an over-long line.
- The outermost construct breaks first, fully (every element on its own line); each resulting line is checked again, working inward. A line without a break point stays long.
- An authored wrap that fits is kept; only lines over the limit are wrapped. Authored blank lines between statements, switch-expression arms, and collection elements are kept.
- No new line breaks through a code fix (as thoenissen/Reihitsu#2228 records the rule).
- Operators and patterns are thoenissen/Reihitsu#2229; collections, initializers, property patterns, tuples, and base lists are thoenissen/Reihitsu#2230. Not this run.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Where the wrap runs, given FMT-PIPE-001 and FMT-PIPE-025 | State it as behavior: the length is that of the finished line, the wrapped text is laid out by the phases again; one named exception in each requirement. The skeptic challenges it. | The alternative predicts later phases, which both requirements reject | Same output; only the requirement wording | (full draft) |
| 2 | Spec author | Code-fix entry points without a limit rule | Extend SHARED-FIX-014 to every entry point a code fix calls | The recorded rule: no new line breaks through a code fix | That rule decides it; no output changes | (full draft) |
| 3 | Spec author | Documentation of the setting for package users | Short section in the package README, no rule page | The issue asks for either place | Not one of the visible surfaces | (full draft) |
| 4 | Spec author | Root `reihitsu.json` | No `formatting` section in this run | The shipped analyzer reports the section as invalid until the binaries are rebuilt | Repository configuration only | - |

## Follow-up candidates

_None yet._

## State

- Last step finished: spec author, shape questions (01-spec-author.md). First batch of seven output questions posted to the maintainer; labels as in the handover. Next: record the answers, then the full draft.
