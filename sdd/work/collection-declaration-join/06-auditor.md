Role: auditor
Commit: 8f72f82ebcbda783e416964d584c70d14b075767
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue's *Affected* section names a suspected cause. I did not use it. I worked from the handovers, FMT-BREAK-022 and FMT-BREAK-056, the diff, and the code.

## Scope

- Full audit of HEAD `8f72f82` against `origin/main` `c4d23ac92181867f408539c450aeeda5d369ffe9`. The checkout is the head SHA. `git fetch` gives the same `origin/main`, and it is an ancestor of HEAD (`git merge-base --is-ancestor`).
- The diff matches the handovers:
  - production: `ContinuationJoinRewriter.cs` and `LineBreakInitializerRewriter.cs`
  - tests: the new `JoinedDeclarationInsideWrappedConstructTests.cs`, the changed `DeclarationTypeNameJoinTests.DeclarationPatternsInsideOtherPatternsJoinTheirDesignation`, and three RH5305 tests
  - the run's own `sdd/work/` handovers
- `scripts/lane-check.sh bug-fix`: `LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` (`IsJoinedGap`, new `StandsInConstructJudgedAsWritten`); `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs` (new `IsJudgedAsWritten`); `src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs:40` | FC-015 | – | PR-introduced | **The guard copies the set of constructs another rewriter judges, to protect an ordering that no longer does anything.**<br><br>**What the fix does.** It keeps the early head-join run and adds an ancestor walk. The walk reads a second statement of the FMT-BREAK-022 construct set (`IsJudgedAsWritten`). The first statement is the dispatch of `LineBreakInitializerRewriter`: `VisitCollectionExpression`, `VisitListPattern`, `VisitRecursivePattern`, `VisitParenthesizedPattern`, and the complex branch of `VisitInitializerExpression`. Now `ContinuationJoinRewriter` decides by which constructs another rewriter judges. No test ties the two statements together. If a construct is added to FMT-BREAK-022 with a visit override but no `IsJudgedAsWritten` entry, this issue's bug comes back for that construct, and no test fails.<br><br>**The early run does nothing that can be observed.** In a scratch worktree (now removed), I forced every head gap into the second run (`isEarlyHeadGap` always `false`, so the first run joins nothing):<br>- `scripts/test.sh --configuration Debug --project formatter`: Passed 8917, Failed 0.<br>- `--project analyzer`: Passed 13934, Failed 0.<br>- Formatter output on two fixtures was byte-identical to HEAD under LF and under CRLF. The fixtures hold about 45 head-join shapes: the run's six constructs and their parents; auto-properties with accessor lists; split fields; event, delegate, operator, conversion, and indexer heads; `var⏎d = new D { … }` and `D⏎d2 = new() { … }`; pattern chains; out arguments in a list and in a conditional; `foreach`, `catch`, `for`, `using`, query, local function, lambda block, switch arm, and conditional.<br>- I checked the probe both ways: with every head join disabled, 25 tests fail and the output changes.<br><br>**Why.** Six rewriters run between the two runs: `LineBreakBlockRewriter`, `TernaryLineBreakRewriter(true)`, `LineBreakContainedBlockRewriter`, `LineBreakAssignmentRewriter`, `DeclarationSemicolonLineBreakRewriter`, and `AttachedPartLineStartRewriter`. None of them reads a line break in a head gap. Only `LineBreakInitializerRewriter`'s `SpansMultipleLines` reads one, and that is the defect the issue reports.<br><br>**The walk's stop at a statement has no observable effect.** A head gap under a statement gives the same output whichever run joins it, so no test can pin that condition. | Join the head gaps in the one run behind `LineBreakInitializerRewriter`. Delete the first `ContinuationJoinRewriter` from `LineBreakPhase.CreateRewriters`, along with the `joinsDeclarationHeads` parameter and field, `StandsInConstructJudgedAsWritten`, and `IsJudgedAsWritten`, and restate the class remarks. This deletes code and leaves one statement of the construct set. The owner re-derives it. The evidence above shows it passes the formatter and analyzer projects and changes no output in the corpus. |
| 2 | low | `ContinuationJoinRewriter.cs` class remarks, second `<para>` ("The first run joins only the gaps of a declaration's head … so the constructs around a joined head — a pattern chain that holds a declaration pattern, a property's accessor list — are laid out as when the head is written on one line") | FC-031 | – | PR-introduced | **The stated reasons for the early run do not hold.** Both constructs it names are laid out after the second run:<br>- `PropertyLayoutLineBreakRewriter` is at position 11 and `BinaryOperatorLineBreakRewriter` at position 16 in `LineBreakPhase.CreateRewriters`. The second `ContinuationJoinRewriter` is at position 8.<br>- The probe in #1 gives the same output with no early run, including `SpecExampleAutoPropertyAndSplitFieldsFollowTheJoinedHead`, `AutoPropertyWithAccessorsOnTheirOwnLinesIsLaidOutOnOneLineInOnePass`, and `var c` of the changed test.<br><br>The diff rewrote this sentence ("a pattern" became "a pattern chain"), so the inaccurate reason is the diff's own text. | #1 closes this. If the two runs stay, state only what the early run actually does, or nothing. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A head gap (FMT-BREAK-056/057) is left to the second run | Ancestors of the token behind the gap, from `token.Parent` up to the first `StatementSyntax` (exclusive), tested against `IsJudgedAsWritten` | `LayOutDelimitedList` → `SpansMultipleLines(open, close)` (collection expression, list pattern, property and positional pattern clause, complex element initializer); `VisitParenthesizedPattern` → `SpansMultipleLines(open, close)` | **Agree.** For a head gap, the token lies under one of the six nodes exactly when the gap lies between that node's delimiters. The only part of such a node outside its delimiters is a list pattern's designation, and FMT-BREAK-056 excludes that gap.<br><br>**Statement boundary.** A statement inside a construct stands in a lambda or anonymous-method block. `LineBreakBlockRewriter` spreads that block before the initializer rewriter runs, so the construct spans lines either way (fixture `[() => { int⏎e = 1; }]`). | Holds; the decision itself is redundant (#1) |
| Brace of a property pattern or parenthesis of a parenthesized pattern keeps its own line (`IsPattern` and `not` joins via `PatternLineStartUtilities.StartsOwnLine`) | Unchanged; reads the pattern after the initializer rewriter has laid it out | `VisitRecursivePattern` and `VisitParenthesizedPattern` placement, the `case` exception included | Checked by format and second pass, LF and CRLF, in these positions:<br>- behind `is` (test row 16)<br>- behind `is not P` (fixture)<br>- as the right operand of `or` (fixture)<br>- in a `when` clause (fixture)<br>- `case P {`, `case not P {`, `case (` (fixture)<br><br>Each output matches FMT-BREAK-022. | Holds |
| A head gap is not joined across a comment, directive, or disabled text | Unchanged `WouldJoinAcrossUnjoinableTrivia`, the same in both runs | FMT-BREAK-001 | `/* */`, `//`, and `#pragma` in the gap inside a collection expression are tested | Holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which constructs FMT-BREAK-022 judges on the line breaks inside them | Two statements: `LineBreakInitializerRewriter` visit dispatch (`VisitCollectionExpression`, `VisitListPattern`, `VisitRecursivePattern`, `VisitParenthesizedPattern`, the complex branch of `VisitInitializerExpression`), and the new `LineBreakInitializerRewriter.IsJudgedAsWritten`, read by `ContinuationJoinRewriter.StandsInConstructJudgedAsWritten` | Two statements of one set, one of them read by another component → #1 |
| Related sets that belong to other policies, not copies | `BinaryOperatorLineBreakRewriter.cs:91-92` (FMT-BREAK-017 multi-line operand); `PatternLineStartUtilities.cs:53-56` (own-line brace and parenthesis subset); `LineBreakAssignmentRewriter.cs:75,151,183,208` (FMT-BREAK-016 delimiter on the `=` line) | Not changed; separate decisions |
| The declaration-head gaps | `JoinedGapUtilities.GetGap` only; joined only by `ContinuationJoinRewriter` | One owner |
| "Spans several lines" | `LineBreakTriviaUtilities.SpansMultipleLines` | Unchanged, one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `JoinedDeclarationInsideWrappedConstructTests`: 21 failing-before tests (rows 1–24 of `01-skeptic.md`) | The construct gets one element per line, the head joined inside its element | Any byte of the output differs, including a one-line construct, under LF or CRLF, or a second pass changes it | `AssertRuleResult`: exact text, LF and CRLF, second pass, phase stability | Adequate. Expected values were derived from sibling joins before the change, not from patched code (FC-035) |
| `CollectionExpressionBehindAJoinedDeclarationHeadOrNextToAJoinedArgumentStaysOnOneLine`, `DeclarationPatternBehindAPropertyPatternOnOneLineInAPatternChainStaysOnOneLine` | Outside a construct, the joined break does not wrap anything (FC-003 other side) | The collection or chain wraps | `AssertRuleResult` | Adequate |
| `CommentBehind…`, `DirectiveBehind…` | Trivia in the gap keeps its line break, and the construct wraps | The comment or directive moves, or the break is joined | `AssertRuleResult` | Adequate |
| `FormatNodeLaysOutACollectionExpressionWrappedOnlyInADeclarationOneElementPerLine` | A node-level entry gives the same layout (FC-028) | Exact output differs, LF or CRLF | Hand-written `FormatNode`, one pass | Adequate for parity. The same shape's idempotency is covered by whole-document tests |
| `DeclarationTypeNameJoinTests.DeclarationPatternsInsideOtherPatternsJoinTheirDesignation` (changed) | `var a`, `var b`, and `var d` wrap their pattern; `var c` stays one line | Output differs | `AssertRuleResult` | Adequate. The new values are demanded by unchanged FMT-BREAK-022 and FMT-BREAK-056 (lead decision 3) |
| RH5305 `VerifyFixLaysOut…` (LF and CRLF `DataRow`) | The fix writes the formatter layout in one application, and the analyzer is silent after it | The fixed text differs, or one `ApplyCodeFixAsync` is not enough | `VerifyCodeFixWithEndOfLine`: framework verify plus one raw application compared exactly | Adequate |
| RH5305 `VerifyFixAllLaysOut…` | Fix All fixes two diagnostics in one iteration; the gap sits in the middle element of three | Second iteration needed, or the text differs | `Verify` with `NumberOfFixAllIterations = 1` | Adequate |
| RH5305 `VerifyFormatterLaysOut…` | Formatter output is what the analyzer accepts (FC-013) | The analyzer reports the formatter output | `VerifyFormatter` | Adequate |

