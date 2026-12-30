Role: auditor
Commit: 9927e6c2ad0de64c188a8e58f50dd2611c819b05
Verdict: findings (thoenissen/Reihitsu#2145: pass; thoenissen/Reihitsu#2144: findings)

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

State: the checkout is the head SHA, `origin/main` is 801420c215d9f53f84dea05695b2742e7ece9ce5 and is the merge base, and the diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

How it was checked: static tracing of both analyzers, both fixes, `ConstructPartsCodeFixUtilities`, the RH5101 and RH5102 fixes, and the counterparts named below; and, on the shipped code of this head, 35 fixtures outside the repository through `scripts/apply-fix.sh` (LF and CRLF) and 32 of them through `scripts/format.sh --force` twice and then `scripts/apply-fix.sh --diagnostics-only`. No unit test was re-run.

## thoenissen/Reihitsu#2145

### Scope

Head 9927e6c2, base 801420c2; full audit.

### Findings

_None._ RH5117-001 to RH5117-004 hold for every example and every input class of 03-skeptic.md. The report in a file with a syntax error, which `NoFixIsOfferedInAFileWithASyntaxError` asserts, is decided by the unchanged SHARED-FIX-011 ("the diagnostic is still reported").

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| An arm is reported | Start line of the arm against the end line of the arm in front, both without trivia | FMT-BREAK-060: a line break in front of every arm (`LineBreakInitializerRewriter.VisitSwitchExpression`) | The rule reports a subset (not behind `{` or a leading comma), as answer 1A decides; formatted output is clean, also with `/* c */` and `/** e */` between arms | holds |
| No report where no line break can stand | The switch expression and all its ancestors, language version of the tree | RH5206 and the formatter: the same `StringInterpolationUtilities.IsInsideSingleLineInterpolation` | One owner; the arm and its switch expression are always inside the same interpolations | holds |
| The fix is offered | `FindUnsupportedSyntax(switchExpression)`, and the shared base for SHARED-FIX-011, -012, -015, -017, -018 | `FormatNodeInDocumentAsync` receives the same node | Same node (FC-043) | holds |
| Which switch expression is fixed | `FindToken` at the arm's start, first enclosing arm | The analyzer's arm | An arm nested in the reported one never starts at its first token, because a governing expression stands in front of it | holds, also for `x switch {…} switch {…}` |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Interpolation that cannot hold a line break | `StringInterpolationUtilities.IsInsideSingleLineInterpolation` | one owner |
| Layout around kept parts | `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` | one owner |
| Parts of a switch expression | `RH5117…CodeFixProvider.GetParts` only; the RH5206 fix passes no parts (RH5206-003) | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 10 reporting tests of RH5117-001 and -003 | Exactly the arms behind another arm are reported, on the whole arm | A missing, extra, or shorter span; both sides of each boundary have a shape | `Verify`, LF and CRLF | adequate |
| `OnlyTheArmsOfTheActiveBranchAreReported` | The build decides | A report in the disabled branch | `VerifyWithPreprocessorSymbols`, with and without the symbol | adequate |
| The 4 tests of RH5117-002 | The boundary is C# 10 / 11 and the non-verbatim string at any depth | A report with C# 10, none with C# 11 | `Verify` with a language version | adequate |
| The fix tests of RH5117-004 with one or more places | Exact text after one application per construct, and after one Fix All | Any other text, line ending, or iteration count | `VerifyFixAllInOneIterationWithEndOfLine`, `VerifyCodeFixWithEndOfLine` (raw text compared) | adequate |
| `FixOfTheOuterSwitchExpressionLeavesTheInnerOneAsWritten`, `FixIsTheSameForEveryReportedArm` | Result of the fix at a chosen arm | Any other text | `TryApplyCodeFixAtAsync`, exact text | adequate |
| `NoFixIsOfferedForACommentOnTheLineTheFixSplits`, `CommentOnAChangedLineWithholdsTheFixWhereverItStands`, `NoFixIsOfferedForASwitchExpressionTheFormatterRefuses`, `NoFixIsOfferedInAFileWithASyntaxError` | Every marked diagnostic has no action | One action; the comments of the refused shapes stand on lines the fix leaves, so SHARED-FIX-017 does not hide the SHARED-FIX-010 guard | `VerifyNoCodeFixIsOffered`, `…OnceASyntaxErrorIsAdded` | adequate |
| The 2 formatter tests | Formatter output is analyzer-clean and stable | A diagnostic or a second-pass change | `VerifyFormatter` | adequate |
| `ASwitchExpressionWithManyArmsIsAnalyzedInLinearTime` | Linear analysis, with and without reports | A ratio above the bound | `AssertNodeAnalysisGrowsLinearlyAsync` | adequate |
| `GetFixAllScenario` | Fix All over two constructs and three diagnostics | Any other text | `BatchCodeFixTestsBase` | adequate |

### Failure classes dismissed

- FC-001, FC-002, FC-003, FC-016: guards and boundaries above.
- FC-004, FC-005, FC-019, FC-020, FC-021 (*Trivia in a gap*): a comment on a changed line withholds the fix; comment lines, `///`, `#pragma`, and `#if` with disabled text between arms, behind `{`, in front of `}`, and inside the governing expression kept their text and place in the fixtures.
- FC-006, FC-022: a raw string and a verbatim string in an arm keep their value; only whitespace moves.
- FC-007, FC-008, FC-009, FC-010, FC-012: every fixture converged in one iteration per construct, nested and neighbouring ones included; formatting is stable on the second run.
- FC-011, FC-018, FC-023, FC-024, FC-025, FC-029, FC-036, FC-044, FC-045: no loop, name, type, member kind, key/value pair, or modelled result.
- FC-013, FC-014, FC-015, FC-043: tables above.
- FC-026, FC-027: chained, nested, and same-line switch expressions, and the parents of the matrix, are pinned.
- FC-028, FC-030, FC-032: only the document-scoped entry point is used; the code around the switch expression stays; no formatter change.
- FC-038 to FC-042: no shape is declared.
- FC-046: linear analysis; the quadratic Fix All is decision 6.
- FC-017, FC-031, FC-033, FC-034, FC-035, FC-037: tests and comments read; expected values were written from the spec before the code existed; no text-only claim.

### Architecture findings

_None._

### Hints

- An arm whose wrapped line lands exactly in the statement's column keeps its code (`(var a, > 3) when a > 2` / `&& y > 3 => 2` ends with `&&` under `return`). FMT-PIPE-035 (*A line that would start in exactly that column keeps its code*) and answer 11A give this output.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2144

### Scope

Head 9927e6c2, base 801420c2; full audit.

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.OnArgumentList` (`errorVerdicts.ContainsError`), RH5118-001, `ParenthesisInAFileWithASyntaxErrorIsNotReported` | – (check 10) | – | undecided output | The new test expects that RH5118 reports nothing in a file with a syntax error anywhere, and nothing decides that value. Counterexample: with `int _broken = ;` in the class, `M(⏎1, 2⏎);` gets RH5101 on its first argument and no RH5118 on its parenthesis; the other output is a report without a fix. No question of batch 1 or 2 showed it, and the change doc does not list it. SHARED-JOIN-002 binds only a rule that chooses it: RH5105, RH5106, RH5115, and RH5116 do, while RH5101, RH5102, and RH5203, which report on the same argument list, do not; SHARED-FIX-011 states the report as the default. 02-spec-author.md names the alternative as an internal choice, and decision 5 of 00-lead.md settles it by the lead's judgment, which `squad/maintainer.md` (*Ask unless an example decides it*) rules out | The lead asks it as an output question: (A) no report, as for RH5106, or (B) reported without a fix, as for RH5101 and as RH5117 does. With A only the change doc gains the output and the decision; with B the guard, the RH5118-001 clause, the `Uses` entry, and the test change |

Class of #1, a visible output of the new rules in a file with a syntax error: the RH5118 report (fails); the RH5117 report (holds, SHARED-FIX-011); the withheld fix of both (holds, SHARED-FIX-011).

Every other requirement of RH5118 and the RH5106 texts hold for every example and every input class of 03-skeptic.md.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which parentheses | `ArgumentList` and `AttributeArgumentList` nodes | `AttachedPartLineStartRewriter.IsArgumentListCloseParenthesis`: the same two node types | Same | holds |
| The gap in front of `)` holds it | Trailing trivia of the token in front and leading trivia of `)` (`SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`) | `AttachedPartLineStartRewriter.CanJoin`: the same predicate on the same two tokens | Same; lines against line-break trivia differ only for a comment that spans lines, which both refuse | holds |
| The fix is withheld for trivia between the arguments | Leading and trailing trivia of every direct child of the list, without the trailing side of `)` | RH5101, RH5102: `LeadingAndInteriorContainsCommentOrDirective`, which also counts the trivia inside an argument | Differ on purpose (answer 10A); equal on the gaps and on the leading trivia of `(` | holds |
| The formatter refuses the list | `FindUnsupportedSyntax(argumentList)` | `FormatNodeInDocumentAsync` receives the same node | Same node | holds |
| RH5101, RH5102, and parameter-list guards | `MayLayOutList` | The removed copies: the same two calls on the same node | Unchanged | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Parts of an argument list | `ConstructPartsCodeFixUtilities.GetArgumentParts` (RH5101, RH5102, RH5118); RH5307 selects those of a bracketed list, another node type, as before | one owner |
| Guard for a comment anywhere in a list | `ConstructPartsCodeFixUtilities.MayLayOutList`, behind `MayLayOutParameterList` and `MayLayOutArgumentList` | one owner |
| Guard for a comment between the arguments | `RH5118…CodeFixProvider.GapsContainCommentOrDirective` | one owner |
| Trivia a join cannot cross | `SyntaxTriviaUtilities.ContainsUnjoinableTrivia` | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The reporting tests of RH5118-001 and -002, apart from the next row | Exactly the parentheses below the last argument are reported, for every owner, and held ones and those of other constructs are not | A missing, extra, or moved span | `Verify`, LF and CRLF | adequate |
| `ParenthesisInAFileWithASyntaxErrorIsNotReported` | No report until the error is gone | A diagnostic in the first source, none in the second | `Verify` | adequate as an assertion; its expected value is finding 1 |
| The fix tests of RH5118-003 | Exact text after each single fix and after one Fix All, for every owner, literals, nested lists, and code around the list | Any other text, line ending, or iteration count | `VerifyFixAllInOneIterationWithEndOfLine`, `VerifyCodeFixWithEndOfLine`, `TryApplyCodeFixAtAsync` | adequate |
| The withholding tests of RH5118-004 | No action for any marked diagnostic; most comments stand on lines the fix leaves, so only this guard withholds it | One action | `VerifyNoCodeFixIsOffered` | adequate |
| The offering tests of RH5118-004 | Comments and directives inside an argument keep the fix and their place | No action, or any other text | `VerifyCodeFixWithEndOfLine`, `ApplyCodeFixAsync` | adequate |
| `CommentInTheBodyOfALambdaArgumentWithholdsTheFix` (RH5101, RH5102) | The moved guard still counts the trivia inside an argument | One action | `VerifyNoCodeFixIsOffered` | adequate |
| The 2 formatter tests | Formatter output is analyzer-clean and stable | A diagnostic or a second-pass change | `VerifyFormatter` | adequate |
| The cost tests (long list, nested lists, fix of a list of lambdas with comments) | Linear growth | A ratio above the bound; the fix test also compares the text | `AssertNodeAnalysisGrowsLinearlyAsync`, `LinearCostVerifier` | adequate |
| `GetFixAllScenario` | Fix All over a call, an empty list, and an attribute | Any other text | `BatchCodeFixTestsBase` | adequate |

### Failure classes dismissed

- FC-001, FC-002, FC-003, FC-005, FC-016: guards above; both sides of each boundary are pinned.
- FC-004, FC-019, FC-020, FC-021 (*Trivia in a gap*): every gap of the list withholds the fix or keeps the parenthesis unreported; comments, `#if`, and disabled text inside an argument stayed next to the same code in the fixtures, also where the argument is formatted.
- FC-006, FC-022: raw, verbatim, and interpolated strings in and behind the list keep their value.
- FC-007, FC-008, FC-009, FC-010, FC-012: every fixture converged; nested lists, chains, and three attributes on one declaration give one result; formatting is stable on the second run.
- FC-011, FC-018, FC-023, FC-024, FC-025, FC-029, FC-036, FC-044, FC-045: no loop, name, type, member kind, key/value pair, or modelled result.
- FC-013, FC-014, FC-015, FC-043: tables above. After formatting, RH5118 reports only in the file the formatter refuses.
- FC-026, FC-027: zero to three arguments, equal arguments, and every owner are pinned.
- FC-028, FC-030, FC-032: only the document-scoped entry point is used; the code around the list stays; no formatter change.
- FC-038 to FC-042: no shape is declared (answer 12B).
- FC-046: `GapsContainCommentOrDirective` looks once at each child of the list; the cost tests pin analysis and fix.
- FC-017, FC-031, FC-033, FC-034, FC-035, FC-037: as for the other issue.

### Architecture findings

_None._ Decision 3 is carried out completely; nothing of `argument-list-parts-and-guard-copies.md` is left.

### Hints

- An inline comment of the RH5106 analyzer still says "the last argument's line" (`RH5106…Analyzer.cs:60`), next to the documentation comment the run changed to "last parameter". Pre-existing wording.

### Follow-up candidates

_None._

## Whole run

- Not yet in the diff, for the lead at publishing: the sighting decision 6 names in `squad/deferred/fix-all-uncached-construct-guard-cost.md`, and the deletion of `squad/deferred/argument-list-parts-and-guard-copies.md`.
- Scope: every changed path belongs to the two issues or to decision 3.
