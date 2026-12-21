# Lead — rh3002-parse-check-cost

- Issue: thoenissen/Reihitsu#2209 (`agent-filed`). Branch `claude/hopeful-davinci-q7hog2`, PR #2409 (draft claim).
- Base: `origin/main` at 68909056.
- Lane: **docs**. The maintainer's answer leaves the code as it is; the remaining goal is text: a spec statement and a doc-comment correction (C# comment, proven text-only). The issue's `Lane: bug-fix` line predates the answer.
- Intake check: the text goal does not hold on `main`. `sdd/specs/analyzer/RH3002.md` says nothing about analysis time, and the doc comment of `RewriteParseUtilities.ParsesAsWritten` still says "the cost does not grow with the size of the document".
- Roles run: spec author, spec checker, validator (the diff holds a C# file, so it is not build-free). Skipped by the lane: skeptic, test implementer, implementer, cleaner, auditor.

## Maintainer answers

- 2026-12-21, option C of the issue's open choice, given before the run in the coordinator session (`Decisions` in `sdd/work/coordinator/state.md` on branch `coordinator`, and the issue's last comment): RH3002's reports stay unchanged at every size, `for (await (task); ; )` is never reported, and neither a size bound nor a combined Fix All check is introduced. RH3002's spec states that analysis time is quadratic in the number of reported pairs of one list, and the claim that the cost does not grow with the document is corrected.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | The issue comment that records the answer carries the agent footer, which makes it a proposal by itself. Is the answer the maintainer's? | Yes; not asked again | The coordinator's decision log records the maintainer's answer 2C to the question as it was posed, and the maintainer started this run after it | The answer keeps every report as it is on `main` | – |
| 2 | Claim | The issue's "Done when" asks for a cost test per shape that fails on the unfixed code | Dropped | The quadratic cost is accepted, so there is no fixed code for such a test to pass on | Tests only | – |
| 3 | Spec author | Is the accepted cost a requirement or a non-goal? | Non-goal, no change doc | It states a deliberate exclusion; no behavior changes | Reports are unchanged | 110f93eb |
| 4 | Spec author | Should the spec also name pairs spread over many short lists of one member? | No | The maintainer's answer names the pairs of one list; the doc comment covers the member | Internal wording | 110f93eb |

## Follow-up candidates

- `register` (passes no filter condition: damages no code, a depth of hundreds is no real-code shape): nested reported receivers `((a)[0])[0]...` grow faster than the square of the depth (01-spec-author.md).

## Next step

Repair round 1 (finding 1 of 02) is written; spec checker on the repair and validator, then publish.