## Failure classes dismissed
- **FC-001, FC-002.** The guard's span agrees with the counterpart predicate (see *Guard scope*). No requirement qualifier is missing.
- **FC-003.** Both sides of the construct condition are tested. The statement stop has no observable effect (#1), so no test can pin it.
- **FC-004, FC-005, FC-019, FC-020, FC-021.** The trivia guard is unchanged and is the same in both runs. `/* */`, `//`, and `#pragma` are tested. The `#if` cell is pinned outside constructs by `ConditionalGroupKeepsTheLineBreaks` and `ConditionalGroupWithDisabledTextKeepsTheLineBreaks`, and the guard does not depend on the construct. The `/** */` cell is a quirk that predates the run, and the lead dropped it (decision 4).
- **FC-006, FC-022 to FC-026, FC-029, FC-036, FC-018.** No token is rewritten, renamed, or re-resolved. The matrices *Both sides of a removed token*, *Tokens that touch*, and *Picking the last element* do not apply. The Fix All test still uses three elements.
- **FC-007, FC-008, FC-009, FC-030.** Covered by the RH5305 single-fix and Fix All tests. The fix formats only the collection expression.
- **FC-010, FC-011, FC-012.**
  - `AssertRuleResult` checks phase stability and a second pass.
  - My fixtures (`/tmp/aud1`, `/tmp/aud3src`) were stable on a second `scripts/format.sh` pass under LF and CRLF, and the LF and CRLF outputs were identical.
  - No loop is added.
- **FC-013.** `scripts/apply-fix.sh` for RH5305, RH5306, and RH5303 over the formatted fixtures reported `4 no-diagnostic` for each ID.
- **FC-014.** No new rule.
- **FC-016, FC-027.** All six constructs are tested. Parents outside the tests were checked by fixture, and each matched FMT-BREAK-022:
  - `is not P { … }`, `or P { … }`, a `when` clause, `case not P {`, and `case (`
  - a lambda expression body, an object-initializer member, and an array initializer in an element
  - a switch expression in an element (its arms stay as written, FMT-BREAK-008)
  - a list pattern inside an element
- **FC-028.** Covered by `FormatNode` and by `FormatNodeInDocumentAsync` through RH5305. A target inside a construct, with the construct outside the target, gives the same result whichever run joins the gap (#1).
- **FC-032, FC-035.** The implementer's results were gathered on the changed code. The expected values came from sibling-join layouts.
- **FC-033, FC-034.** Tests use the issue's own input, under both line endings.
- **FC-037.** No text-only claim.
- **FC-038 to FC-043.** No unsupported shape is declared or touched.
- **FC-044.** The guard reads only syntax ancestry; it models no computed result. The copied construct set is #1.
- **FC-017.** See *Assertion adequacy*.

## Architecture findings
**Components:** `ContinuationJoinRewriter` (its early head-join run) and `LineBreakInitializerRewriter`.

**Shared decision:** which constructs FMT-BREAK-022 judges on the line breaks inside them, and so which head gaps must still stand when that judgment is made.

**Where the rule is stated:** in two places, `IsJudgedAsWritten` and the visit dispatch of `LineBreakInitializerRewriter`. `ContinuationJoinRewriter` reads the copy so it can predict which gaps the later rewriter will count.

**Today's state:** no input fails. The copy exists only to keep the early run, and that run has no observable effect (evidence in #1).

**Structural change:** deleting the early run removes the copy, and it deletes code rather than adding it. This is within the components the run already changes.

## Hints
_None._

## Follow-up candidates
_None._
