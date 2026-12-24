Role: auditor
Commit: f2a1b7a405d3d0f2c7fe703d33a0467c280f0ae8
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of thoenissen/Reihitsu#1650. Head f2a1b7a405d3d0f2c7fe703d33a0467c280f0ae8 is the checkout; `origin/main` dd7490d31f4ced501f0481423bff28560845ac23 is its merge base, so it is merged. The diff is what the handovers describe, and `scripts/lane-check.sh behavior-change` confirms the lane.

Run on the head, with fixtures outside the repository (no `build.sh` or `test.sh` run was needed):

- **A corpus of 186 indexer lists:** six wrap shapes (one per rule, and one that holds the mistakes of all five together), each with 31 forms of the last parameter. The forms are joined breaks, kept operator, conditional, and string wraps, raw and verbatim strings, attribute lists over lines, a raw string in an attribute, function pointer, `scoped`, `in`, `ref readonly`, `params`, a verbatim identifier, blank lines, and a tab in a literal. `scripts/compile-fixture.sh`: 180 compile; the 6 function-pointer ones need `/unsafe`.
- **`scripts/apply-fix.sh`, RH5105 to RH5109, LF and CRLF:** 628 arms fixed in one iteration; none not converged, invalid, or with line-ending drift. The LF results differ from their inputs in whitespace only.
- **`scripts/format.sh --force`** gives the same text for every LF fix result as for its input.
- **Ten further indexers**, all compiling: tabs, members on one line, `I.⏎this⏎[`, a multi-line accessor list, a list in each branch of an `#if`, documentation and comments around the list, an expression-bodied neighbor, a lambda in an accessor, commas on lines of their own, a list of about 200 columns. Reports and fixes are as the specs state; the file with tabs is reported without a fix, as for every fix.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which lists the five rules check (`ParameterListLayoutPolicy.GetCheckedParameterList`) | Every `ParameterListSyntax`; a `BracketedParameterListSyntax` whose indexer has no expression body | RH5419 checks indexers with an expression body | Complementary, split on the indexer's `ExpressionBody`; an accessor's `=>` does not count on either side | holds |
| RH5105 leaves out a parenthesized lambda | The list's parent | The deleted `ParameterListParentPolicy`; `LineBreakListRewriter.VisitParameterList` | Same exception. The deleted list named every other owner, so nothing new is reported | holds |
| A gap with a comment, a directive, or disabled text is not reported | The gap in front of the reported token | SHARED-JOIN-001 through the same helper as for a method | Same helper, unchanged | holds |
| Fix withheld for a comment or a directive (`MayLayOutParameterList`) | From the opening token's leading trivia through the closing token's leading trivia | FMT-BREAK-058's condition, from `[` through `]` | The guard also takes the leading trivia of the `[`, as for a method; it is never narrower than the formatter's condition | holds |
| RH5105 fix withheld (`HoldsParameterThatSpansLinesFromTheOpeningLine`) | Parameters that start on the line of the opening token | RH5105-005 | Only the token type changed | holds |
| One line or one parameter per line | Decided by the formatter alone | FMT-BREAK-058 | No fix predicts it | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which indexer lists are checked | `ParameterListLayoutPolicy` (Reihitsu.Analyzer/Core) | one owner |
| Opening and closing token of either list kind | `SyntaxNodeUtilities.GetOpeningToken`, `GetClosingToken`; `RH5035...Analyzer` and `ArgumentAlignmentContributor` read the tokens inside a type switch over several list kinds | one owner; the two others make no decision about it |
| Parts and guard of a parameter list in a fix | `ConstructPartsCodeFixUtilities` | one owner |
| The rule in the specs | SHARED-JOIN-004, SHARED-JOIN-005; the five specs, RH5419, and FMT-BREAK-011 refer to them | one statement |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ListIsReportedUnlessTheIndexerHasAnExpressionBody`, `ListIsReportedForEveryFormOfAccessor`, `ListWithFewerThanTwoParametersIsReportedForItsBrackets` | SHARED-JOIN-004 on both sides of the exception, for each rule | A missing mark, a report in class `C`, or a report at another rule's mark | `Verify`, exact set | adequate |
| `ListWithEveryMistakeIsLaidOutInEveryKindOfContainer` | Reports and layout in every container; one Fix All iteration | A container missed, a second iteration, a moved `[` | exact text; asserts that every marked list was replaced | adequate |
| `LineBreakInsideAParameterThatTheLayoutJoinsGivesOneLine`, `ParameterThatStillSpansLinesGivesOneParameterPerLine`, `VerbatimStringThatSpansLinesKeepsItsContent` | SHARED-JOIN-005 on both sides of its condition | Another layout, changed literal content, a mixed line ending | `VerifyCodeFixWithEndOfLine`, exact raw text, LF and CRLF | adequate |
| `CommentOrDirectiveInTheListWithholdsTheFix`, `SpecExampleListWithACommentOrAParameterThatSpansLinesIsReportedWithoutAFix` | The diagnostic stays, no fix | An offered action or a missing diagnostic | `VerifyNoCodeFixIsOffered`; the rows without a mark for the rule use `Verify`, next to the reported gap in `GapWithACommentOrADirectiveIsNotReported` | adequate |
| `GapWithACommentOrADirectiveIsNotReported` | SHARED-JOIN-001 per gap | A report across the trivia; the same gap without trivia must be reported | `Verify` | adequate |
| `FormattedListsWithoutAFixAreNotReported` | SHARED-DIAG-010 | A report on the formatter's output | exact formatted text, then `Verify` | adequate |
| `CommentsAroundTheListKeepTheFix`, `CommentOnTheLineOfThisKeepsTheFix` | Comments outside the list do not withhold the fix | No fix, or a moved comment | exact text | adequate |
| `GetFixAllScenario`, `OneFixCorrectsEveryCommaOfTheList` | Fix All over three lists, and over two commas of one list | More than one iteration, or another result | batch base; one iteration each | adequate |
| `SyntaxErrorKeepsTheListFromBeingReported`, `SyntaxErrorWithholdsTheFix` | SHARED-JOIN-002, SHARED-FIX-011 | A report, or an offered fix, next to the error | paired with the file without the error | adequate |
| The remaining tests of each rule | The spec examples; RH5105-005 on both sides; an empty first parameter; an empty list; a directive between parameters | Another span or another text | exact | adequate |

Before the implementation, 281 of these 294 cases failed for a missing diagnostic (`05-test-implementer.md`), and their expected texts come from the specs, not from the code (FC-035).

**Decided outputs (check 10).** Every expected value is decided: which lists are reported and the one-line layout by 1A, expression bodies by 2A, lists on several lines and withheld fixes by 3A, the texts by 4A. The empty list, the empty first parameter, RH5105-005, and the syntax errors follow unchanged requirements that SHARED-JOIN-004 carries over ("as for a method", 1A). The five rule pages say the same.

**Issue goal.** The issue asks whether RH5106 and RH5107 check the list; 1A and 2A answer it. Its own input has an expression body and stays with RH5419, which the PR states (decision 5).

## Failure classes dismissed

Checked against the change, and hold: FC-001, FC-002, FC-003, FC-004, FC-005, FC-007, FC-008, FC-009, FC-010, FC-013, FC-015, FC-016, FC-017, FC-019, FC-020, FC-021, FC-022, FC-023, FC-024, FC-027, FC-031, FC-033, FC-034, FC-035, FC-043. Matrices walked: *Trivia in a gap*, by the gap tests and the withheld-fix tests; *Parents of the handled node* — an indexer declaration is the only parent of a bracketed parameter list.

Dismissed:

- FC-006 — no fix builds or removes a token; the run above changed whitespace only.
- FC-011, FC-012, FC-014, FC-028, FC-032 — no formatter behavior changes: two private helpers moved to `Reihitsu.Core` with the same bodies.
- FC-018, FC-036 — no rename.
- FC-025 — the indexer is the one member kind involved; its expression-bodied form is the exception checked above.
- FC-026 — each fix finds the list through the reported token's parent, not by text.
- FC-029 — no key/value layout.
- FC-030 — the fixes format the parameter list alone, with its parameters as parts.
- FC-037 — no text-only claim.
- FC-038, FC-039, FC-041, FC-042 — no shape is declared unsupported; FC-040 is retired.
- FC-044 — the layout is read from the formatter, not modelled.
- FC-045 — no type decision.
- FC-046 — no new walk: the same loops and the same per-list verdict cache on a second list type.

## Architecture findings

_None._

## Hints

- `squad/deferred/parameter-list-parent-policy-names-every-owner.md` still describes the deleted `ParameterListParentPolicy`; decision 7 has the lead delete it.
- The cleaner's Release build (`10-cleaner.md`) predates the merge of dd7490d. The builds behind the scripts above compiled the analyzer, code-fix, formatter, and CLI projects on the head; the test projects were not built there.
- The summaries of the first test in the RH5106, RH5108, and RH5109 indexer test classes break a line in the middle of a sentence ("reported, and the fix puts the list on / one line"). Their content is right.

## Follow-up candidates

_None._
