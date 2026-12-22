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

First batch (questions as numbered in 01-spec-author.md):

- 1A, 3A, 4A, 5A, 7A as recommended.
- 6B: attributes are never wrapped because of their length.
- 2: the parameter list breaks first (A), but the shown break is wrong; something has to go on a new line. Lead's reading: the base list `: Service(...)` starts its own line. A rule of the maintainer's own, so it is asked back with concrete outputs before anything is built on it.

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

- Fact for question 2, run through `scripts/format.sh --max-line-length 80`: today a base list on its own line behind a multi-line parameter list is joined back to `) : Service(...)` (FMT-BREAK-041), while a constructor initializer starts its own line, indented by one level (FMT-BREAK-010). The maintainer's rule therefore changes FMT-BREAK-041 for a primary constructor.
- Last step finished: first batch answered except question 2. Confirmation asked as 2.1 (A parameters one per line and base list on its own line; B base list moves first, parameters break only when still too long) and 2.2 (A also for an authored multi-line parameter list within the limit; B only when the width wraps, otherwise as written). Next: record the confirmation, then the full draft (spec author).
