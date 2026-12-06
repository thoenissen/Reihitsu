Role: auditor
Commit: f845d29aa3f8e18ac45def08e81475fddf063794
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, handovers 01–09, the FMT-BREAK-024 diff, the accepted change doc `sdd/changes/2026-12/accessor-list-wrapped-declaration.md`, thoenissen/Reihitsu#1830 (read with `gh api`), and the diff.

## Scope

- Head `f845d29aa3f8e18ac45def08e81475fddf063794` is checked out with a clean tree. `git ls-remote origin refs/heads/main` gives `a13a84588e56248ecf3ad935a71cdee62a841f85`, and it is an ancestor of the head.
- Full audit of `a13a845..f845d29`. The only production change is `AccessorListLayout.Apply` (+10/−6). After the implementer commit 8d5114f, no file under `src`, `tests`, `sdd/specs`, or `sdd/changes` changed. The diff matches 07-implementer and 06-test-implementer.
- `scripts/lane-check.sh behavior-change`: confirmed.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.Formatter.Test/Unit/LineBreaks/LineBreakRewriterTests.cs:795-797`, the summary of `CollapsesAutoPropertyWithJoinableWrappedSignature` (outside the diff, next to the updated `CollapsesAutoPropertyWithRefusedJoinSignatureOntoTheNameLine`) | FC-031 | – | PR-introduced | The summary says the accessor list is "collapsed, since the joined signature becomes single-line". After this change, whether the signature is single-line no longer decides the collapse. The list collapses whenever the gap in front of `{` is clean, and the test right above it shows that for a signature that stays wrapped. The stated cause is now false. This is text only: an XML doc comment in a test, with no effect on compiled behavior, diagnostics, or rule metadata. | Drop the "since …" clause, or say that the list joins the line the declaration ends on (FMT-BREAK-024). |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| An unattributed auto-accessor list collapses (FMT-BREAK-024, first sentence) | Trailing trivia of the token in front of `{` (`SyntaxTokenNavigationUtilities.GetPreviousToken`) plus leading trivia of `{`, through `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` | `LineBreakTriviaUtilities.CollapseTokenToSameLine` on `{`. It refuses on the same predicate for the same two tokens (`TokenLocator.TryGetPreviousToken`) | Same span, same boundary. The spec's "not decided" sentence names exactly this gap ("between the token in front of its opening brace and the brace"), so FC-002's qualifier became the predicate | ok |
| The list's interior is clean | `LineBreakDetection.ShouldNormalizeAccessorListBraces` → `SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective` (unchanged) | `CollapseAccessorTokensToSingleLine` and the `}` collapse, each refusing on unjoinable trivia | Unchanged, agree | ok |
| An attributed list stays on its line (second sentence) | `SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists` (unchanged) | `AttributeTargetFormattingRewriter.StandsInOneLineProperty`, the same predicate, also read by `ReihitsuFormatterHelpers.CaptureRootConstruct` | Unchanged, agree | ok |
| RH5408 eligibility | `CanJoinSignatureOntoAccessorList`: the whole signature span plus the gap | The formatter's gap-only predicate | The two differ on purpose. The formatter does more (P11), and RH5408-002 still excludes a wrapped signature. RH5408 does not report the formatter's output (`VerifyFormatterPutsTheListBehindAWrappedSignatureOnTheNameLineWithoutDiagnostic`; my sweep below) | ok |

The removed null/`None` checks of the old predicate cannot fire. A property or indexer always has a token with text in front of its accessor list, and the formatter does not run on syntax errors.

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A join cannot cross the gap in front of `{` | `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` (Core). Called directly by `AccessorListLayout.Apply` and `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList`, and through the thin wrapper `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` in `CollapseTokenToSameLine` | one owner |
| Accessor-list layout of properties and indexers | `AccessorListLayout`. `rg "_accessorListLayout.Apply"` gives two call sites, `PropertyLayoutLineBreakRewriter.VisitPropertyDeclaration` and `DeclarationBraceLineBreakRewriter.NormalizeDeclaration`. No private copy | one owner |
| Interior comment or directive in an auto list | `SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective` | one owner |
| Signature joins onto the list (RH5408 only) | `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList`. Its only consumer is now `RH5408…Analyzer.IsEligibleSimpleAutoProperty`. Its doc claims no formatter consumer | one owner. The P11 difference is stated in RH5408-002 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `WrappedDeclarationAccessorListLayoutTests`: the 23 FMT-BREAK-024 formatter cells (spec example; `//`, `/* */`, `/** */`, spanning `/* */`, `#if X`/`#else`, `#if false`, `#pragma`, type-argument and tuple comments, binary initializer, `// t` plus `= 5`, partial, record `init`, indexer cells with a binary default, `this /* c */ [`, verbatim and raw literals, explicit-interface and abstract indexers) | Exact one-pass output | Any byte differs under LF or CRLF, a second pass changes it, or a phase alone changes it | `AssertRuleResult` (exact, both endings, second pass, `PhaseStabilityCheck`) | adequate |
| The same class: attributed accessor, interior comment, and the three gap characterizations | The other side of each boundary, laid out as today | The list collapses | `AssertRuleResult` | adequate. Both sides of the gap boundary are pinned (FC-003) |
| `…FormatNodeJoinsTheExpandedListOfAPropertyBehindAnEndOfLineComment` | Detached-node output | Different text under LF or CRLF | `FormatNode`, exact, one pass | adequate. One pass is pinned. The same shape's idempotency is covered at document level |
| `…FormatNodeInDocumentAsyncJoinsTheExpandedListOfTheTargetIndexerOnly` | Only the target changes (FC-028, FC-030) | The second indexer collapses, or the target does not | `FormatNodeInDocumentAsync`, exact document text, both endings | adequate |
| `AutoAccessorListLayoutTests.AutoIndexerWithMultiLineParameterListKeepsTheListOnTheClosingBracketLine` (updated) | Input unchanged | Any change | `AssertRuleResult(input)` (exact, stable) | adequate |
| `AutoPropertyTrailingCommentTests.RefusedJoinSignatureWithTrailingCommentKeepsTheListOnTheNameLine` (updated) | Exact output | Byte difference | `AssertRuleResult` | adequate |
| `LineBreakRewriterTests.CollapsesAutoPropertyWithRefusedJoinSignatureOntoTheNameLine` (updated) | The phase collapses the list behind the kept `// key` wrap | `string> Prop{get;set;}` missing, or the comment line lost | `ExecuteLineBreakPhase` + two `Contains` checks | adequate. It replaces the vacuous `DoesNotContain` (FC-017) |
| `RH5111…VerifyCodeFixPutsTheAccessorListOfAPropertyBehindAnEndOfLineCommentOnTheNameLine` | Fix result in one pass | Different result, or a second iteration needed | `VerifyCodeFixWithEndOfLine` (LF and CRLF) | adequate |
| `RH5111…VerifyEachCodeFixPutsTheAccessorListsOfPropertiesBehindEndOfLineCommentsOnTheirNameLines` | One fix after the other and Fix All (FC-008) | Different result | `VerifyEachCodeFixWithEndOfLine` | adequate |
| `RH5408…FormatterTests.VerifyFormatterPutsTheListBehindAWrappedSignatureOnTheNameLineWithoutDiagnostic` | Input and output not reported. The formatter output is exact and stable | A diagnostic, or different output | `VerifyFormatter` (analyzer on input, output, and second pass; `AssertNoPhaseChanges`) | adequate |

## Visible output is decided (check 10)

- The new and changed expected values are the one-line list behind a wrapped declaration, covered by answer B (batch 1, `00-lead.md` and the change doc's `Decisions`), and the RH5111 result, covered by batch 2.
- The lines this change does not touch keep today's output: the `+` column follows FMT-INDENT-018, `= 5` stays at column 8 (decision 10), and directives stay at column 0. I checked the last one: `scripts/format.sh` on the `#if X` member written with one-line lists gives the test's expected text.
- The characterizations pin today's output and carry no tag. No rule page changed. Nothing is undecided.

## Measured

Fixtures are under `/tmp/au1830/` (outside the repository). Both fixture files compile.

- **Complex initializer siblings (FC-027).** Members: object-creation initializer, lambda body, collection expression, switch expression, `= 5` on the line below `}`, and a trailing `// e` behind a wrapped property. Indexers: trailing comment, declaration attribute, `[⏎` wrap, comment behind a parameter.
  - One `scripts/format.sh` pass puts every list on the declaration's last line. The initializer braces line up as in the one-line analog (`D.P`, `D.F`).
  - The second pass changes nothing.
  - The CRLF copy gives the same output after stripping `\r`, and is stable.
- **Analyzers on that output (FC-013).** `scripts/apply-fix.sh` for RH5204, RH5111, RH5408, RH5301, RH5303, RH5205, RH5113, RH5106, and RH5107: `no-diagnostic` under LF and CRLF.
- **FC-032, code fixes re-checked on the built change.** Fixes that format a whole property or indexer through the formatter (`rg FormatMemberOnLinesOfItsOwnAsync|FormatNode`):
  - RH5111: the run's tests cover it.
  - RH5408: it does not report a wrapped signature.
  - RH5401 and RH5419: expression-bodied members, with no auto list.
  - RH5113: passes its own `MoveSemicolonAsync` and does not format.
  - RH5515 (`TargetAttributePlacementCodeFixProviderBase`, identity formatter): `scripts/apply-fix.sh RH5515` on a wrapped property with an expanded list splits the attributes and keeps the list as written.
  - Result: the change doc's statement that only RH5111's result changes among the measured fixes still holds after the build.

## Failure classes dismissed

- FC-004, FC-019, FC-020, FC-021, FC-005: the change adds no join across a gap that holds trivia. It removes a condition. The gap check covers comments, `/** */`, directives, and disabled text in one predicate (FC-005). Every cell of *Trivia in a gap* for the declaration's own wraps is tested, and so are both sides of the `{` gap.
- FC-006, FC-022, FC-023, FC-025, FC-026, FC-029, FC-036, FC-018: no token is built, renamed, or re-resolved. Literals are tested (verbatim, raw), and the list carries no expression body.
- FC-007, FC-008, FC-009, FC-030: the RH5111 fix is tested for one pass and Fix All. No other fix's result changes (Measured). The target-only test covers FC-030.
- FC-010, FC-011, FC-012: `AssertRuleResult` checks the second pass and per-phase stability under both endings. The collapse predicate reads the same gap the collapse refuses on, so the decision is stable on its own output.
- FC-013, FC-014: see Guard scope and Measured. RH5408 stays narrower by P11.
- FC-015, FC-016: see Policy ownership. Both call sites go through one owner.
- FC-017, FC-033, FC-034, FC-035: see Assertion adequacy. The expected values were taken from the spec and today's output (06-test-implementer), and the tests failed before 8d5114f.
- FC-024: partial, explicit-interface, and abstract members are tested.
- FC-027: the parents are property and indexer, both dispatch sites tested. The complex-initializer siblings were measured above.
- FC-028: both node-level entry points are tested.
- FC-031: the changed comments in `AccessorListLayout` (summary, `Apply` remarks) describe the new code. Finding #1 is the one stale neighbour.
- FC-032: re-measured after the build (Measured).
- FC-037: not a text-only change.
- FC-038 to FC-043: nothing is declared unsupported. The collapse moves no comment into a new position, so it produces no FMT-UNSUP shape.
- FC-044: the guard reads trivia the tree holds and models no computed result.
- Tab-width matrix: the change computes no column.
- *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*, *Both sides of a removed token*: the change moves no declaration, modifier, or attribute list, builds no node, picks no element by position, and removes no token.

## Architecture findings

_None._

## Hints

- `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` in `Reihitsu.Core` now serves only RH5408. This is not a defect. If the RH5408 follow-up (a P11 rule gap in `00-lead.md`) widens RH5408 to the formatter's gap-only condition, the helper may become dead.

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
