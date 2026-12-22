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

## Follow-up candidates

_None yet._

## State

- Last step finished: claim, intake check. Next: spec author.
