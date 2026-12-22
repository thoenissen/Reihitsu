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

Second batch (the maintainer took every recommendation):

- 8A: a break point in front of a construct that is not wrapped by length yet, on the same line, stays; the line stays long until #2229 and #2230. Same complete list as 3A. The confirmed rule for a primary constructor in front of its base list holds. A construct in front of the break point (`values[index + 1] = registry.Load(...)`) holds nothing back.
- 9A: a call in front of `is` (with a type or a pattern) or `as` is wrapped now; a pattern with `or`, `and`, or several properties follows 8A.
- 10A: property reads behind a chain's only call stay behind it, also when the line stays too long.
- 11B: the orderings of an `orderby` clause over the limit break first, one per line; an ordering is wrapped inside only when its line is still too long. A clause that fits is joined as today. A fourth break point of this run.

Question 12: A. A code fix joins the orderings of an `orderby` clause as today, also one that formatting wrapped by its length. The specs already give this output.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Where the wrap runs, given FMT-PIPE-001 and FMT-PIPE-025 | State it as behavior: the length is that of the finished line, the wrapped text is laid out by the phases again; one named exception in each requirement. The skeptic challenges it. | The alternative predicts later phases, which both requirements reject | Same output; only the requirement wording | (full draft) |
| 2 | Spec author | Code-fix entry points without a limit rule | Extend SHARED-FIX-014 to every entry point a code fix calls | The recorded rule: no new line breaks through a code fix | That rule decides it; no output changes | (full draft) |
| 3 | Spec author | Documentation of the setting for package users | Short section in the package README, no rule page | The issue asks for either place | Not one of the visible surfaces | (full draft) |
| 4 | Spec author | Root `reihitsu.json` | No `formatting` section in this run | The shipped analyzer reports the section as invalid until the binaries are rebuilt | Repository configuration only | - |
| 5 | Skeptic | The repository's own files over 150 characters | `FormatterProducesNoChangesOnSourceFile` formats without a limit; the other self-hosting rows stay at 150. The files are rewritten once, after #2230. Until then this run formats with `scripts/format.sh --max-line-length 2147483647` | Rewriting 743 files now adds about 6,500 lines, breaks the Release build at ten members, and is repeated by #2229 and #2230 | A test and this repository's sources | (amendment) |
| 6 | Skeptic | "Cost linear in the line length" | Linear for a flat list or chain; one layout run per nesting level otherwise. Nested inputs of the existing cost tests that are not about the wrap pass a length | The output of nested lists is itself quadratic; real code needs at most three runs | Same output | (amendment) |
| 7 | Skeptic | "Done when" of the trivia-free measurement | Measured by the `break-missing` gap classes, not by long lines | The report lists gaps, not long lines | Measurement only | - |
| 8 | Skeptic | Wording gaps in FMT-PIPE-042, FMT-BREAK-078, -083, -086 | Amend as 03-skeptic.md states: termination cause, phase requirements that bind the wrap, UTF-16 length, boundaries stated by cause | Each is a gap in the statement | No output differs | (amendment) |
| 9 | Skeptic | Base list of a union (02, question 4) | Unchanged, not asked | The maintainer limited the rule to primary constructors; a union has none | Decided by the recorded answer to question 2 | - |
| 10 | Spec author | Internal choices and the seven cases of 04-spec-author.md | Accepted as written; the change doc is accepted | Each follows from an answer as the handover states | Decided by answers 1A, 3A, 4A, 6B, 8A, 9A, 11B and the rule for primary constructors | 16af61e |
| 11 | Implementer | Six disputed tests (06-implementer.md) | All upheld. (a) Four tests whose input holds no line break: the input or helper changes, not the formatter. (b) Row `Line break in a comment`: the parameters stay on one line. (c) The example of FMT-BREAK-079, in the change doc and its test too: line `b` has 73 characters behind the chain's break, so the example is replaced by one that shows the rule | FMT-PIPE-007; FMT-BREAK-012 with SHARED-BLANK-008; FMT-BREAK-077 | Unchanged or answered requirements decide each output | ecc1e3e, ce5f8ef |
| 12 | Implementer | A line waits while a line in front that can move it still has a break point | State it in FMT-BREAK-077 and pin it with a test | FMT-PIPE-004 fails otherwise; it is the general form of "a line that another break moves" | It decides only which breaks are unnecessary; no answered output changes | ecc1e3e, ce5f8ef |
| 13 | Test implementer | No test pins the line ending the wrap writes in a document without a line break | Accepted; the auditor judges the gap | FMT-PIPE-007 owns the fallback and the wrap writes the detected ending | Test coverage only | - |
| 14 | Spec checker | Four findings (10-spec-checker.md), all text | Repair round 1. README and change doc: spec author. The two doc comments: the cleaner instead of the implementer, proven text-only | The cleaner runs after the repair anyway; no compiled code changes | Object initializers are always laid out over several lines (FMT-BREAK-021), so the wrap of a call inside one agrees with answer 3A; only the README wording was wrong | 57c9c1e, d632ad3 |
| 15 | Before the auditor | Merging main (#2425) puts the RH3202 test class at 3,066 lines, over RH2111's 3,000; the Release build fails | The tests this run added there move to a test class of their own | Both sides added tests to one class; no suppression, no test dropped | Tests only | d30335f |
| 16 | Before the auditor | Cleaner after the merge and decision 15 | Not run again: format check over all changed C# files (0 of 49 to format) after the merge, the new and restored file formatted, `scripts/build.sh` 0 warnings and 0 errors at d30335f | It would repeat both checks | No code changes | - |
| 17 | Auditor | Two text findings (15-auditor.md) | Both repaired by the spec author, proven text-only, no second audit. The length for this repository's own files is stated once, in `AGENTS.md`, and the other places follow it | Without it, the documented format step would undo decision 5 file by file | Instructions for contributors and agents only | 68cda4d |
| 18 | Spec author | Three rows of `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit` fail since the wrap was built; no focused filter covered the tooling project | Repair round 2, test implementer: the rows move to a construct that is not wrapped by width, and the wrapped argument list gets its new expectation; the untrue cost comment in `LongExpressionCostTests` is repaired with it; the full default test set runs | The formatter now makes that wrap (FMT-BREAK-077), so no gap is left; the acceptance rule in `scripts/README.md` is unchanged | Measurement tooling and tests only | c718c50 |
| 19 | Test implementer | Row `Clause` of `InterpolatedAttributeListLayoutTests.RemovedAttributeLineBreakOutsideTheInterpolationDoesNotCountInCSharp10` formats without a limit | Accepted | Its joined `orderby` line has 159 characters, so FMT-BREAK-088 wraps it; the test is not about width | Decided by answer 11B | c718c50 |
| 20 | Repair round 2 | No separate cleaner and spec checker | The test implementer formatted and built without warnings; the auditor of the repair also judges the requirement tags and the texts of 68cda4d | Test code and text only, no change under `src/` | No output changes | - |

## Follow-up candidates

- Rewrite `src/` and `tests/` with the finished wrap after #2230, let the self-hosting row format at 150 again, split the members that then exceed RH2008 and RH2111 (03-skeptic.md), and remove the temporary length from the format step in `AGENTS.md` and the places that follow it (15-auditor.md) — `issue` (repository upkeep, not filtered).

## State

- Fact for question 2, run through `scripts/format.sh --max-line-length 80`: today a base list on its own line behind a multi-line parameter list is joined back to `) : Service(...)` (FMT-BREAK-041), while a constructor initializer starts its own line, indented by one level (FMT-BREAK-010). The maintainer's rule therefore changes FMT-BREAK-041 for a primary constructor.
- Audited SHA: 7e17b747bba350f1fd0c8698887a2fd05e29043b, verdict pass with text cleanup.
- Last step finished: test implementer (17), c718c50. Next: auditor on the repair `7e17b74..HEAD` (18) and validator (19) in parallel, then publish.
