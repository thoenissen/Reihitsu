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
- 2, confirmed as 2.1A and 2.2A: when the parameter list of a primary constructor spans several lines, the base list starts its own line with its colon, indented by one level (as a constructor initializer is), and the base types stay together on that line. It holds whether the width or the author wrapped the parameters, and whether the base list holds a base class, interfaces, or both. For a line over the limit the parameters break first, one per line, and the base list moves with them.
- The maintainer limits this rule to primary constructors: ordinary inheritance, a type without a primary constructor, must get no such layout. A primary constructor whose parameter list stays on one line keeps its base list on that line (shown in the question).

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
- Last step finished: full draft (02-spec-author.md), four open output questions in it. Next: skeptic (handover 03), then the second batch of output questions before the test implementer. Open for the lead: the repository's own files over 150 characters, which the self-hosting test compares with their formatted form.
