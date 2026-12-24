Role: auditor
Commit: 4bb9f51d02a669b397cf1413d92869f6dfc54da8
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head 4bb9f51 against `origin/main` ffdb18c, which `git ls-remote` returns and which is merged. The checkout is the head. The diff is what the handovers describe: four production files, one rule page, the spec, the change doc, the tests, and `sdd/work/`. `scripts/lane-check.sh behavior-change`: confirmed.

Every requirement of thoenissen/Reihitsu#2135 is addressed (answers 1A and 2A, rule page answer C); nothing is out of scope.

Runs, fixtures outside the repository, LF and CRLF:

- One 100-line fixture with a parenthesized one-line branch in 26 places (yield, argument, initializer, switch arm and `when`, `if`/`while`/`lock`/`for` header, lambda, query clauses, assignment, `??` and `+` operand, tuple, regular, verbatim, and raw interpolation holes, raw string in the condition and in a branch, `#if` around a branch, both nesting forms, conditions of several lines): the fix converges (35 iterations, one per diagnostic), compiles, and keeps every literal, comment, and disabled text. `format.sh` twice is stable, and its output has 0 diagnostics.
- Anchor fixture (what stands in front of the inner condition: a comment over two lines, a verbatim string over two lines, `(` ending its line, `(((`, `#if` in the condition): fix converges, formatter stable, 0 diagnostics on its output.
- `--lang-version 10` with a verbatim hole over lines and nested interpolation: fix converges.
- `format.sh` of this head and of ffdb18c give identical files for all of these and for a 100-level nesting.
- Correctly laid out nestings with only the innermost operator misplaced, 100 to 3,000 levels, in parentheses in the `true` and in the `false` branch and without parentheses: 3.4 to 5.7 s per run, start-up included, no stack exhaustion, no faster growth than ffdb18c. The fix on 50 to 200 levels: 4.5 to 4.6 s in both forms.
- `--diagnostics-only RH5308` over `src/`: 1,060 files, 0 diagnostics.
- A tab RH5601 reports withholds the fix on this head and on ffdb18c alike (SHARED-FIX-015), so the wider construct adds no withheld case there.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Analyzer: skip a nested conditional (`GetOuterConditional != null`) | parents through parentheses to the first other node; the condition excluded | the descent from the outermost one (`GetNestedConditional` on each branch) | exact inverses, so each conditional is checked once, by itself or from its outermost | holds |
| Analyzer: column of a nested conditional (`nested == branch`) | whether the branch is the conditional itself, without parentheses | `ConditionalExpressionContributor.ProcessConditional`/`AlignConditionalChain`, which read the direct parent and the direct branch | same boundary: any pair of parentheses starts a stair of its own | holds |
| Analyzer: one line is not reported (`IsSingleLine`) | the outermost conditional only | RH5308-001 | as stated | holds |
| Code fix: format target and precheck (`GetFormatTarget`, `FindUnsupportedSyntax`) | the outermost conditional, for both | the node `FormatAroundPartsAsync` receives | same node (FC-043) | holds |
| Code fix: parts (`GetParts`) | condition and branches of each conditional the analyzer descends into | the analyzer's descent | same owner | holds |
| Formatter: `HasNestedConditional`, `BreakNestedConditional` | branch through parentheses | the former private helper | same decision; output identical to ffdb18c | holds |

