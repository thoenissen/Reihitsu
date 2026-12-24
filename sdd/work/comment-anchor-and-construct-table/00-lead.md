# Lead — comment-anchor-and-construct-table

- Issues: thoenissen/Reihitsu#1097 (`agent-filed`), thoenissen/Reihitsu#1098 (`agent-filed`). Both texts record maintainer decisions of 2026-10-18 on thoenissen/Reihitsu#1058; the text itself is agent-written.
- Branch: `claude/sharp-galileo-x4mwt4`; PR: thoenissen/Reihitsu#2453 (draft)
- Lane: behavior-change — both issues change which comments the region rules report and need a change doc; #1098 also changes the formatter's list-element join. They share the mechanism: the comment-position decision of `sdd/specs/shared/comment-placement.md`.
- Roles run: all of the lane. Skipped: none.
- Maintainer clarifications in issue comments: none (neither issue has comments).

## Intake check (main dedcf31, `scripts/apply-fix.sh --diagnostics-only`, RH5038 and RH5049, LF and CRLF)

- #1097: goal does not hold yet. RH5038 today reports a comment before `.Name` in `a.B().Name` and before `!?.C()`, and does not report one before `?[0]` after a call, before `++`, or before `is Color.Red`. Already as decided: `a.B()`, `?.Q`, `->B()`, `is null`, `+ b`.
- #1098: goal does not hold yet. RH5038 today reports none of the five examples marked "reported"; the two "still exempt" examples are already not reported. The formatter goal was not run.

## Maintainer answers

