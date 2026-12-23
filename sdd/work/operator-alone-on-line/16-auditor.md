Role: auditor
Commit: 6be0283bd065e3b47c55864dd783c03ebd5e18e5
Verdict: findings

No prompt or handover text named an intended fix or a hoped-for verdict.

## Scope

Head `6be0283bd065e3b47c55864dd783c03ebd5e18e5`, base `origin/main` `dedcf3135b256798707d15ddecea0a54cc586388` (`git ls-remote` agrees; it is the merge base). Full audit of `git diff origin/main`. Clean checkout; the diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: confirmed.

The issue's requirements are addressed: both inputs are reported and fixed, each has a regression test, and the join leaves no blank line. The changes carry the maintainer's answers 1 to 4 and nothing else.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Analyzer/Rules/Layout/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.cs`, `GetMisalignment`, `branch.GetLocation().GetLineSpan()` | FC-046, matrix *Cost on the analyzer path*, axis nesting depth | – | PR-introduced | The check needs only the line the branch starts on, but `GetLocation()` computes the branch's whole span, and its end is found by walking down to the branch's last token. In a chain `a ? 1 : a ? 1 : …` each `:` walks the rest of the chain, so the cost grows with the square of the depth; `main` grows linearly. Figures below | Read the start only, as `previousToken` reads one token: the branch's first token, or `SpanStart` |

Finding 1, input: a correctly laid out stair of depth N, `return a`, then per level `? 1` and `: a` on their own lines, each level four columns deeper. A misplaced operator ends the walk, so only such a stair reaches the deep end. Time of `FindFirstMisalignment`, Release assemblies, warm, best of 400 or more runs:

| Depth | Source size | `main` | Head |
|---|---|---|---|
| 200 | 0.17 MB | 0.10 ms | 0.12 ms |
| 400 | 0.66 MB | 0.15 ms | 0.32 ms |
| 800 | 2.6 MB | 0.44 ms | 0.93 ms |
| 1,600 | 10.3 MB | 0.65 ms | 3.41 ms |
| 3,200 | 41 MB | 1.47 ms | 12.48 ms |

From 200 to 1,600, eight times the depth costs 28 times as much on the head and 6 times as much on `main`; the repository's cost tests accept 20.

How much it matters: little. The stair's indentation makes the source itself grow with the square of the depth, so the cost stays in proportion to the file size and far below the time to parse it (33 ms at 1,600). There is no time-out, no wrong output, and no deeper recursion than on `main`. It is a finding because the matrix's condition is that the cost grows along the axis no faster than in the replaced code and never quadratically.

Reading the start alone is linear. The same walk over every `false` branch at depth 3,200: `Span` 9.5 ms, `GetFirstToken()` 0.16 ms, `SpanStart` 0.02 ms.

Members of the class:

- Fails: a conditional as the `false` branch, nested.
- Holds: a conditional as the `true` branch, nested (its last token is one level down); a branch in parentheses, which is an outermost conditional of its own; a branch that is a lambda whose body is a conditional, where `IsSingleLine` already takes the span of each conditional on `main`, so the growth is unchanged; a long chain in a branch, walked once.
- RH5302: `Right.Span` and `Left.Span` are read as on `main`; no new walk.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5302: the right operand is not on the operator's line | start line of the operator against start line of `Right.Span`, all trivia between | `BinaryOperatorLineBreakRewriter.NormalizeBinaryOperatorPosition`: a line break in the operator's trailing trivia | Differ only for a comment that spans lines and has no line break behind it; the precheck refuses that shape (FMT-UNSUP-011), and RH5302-006 asks for the report without a fix | ok |
| RH5302: operator outside its column | operator below the left operand's end, start column of its line, comment included | FMT-INDENT-018 | Same condition as on `main`; the nested conditions merged into one report the same inputs plus the lone operator | ok |
| RH5308: the branch is not on the operator's line | start line of the operator against start line of the branch | `TernaryLineBreakRewriter.NormalizeQuestionTokenPosition` and `NormalizeColonTokenPosition`: a line break in the operator's trailing trivia | As for RH5302, with FMT-UNSUP-008 | ok |
| RH5308: only conditionals over several lines | `IsSingleLine`, unchanged | FMT-BREAK-018 | A lone operator always spans lines | ok |

Constructed: one file with 24 lone operators or conditionals with one — right operands and branches that are lambdas with and without attributes, `delegate`, queries, switch expressions, `is` patterns, chains, `throw`, `ref`, arrays; in interpolation holes, raw ones included, `when` clauses, a `for` header, a constructor initializer. `format.sh`: stable on the second pass, and neither rule reports the output. The same for lines over 150 characters that the wrap by width breaks. `apply-fix.sh` over it and over three files with trailing spaces, raw and verbatim strings, tuples, `for` headers with several lone parts, and trivia in front of the operator: every offered fix converges under LF and CRLF, apart from the case the lead already registered (a comment that spans lines directly in front of the operator).

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A `&&` or `||` has its operand on its line | report: `RH5302…Analyzer.CheckBinaryExpression`; layout: `BinaryOperatorLineBreakRewriter` | one per surface, ok |
| A `?` or `:` has its branch on its line | report: `RH5308…Analyzer.GetMisalignment`; layout: `TernaryLineBreakRewriter` | one per surface, ok |
| Column of a line a comment starts | `CommentPositionUtilities.GetLineStartColumn`, used by both | one owner, ok |
| Trivia behind the operator refuses the fix | `PrecheckPhase`, asked through `FindUnsupportedSyntax` | one owner, unchanged |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExample…IsReported`, `…IsNotReported` (both rules) | exact set and positions of diagnostics, both sides of the boundary | a missing or an extra report | `Verify`, LF and CRLF | adequate |
| `FixJoins…`, `SpecExampleFix…`, `LoneOperatorOutsideItsColumnIsReportedOnce`, `TabInFrontOfABranchOnOneLine…` | report and exact fix text | any other text, a second report | `VerifyCodeFixWithEndOfLine` | adequate |
| `…OnOneLineInAForHeaderAndInATuple` (both rules) | one-line result, single and Fix All | another layout, a second Fix All pass | `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| `TriviaBehindALoneOperatorWithholdsTheFix`, `SpecExampleCommentBehind…`, `LoneOperatorOfABranchInParentheses…`, `TabInFrontOfABranchThatSpansLines…` | reported, no fix offered | no report, or an offered fix | `VerifyNoCodeFixIsOffered` | adequate |
| Fix All scenarios | overlapping and sibling constructs, exact text | one left unfixed | `GetFixAllScenario` | adequate |
| `VerifyFormatterJoins…`, `Verify…ThatSpansLines…IsNotReported` | formatter output is analyzer-clean | a report on the output, a changed clean input | `VerifyFormatter` | adequate |
| `LoneOperatorIsJoinedAcrossTheBlankLineBehindIt` | exact formatter output | a blank line or a break kept | `AssertRuleResult` | adequate |

Every added expected value is decided: the report, the join, the `for` header, and both comment cases by answers 1 to 3; the tuple by FMT-BREAK-100; the one-line switch expression and initializer branches by RH5308-004; the missing fixes by RH5302-005, RH5308-005, RH5308-007, and SHARED-FIX-013; the blank line above a comment line by FMT-BLANK-011; the rule-page texts by answer 4.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-015, FC-016: tables above; both sides of each boundary are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021: the gap the fix joins holds whitespace only, everything else is refused by the precheck; 12 trivia rows per rule and operator.
- FC-006, FC-018, FC-023, FC-024, FC-025, FC-036, FC-045: nothing is bound, renamed, retyped, or replaced; only whitespace moves.
- FC-007, FC-008, FC-009, FC-030: fixes unchanged; convergence and Fix All observed on the new inputs.
- FC-010, FC-011, FC-012, FC-014, FC-028, FC-038 to FC-043: no formatter phase, precheck, or entry point changes.
- FC-013: formatter output is clean for both rules, as constructed above.
- FC-017: table above.
- FC-022: raw and verbatim strings behind a lone operator are reported and joined with their content intact.
- FC-026: the fix finds the operator by position; chains of equal operators are tested.
- FC-027: parents, nesting, and multi-line operands are tested or constructed.
- FC-029: no paired layout.
- FC-031: the changed summaries describe the new conditions.
- FC-032: only Markdown changed since the cleaner's last build and tests.
- FC-033, FC-034: both inputs of the issue are tested literally, with report and fix text.
- FC-035: expected values come from the specs and answers (handovers 04 and 13).
- FC-037: no comment-only claim is made.
- FC-044: both checks read positions from the tree; nothing is modelled.
- FC-046 for RH5302: no new walk.

## Architecture findings

_None._

## Hints

- Pre-existing, no part of the run: `CheckBinaryExpression` of RH5302 reads `Left.Span` per operator, and the start of a left operand is found by walking down the chain, so a long `&&` chain costs time quadratic in its length: 4.3 ms for that read alone at 2,000 operators. The changed condition adds nothing to it. No structural cause.

## Follow-up candidates

_None._

## How the measurement was made

`origin/main` was built with `scripts/build.sh` in a throwaway worktree under `/tmp`, since removed, and that build is in the timing log together with one call that failed on its argument. A console program outside the repository called `FindFirstMisalignment` of both Release assemblies through reflection. No test was rerun; no finding turned on one.
