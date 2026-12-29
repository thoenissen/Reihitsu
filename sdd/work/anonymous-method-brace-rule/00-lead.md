# Run: anonymous-method-brace-rule

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1988 (`agent-filed`; goals are proposals) |
| Branch | `claude/optimistic-cannon-litfvm` |
| Pull request | thoenissen/Reihitsu#2536 (draft claim) |
| Lane | behavior-change: a new or widened diagnostic; every role of the lane runs, none is skipped |
| Audited SHA | none yet |

## Intake check

The goal does not hold on `main`. `scripts/apply-fix.sh --diagnostics-only RH5205` on a fixture with four misaligned anonymous-method blocks (`static delegate`, `delegate(int a)`, `async delegate`, an argument) and one misaligned `static () =>` block reports only the lambda. `scripts/format.sh` puts each anonymous-method block under `async`, otherwise under `delegate`, also behind `static` (FMT-INDENT-031).

The issue's comment carries the agent footer, so it is a proposal and no clarification of the maintainer. Its text says "under `delegate`", but its example shows the block under `static`.

## Maintainer answers

1. Escalation 5: a rule of its own, RH5207, with a code fix (option A). Departing from the option as asked, an opening brace on the line of `delegate` whose block spans several lines is reported too.
2. Boundary of answer 1 (option A): a block written completely on one line (`delegate { return 1; }`, `delegate { }`) is not reported by RH5207 and stays with RH5417. A brace on the line of `delegate` whose block spans several lines is reported, and the fix gives the formatter's layout. Shown with the question and accepted with it:
   - ID and title: RH5207, "Anonymous method opening braces should be aligned"; Layout, warning, enabled by default, with a code fix.
   - Message: "Anonymous method opening brace should be on its own line, aligned with the anonymous method anchor."
   - RH5205 stays unchanged: a lambda's brace on the arrow's line (`() => {`) is still not reported.
   - Anchor: `async`, otherwise `delegate`, also behind `static`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Anchor of a `static` anonymous method: `delegate` (text) or `static` (example of the issue's comment) | `delegate` | FMT-INDENT-031 is unchanged and states it; the maintainer decided it (`sdd/changes/2026-11/lambda-paren-hole-break.md`, answers 4 and 6) | an unchanged requirement and a recorded answer demand it | – |
| 2 | Spec author | One-line block on a line of its own below `delegate`, in another column | not reported | answer 2 covers it: it names every block written completely on one line, and its reason (one brace, one diagnostic; RH5417 reports it) gives only this output | follows the answered pattern of answer 2; listed in the PR as input and output | 41d8a32 |
| 3 | Spec author | Code-fix title | "Normalize anonymous method brace alignment" | the counterpart of RH5205's "Normalize statement lambda brace alignment" | the list of visible surfaces names what a fix writes and whether it is offered, not its title; the PR names it | - |

## Follow-up candidates

None yet.

## Next step

Spec author done (41d8a32). Skeptic running, then output questions if any, then test implementer.