The deleted guard `IsParenthesizedBranchInJoinedConstruct` protected only a target that was itself a branch in parentheses, which can no longer occur.

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What a nested conditional is (FMT-BREAK-018) | `SyntaxNodeUtilities.GetNestedConditional` and its inverse `GetOuterConditional` | one owner. `BreakNestedConditional` walks the parentheses only to rebuild them |
| Which conditional continues the stair around it (FMT-INDENT-020) | `ConditionalExpressionContributor`; the analyzer's `FindFirstMisalignmentInBranch` | another decision, held by the analyzer and the formatter before the run too; parity shown by the runs above |
| Chain of a cognitive-complexity score | `CognitiveComplexityWalker.VisitConditionalChain` | another policy, `false` branch only; unchanged |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ParenthesizedBranchTests`, spec examples of RH5308-001 to -005 and the search order | diagnostics and exact fix output | another operator marked, another text, a second Fix All pass | `Verify`, `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF | adequate |
| `…ThatIsAPieceOfABranchIsNotReported`, `ConditionalInParenthesesInTheConditionStaysOnItsLine` | only parentheses are looked through; the condition is excluded | a diagnostic on the piece or the condition | `Verify`, exact fix output | adequate |
| `FixKeepsTheTriviaInTheGapsOfTheParentheses` | comments and directives stay at their place | dropped or moved trivia | exact text, 13 rows, LF and CRLF | adequate |
| `ConditionalInParenthesesIsReportedAndFixedInAMember` | works for each parent | a parent without report or with another layout | exact text, 11 parents | adequate |
| `ShapeTheFormatterRefuses…`, `TriviaBehindAnOperator…`, `SpecExampleCommentBehindAnOuterOperator…`, and the other side `CommentTheFormatterAcceptsOrRefusesOutside…` | withheld exactly when the outermost conditional holds a refused shape | a fix offered, or none on the other side | `VerifyNoCodeFixIsOffered`; exact text; both sides of the boundary (FC-003) | adequate |
| `JoinedConstructTests`, `LoneOperatorTests`, `AnalyzerTests`, changed ones | the replaced outcome of a header, a tuple, and a declaration | another diagnostic set or text | exact text of the fix of the named operator; Fix All scenarios | adequate. The dropped `AssertFormattingChangesNothing` of the header and tuple example is right: the formatter also puts each header part and tuple element on its own line, code the fix leaves alone (SHARED-FIX-006) |
| `FormatterTests`, two new ones | formatter output is analyzer-clean | a diagnostic on it, or an unstable text | `VerifyFormatter` | adequate |
| `ConditionalInManyPairsOfParenthesesIsCheckedInLinearTime` and the unchanged nesting test | linear cost | quadratic growth between 100 and 800 | `LinearCostVerifier`; the call count is asserted, parsing is outside the measured time | adequate |
| `SyntaxNodeUtilitiesTests`, five new ones | the two lookups and their inverse, one level up | a wrong node | `Assert.AreSame`/`IsNull`; `GoesOneLevelUp` fails for a version that returns the outermost conditional | adequate |

Visible output (check 10): the expected values follow answers 1A, 2A, and C, rows 2 and 3 of *Decisions taken* (answered pattern 2A, listed in changes 5 and 6 of the change doc), or RH5308-004, which demands the formatter's unchanged output. None is undecided.

## Failure classes dismissed

Traced or run and holding: FC-001, FC-002, FC-003, FC-004, FC-005, FC-007, FC-008, FC-009, FC-010, FC-012, FC-013, FC-015, FC-016, FC-017, FC-019, FC-020, FC-021, FC-022, FC-026, FC-027, FC-028, FC-030, FC-031, FC-032, FC-034, FC-043, FC-046.

- FC-006, FC-023, FC-024, FC-025, FC-029, FC-036, FC-018, FC-045 — the fix changes only trivia; it reads no name, type, or member kind.
- FC-011 — the new loops move strictly up or down the tree.
- FC-014 — the formatter already owns the layout (FMT-BREAK-018, FMT-INDENT-020).
- FC-033 — no reproduction; the shapes of the issue are tested literally.
- FC-035 — expected values come from the spec and the unchanged formatter; the output was also reproduced here.
- FC-037 — no text-only claim.
- FC-038, FC-039, FC-041, FC-042 — no shape is declared and the precheck is unchanged. FC-040 is retired.
- FC-044 — both lookups read syntax only and model no computed result.

Matrices: *Trivia in a gap* and *Parents of the handled node* are covered by the tests and the runs above; *What stands in front of an anchor token* by the anchor fixture; *Cost on the analyzer path* by the cost tests and the 3,000-level run. *Tab width*: a tab in a comment in front of the inner condition counts as one column in the rule and in the formatter; any other tab withholds the fix.

## Architecture findings

_None._ The skeptic's finding is resolved: the decision has one owner in `Reihitsu.Core`.

## Hints

_None._

## Follow-up candidates

_None._
