Role: auditor
Commit: 742ed2125e7954a2faab53b25267f83a532c425a
Verdict: pass, text cleanup

## Scope
Head `742ed2125e7954a2faab53b25267f83a532c425a`, base `3eba3a463c24b5d6aa4f8ba4b7c61de7f529719e` (`git ls-remote`, `origin/main`, and the merge base agree). Repair delta against `7e17b747bba350f1fd0c8698887a2fd05e29043b`: repair rounds 1 (68cda4d, texts) and 2 (c718c50, tests). Nothing under `src/`, `sdd/specs/`, or a script changed, so the evidence of 15-auditor.md on the engine stands. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | `AGENTS.md` states the command, its reason, and its end once. `CONTRIBUTING.md`, `cleaner.md`, `test-implementer.md`, and `scripts/README.md` follow it, and their links resolve. No other tracked text tells anyone to format this repository's files without the option; the remaining `format.sh` mentions concern fixtures or are records. The corrected example path exists. |
| 2 | closed | The untrue sentence is gone, and the counts it was reported with now stand in the text and hold (counted again: 12 nested and 12 side-by-side lists 13 layouts; 4, 8, 12 `orderby` clauses 11, 37, 79, nested and side by side). A shape the finding did not name contradicts the new text: finding 4. |

Both new findings are confined to one Markdown sentence each. They reach no compiled code, diagnostic, rule metadata, or command.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | low | `AGENTS.md`, *Workflow expectations*, the paragraph below the format command | FC-031 | – | PR-introduced | "without it, the formatter wraps every line over 150 characters of each file you touch" is untrue: a line without a break point, or one held back by an operator, pattern, or collection (FMT-BREAK-086), stays long. Counted on a copy of `src/`: 1187 lines over 150 that are not comment lines, 519 of them left after `scripts/format.sh` without the option. The next sentence of the paragraph itself says that operators are not wrapped yet. | "without it, the formatter wraps lines over 150 characters in each file you touch". Owner: spec author. |
| 4 | low | `sdd/changes/2026-12/wrap-by-width.md`, *The cost of a wrap*, second bullet | FC-031 | #2 | PR-introduced | "Several break points on one line need one repetition for each that has to break, whether they are nested or side by side" is untrue for lists side by side inside another list. `r.F(r.G(a, b), r.H(c, d), r.I(e, f));` with long names, maximum 40: four lists on one line have to break, and two repetitions do it (3 layouts, by `scripts/trace.sh`), because the inner lists stand on lines of their own once the outer one is broken. The paragraph above the list is right. | State the bound instead of a number, which decides every shape: "need **at most** one repetition for each that has to break". The two counts of 12 lists stay as examples of the worst case. No further case is needed. Owner: spec author. |

Finding 4 repeats the class of #2 only as a text: no two components share a decision, so no structure is behind it, and the bound ends the enumeration.

## Guard scope
_N/A — the repair changes no predicate, guard, or exemption._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The length this repository's files are formatted with | `AGENTS.md` owns reason and end; `CONTRIBUTING.md` and the example in `scripts/README.md` repeat only the command, and `AGENTS.md` names both for the removal; the two role files refer to it | one owner |
| When a `break-missing` gap is accepted | `scripts/README.md`, unchanged; it still describes the tool | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit` | the acceptance limit of `scripts/README.md`: 150 accepted, 151 not, CRLF not counted | another limit, or the line ending counted | unchanged assertions and the same six rows; only the construct and its gap class differ. A line with `\|\|` and no other break point stays long (FMT-BREAK-086, first item; answer 8A). The length constants are right: 21 and 24 characters beside the elements | as strict as before |
| `…ExecuteAsyncFindsNoGapInAnAuthoredArgumentListWrapOverTheLimit` (new) | up to 150 an accepted gap, over it no gap at all | the wrap missing (a differing gap, as on `origin/main`) or wrapping at 150 | asserts the summary line and both sections in every row | adequate; decided by FMT-BREAK-077 and FMT-BREAK-083 |
| `InterpolatedAttributeListLayoutTests.RemovedAttributeLineBreakOutsideTheInterpolationDoesNotCountInCSharp10` | the attribute's line break does not count (FMT-BREAK-044, FMT-BREAK-062) | the element judged as multi-line, so the list or clause is laid out over several lines | `AssertRuleResult`, inputs and expected texts unchanged. The joined lines have 159, 131, and 134 characters, so only row `Clause` needs the missing maximum, and the other two give the same text with 150 | as strict as before; the wrap of such a clause is FMT-BREAK-088's, tested in `WrapByWidthOrderByTests` |

Requirement tags: FMT-BREAK-044 and FMT-BREAK-062 still name what the third test verifies, and it rightly gets no FMT-BREAK-088, whose effect it switches off. The two tool tests carry none, like every other test of that class: the tool has no spec.

Visible output (check 10): no expected formatter output changes. The changed expectations of the tool tests follow FMT-BREAK-077 and FMT-BREAK-086 (answers 3A and 8A).

Comments (check 8): the new summaries, the renamed constants, and the summary of `LongExpressionCostTests.AssertCostComparableToControl` describe the code; FMT-PIPE-042 states the repetition it names. No old name is left.

Scope (check 9): only the asked repairs changed. The additions beyond the two findings (the wrong example path in `scripts/README.md`, the third test, the cost comment) are named in 16-spec-author.md, 17-test-implementer.md, and decisions 17 to 19. The three changed C# files need no formatting (`scripts/format.sh --check` with the option: 0 of 3).

## Failure classes dismissed
- FC-016 — closed with finding 1; every sibling place was searched again.
- FC-017, FC-033, FC-034, FC-035 — *Assertion adequacy*.
- FC-037 — no text-only claim is relied on for the test commit; that of 68cda4d is confirmed by its changed paths, all Markdown.
- Every other class — it needs changed production code, and nothing under `src/` changed.

## Architecture findings
_None._

## Hints
_None._ Those of 15-auditor.md stand.

## Follow-up candidates
_None._