Batch 1 (shape questions 1 to 4 of `01-spec-author.md`, on #1098), answered 2026-12-23: 1A, 2A, 3A, 4A.

- 1A: everything between a construct's opening and closing brace belongs to the construct; none of the four inputs is reported.
- 2A: the clauses of a query behind its first `from` clause count like the arms of a `switch` expression; neither input is reported.
- 3A: a comment outside the delimiters is reported for all five constructs; the list of five is complete.
- 4A: the formatter joins the four shown line breaks inside list elements, in every list whose elements it joins; the exceptions the question lists stay as they are.

Batch 2 (questions 1 to 3 of *Open output questions* below), answered "as recommended": 1A, 2A, 3A.

- 1A (#1097): the first sentence of the RH5049 page's *Description* also names `is` and `as`; title and message stay.
- 2A (#1097): a comment inside a dotted name anywhere in a pattern is reported by the seven region rules, behind `is`, `not`, and `or` alike; a dotted name in a pattern is a name, not a chain.
- 3A (#1098): inside a list element, the formatter joins the line break between a string over several lines (verbatim, raw, interpolated; complete list) and `switch`; the break in front of such a string stays, and the string's own lines do not change.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | #1097 says RH5048 and the region rules never report the same comment; `Use(a` / comment / `.B())` gets both today | Keep both reports; leave the sentence out of spec and change doc; the PR states the departure | The issue's own example requires the region report, RH5048-001 the other, SHARED-COMMENT-003 both | Both outputs are demanded by unchanged requirements and stay as on `main` | - |
| 2 | Spec author | #1098 asks for one narrowed table; FMT-INDENT-013 reads the same decision | Analyzer and list-element join share the narrowed boundary; FMT-INDENT-013 stays unchanged; a brace another requirement places on its own line is not joined | The prototype showed wrong lambda-block columns when it was narrowed there too | The indentation output stays as on `main`; the join output is question 4 | - |
| 3 | Spec author | One change doc or two | One for both issues | Both change SHARED-COMMENT-004 | Internal | - |
| 4 | Spec author | A comment between `(1, 2)` and `{ X: 1 }` of one pattern | Reported | #1098 decides it: a comment between a construct's leading part and its opening delimiter is reported, and the property pattern is named there; 3A's list, answered as complete, is not extended | Decided by the maintainer's decision in #1098; listed in the PR | 1c9aeb7 |
| 5 | Spec author | `checked` / `typeof` with a line break in front of their parenthesis, in front of `switch`, inside a list element | Joined | Answered pattern of 4A: the break splits one element without structuring it | Covered by answer 4A; listed in the PR | 1c9aeb7 |
| 6 | Spec author | RH5401 and RH5419 offer their fix where only such a break kept the member on several lines | Accept | Unchanged RH5401-004 and RH5419-004 demand it | Demanded by unchanged requirements | 1c9aeb7 |
| 7 | Spec author | SHARED-COMMENT-009 with its own chain model; `is`/`as` named in RH5049-001; boundary stated once in SHARED-COMMENT-006; property and positional clause as two constructs | As drafted | One statement per rule | Internal | 1c9aeb7 |
| 8 | Skeptic | Architecture finding: the list-element join and the owner of FMT-BREAK-046 would both decide an array initializer's brace | Change the structure in this run: the brace is decided by the owner of FMT-BREAK-046, on the lines the other requirements leave; the join predicts nothing | Refusing the class would change answer 4A, and a judgment in the join predicts later rewriters. Escalation 9 when it needs more than about 100 production lines or a new type | FMT-BREAK-046, FMT-BREAK-063 and FMT-PIPE-004, unchanged, demand the one-pass result | b6ccda0 |
| 9 | Skeptic | Architecture finding: FMT-PIPE-024's *List element* row states the wide boundary | Amend it to the boundary of SHARED-COMMENT-006; one table for both, the wide question of FMT-INDENT-013 derived from it | One statement of the boundary | RH5206-003, unchanged, demands the layout the file gets | b6ccda0 |
| 10 | Skeptic | FMT-BREAK-015 on which lines a brace is judged; FMT-INDENT-013 which tokens count | Clarify both | Readings could drift | No output changes | - |
| 11 | Skeptic | Rows missing in the change doc | Add all: `a?[0]` / comment / `.B()`; namespace or type prefix as a link; `} switch`; two switch expressions behind each other; a joined line the wrap by width breaks; the RH5206, RH5302 and RH5308 results | A changed test value must be decided | #1097 ("any link", element access is none), answer 4A, or an unchanged requirement gives each; listed in the PR | - |
| 12 | Skeptic | 16 existing analyzer tests assert the old verdict, the issue names two | All 16 change | Each asserts a verdict the issues or answers changed | Decided by #1097, #1098, 3A | - |
| 13 | Spec author | Placement of the amended rules: FMT-BREAK-046 states the brace join, FMT-PIPE-024 decides by the root's first token, a type-position name is stated by its cause | As drafted | One statement per rule | No output beyond the decided ones | 541838c |
| 14 | Spec author | 2A's "anywhere in a pattern" also covers a relational pattern's value and a name inside an expression of the pattern | Reported, as on `main` | Answered pattern of 2A: a dotted name in a pattern is a name | Covered by answer 2A, and no change against `main`; listed in the PR | fd3dcd1 |
| 15 | Lead | Accept the change doc | Accepted | Skeptic ran, amendments and answers are in | Every listed output is decided | fd3dcd1 |
| 16 | Test implementer | A 17th existing test (`IsOwnedByNestedConstructReturnsTheOwnershipOfEachConstruct`) asserts the old boundary, and its assertion on `ListElementInteriorUtilities.FindOwningConstruct` is dropped | Accept both | The visible behavior of both boundaries is pinned by formatter tests | Its verdicts follow #1098 and 3A | 0186fec |
| 17 | Lead | `origin/main` moved during the run | Merged 2ad336e before the cleaner instead of only before the auditor | The cleaner runs once, on the merged tree | Main's changes and this run's touch different outputs (`08-spec-author.md`) | 18d171b |
| 18 | Implementer | `FluentChainUtilities.GetInvokedLinkOperator` now also serves links that are not calls | Rename in this run (adjacent cleanup, few references, existing tests cover it) | The run's change made the name wrong | Internal | 0b6f17e |
| 19 | Spec author (merge) | Release build fails: RH2111 on `SyntaxIndentationUtilities`, 517 lines, limit 500 | The implementer reduces or splits the class; a new type for it is part of the issues' own fix, no escalation 9 | The run's own lines exceed the limit; suppressions are ruled out | Internal | 0b6f17e |

## Open output questions

None open. Batch 2, answered above, was: `04-spec-author.md` names the places each answer changes.

- RH5049 rule page, first sentence of *Description* (`02-spec-author.md`).
- #1097: a comment inside a dotted name in a pattern (`03-skeptic.md`, question 1).
- #1098: a line break between a multi-line string and `switch` (`03-skeptic.md`, question 2).

## Follow-up candidates

- RH5206, two switch expressions behind each other on one line: the fix makes no progress (`03-skeptic.md`) — `register`: damages no code, no corpus hit.
- Analyzer cost of a comment in front of every link of a long chain, more than linear on `main` already (`06-test-implementer.md`) — `register` unless the run's change removes or worsens it: damages no code, no corpus hit named.
- Cleanup: the tokens that form a link operator are stated in `FluentChain.GetLinkOperatorTokens`, `FluentChainUtilities.GetLinkOperator`, and `FluentChainAnalysisHelper` (`12-auditor.md`) — `register`, cleanup, exists on `main`.

## State

Audit passed (12), audited SHA 4b1d7c96330e68c59a457d430fe2e2afe1a79f6d, no findings. Validator (13) running, then publish (section 8). No candidate is marked `issue`, so no issue manager. The PR must state decision 1's departure.
