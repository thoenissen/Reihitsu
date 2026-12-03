Role: test implementer
Commit: 3016a27
Verdict: tests written

This is the architecture round for auditor finding 2 (`19-auditor.md`; lead decisions 12 and 15). The requirement is the restated RH5110-006 (bab79e8, `20-spec-author.md`). The prompt carried the lead's decision and no hoped-for verdict. I derived the expected values from the RH5110-006 text and examples, SHARED-FIX-007, and FMT-INDENT-017, not from that decision.

Files:
- (A) `tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.cs`
- (F) `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineFormatterTests.cs`

## Existing tests changed

- A `VerifySpecificationExampleOfDeclarationsBehindACommentOnTheirLineIsNotReported`: the text and doc comment now follow the restated example 1. `/* a` ⏎ `b */ void N` becomes `int _a; /* a` ⏎ `b */ void N`, and the test adds `L: void F<U>()` and `static int _b; /* x` ⏎ `y */ extension<T>(T[] values)`.
- A `VerifySpecificationExampleOfCommentsThatDoNotStopTheReportIsFixed`: the text now follows the restated example 2. It adds `int _a; void P<U>()`, and the fix result splits it into `int _a;` ⏎ `void P<U>()`. It passes on this head.
- A `VerifyClassBelowADirectiveIsReportedAndFixed` and `VerifyClassBelowASingleLineDocumentationCommentIsReportedAndFixed`: the doc comments now give the new reason, "the first token starts its line". The assertions are unchanged.
- I left every other RH5110-006 test unchanged. They are the leading-trivia `/* */` and `/** */` cells, one per owner kind, and branch (a) covers each of them: the token in front ends on an earlier line, or there is no such token. Their names and texts still match the restated requirement. Example 3 is unchanged.
- `rg` over the test projects finds no other test with a label before a generic local function or with code behind a multi-line comment's `*/` ahead of a declaration that has a `where`. No other test project quotes RH5110.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `VerifySpecificationExampleOfDeclarationsBehindACommentOnTheirLineIsNotReported` (example 1, updated) | RH5110-006 | `Verify(source)` | fail: 3 diagnostics (`b */ void N`, `L: void F`, `y */ extension`) |
| A `VerifyMethodBehindTheLastLineOfAMultiLineCommentInItsLeadingTriviaIsNotReported` (LF/CRLF). Branch (a), comment in the first token's own trivia; this is the earlier example-1 cell | RH5110-006 | `Verify(source)` | pass |
| A `Verify{Class,Struct,Interface,Record,Delegate,Method}BehindTheLastLineOfAMultiLineCommentOfTheFieldInFrontIsNotReported` (LF/CRLF each). Branch (a), comment in the trailing trivia of the token in front, one test per owner kind | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyUnionBehindTheLastLineOfAMultiLineCommentOfTheUsingDirectiveInFrontIsNotReported` (LF/CRLF) | RH5110-006 | `Verify(source, onConfigure)` with `UnionSupport` | fail: reported |
| A `VerifyLocalFunctionBehindTheLastLineOfAMultiLineCommentOfTheStatementInFrontIsNotReported` (LF/CRLF) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyExtensionBlockBehindTheLastLineOfAMultiLineCommentOfTheFieldInFrontIsNotReported` (LF/CRLF). Run-introduced member (a) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyExtensionBlockBehindTheLastLineOfAMultiLineCommentIsNotReportedForAClauseOneLevelDeeperThanTheLine` (LF/CRLF). The formatter's column, line start + 4 | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyLocalFunctionBehindItsLabelIsNotReported`. Branch (b) | RH5110-006 | `Verify(source)` | fail: reported at (5,28) |
| A `VerifyLocalFunctionBehindItsLabelIsNotReportedForAClauseOneLevelDeeperThanTheLine`. Branch (b), the formatter's column | RH5110-006 | `Verify(source)` | fail: reported at (6,13) |
| A `VerifyLocalFunctionBehindItsLabelBehindACaseLabelIsNotReported` (`case 1: L: void F<T>()`). Branch (b) behind a `case` label | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyLocalFunctionBehindItsLabelAndTheLastLineOfAMultiLineCommentIsNotReported` (`L: /* x` ⏎ `y */ void F`, LF/CRLF). Branches (a) and (b) together | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyMethodBehindAFieldAndABlockCommentOnItsLineIsReportedAndFixed` (LF/CRLF). Reported side: a token in front, with a comment in between; the fix follows SHARED-FIX-007 | RH5110-006, RH5110-003 | `VerifyCodeFixWithEndOfLine` | **fail on the fix result**: see *Observation* |
| A `VerifyExtensionBlockBehindAFieldAndABlockCommentOnItsLineIsReportedAndFixed` (LF/CRLF). The same cell for the run's new owner | RH5110-006, RH5110-003 | `VerifyCodeFixWithEndOfLine` | **fail on the fix result**: see *Observation* |
| A `VerifyExtensionBlockBehindAFieldOnItsLineIsReportedAndFixed` (LF/CRLF). Reported side, SHARED-FIX-007 cell for the extension block | RH5110-006, RH5110-003 | `VerifyCodeFixWithEndOfLine` | pass |
| A `VerifyMethodBehindAFieldOnTheLastLineOfAMultiLineCommentIsReported` (LF/CRLF). The direct boundary of (a): a multi-line comment ends on the line, and a token stands behind it in front of the first token | RH5110-006 | `Verify(source)`, diagnostic | pass |
| A `VerifyMethodBehindAnOpeningBraceAndABlockCommentOnItsLineIsReported` | RH5110-006 | `Verify(source)`, diagnostic | pass |
| A `VerifyLocalFunctionBehindACaseLabelIsReported`. Boundary of (b): a `case` label is not the declaration's own label | RH5110-006 | `Verify(source)`, diagnostic | pass |
| A `VerifyLocalFunctionBehindAStatementOnItsLineIsReported`. Boundary of (b): the parent is a block | RH5110-006 | `Verify(source)`, diagnostic | pass |
| A `VerifyLocalFunctionBelowItsLabelIsReportedAndFixed` (LF/CRLF). Boundary of (b): the label is on the line above, so the first token starts its line | RH5110-006, RH5110-003 | `VerifyCodeFixWithEndOfLine` | pass |
| A `VerifySpecificationExampleOfCommentsThatDoNotStopTheReportIsFixed` (example 2, updated, LF/CRLF) | RH5110-006, RH5110-003 | `Verify(source, fixed)` | pass |
| F `VerifyFormatted{ExtensionBlock,Method,Class}BehindTheLastLineOfAMultiLineCommentIsNotReported`. Closure: the formatter's layout of member (a) stays as written and is not reported | RH5110-006 | `VerifyFormatter(source)`, LF/CRLF | fail: reported at (5,9) |
| F `VerifyFormatterOutputOfALocalFunctionBehindItsLabelIsNotReported`. Closure for (b): the output has `where` one level deeper than the label's line (FMT-INDENT-017) | RH5110-006, FMT-BREAK-023 | `VerifyFormatter(input, fixed)`, LF/CRLF, second pass | fail: input reported at (5,28) |

Focused run on this head: 167 test cases across the two classes. 34 fail and 133 pass. The architecture tests pass 282 of 282.
- 30 of the failures are diagnostics that the analyzer still reports on a declaration that RH5110-006 now excludes: branch (a) on the trailing trivia of the token in front, or branch (b), the label. Each fails at its first `Verify` step. The F tests therefore have not yet exercised their formatter half, and the formatter's output for these inputs is first checked once the analyzer stops reporting.
- 4 failures are the two "field and comment in front" fix tests below.

## Observation (reported side, fix result)

This cell is on the reported side. Its input is `private int _a; /* c */ internal void Method<T>() where T : class { }`, and the same shape with `static int _b; /* c */ extension<T>(T value) where …`. The analyzer reports it, as RH5110-006 says it must. The fix result is wrong in one way: it keeps the declaration on the field's line and lays the clause and the body out from the first token's column.

```
    private int _a; /* c */ internal void Method<T>()
                                where T : class
                            {
                            }
```

RH5110-006 expects the fix's result to follow SHARED-FIX-007. That requirement's *Shared line* bullet says the changed member gets its own line and starts on the next line. So the expected result is `private int _a; /* c */` ⏎ `internal void Method<T>()` ⏎ `    where T : class`. Without the comment, the same input is fixed as expected, both in `VerifyFixGivesAMethodThatSharesItsLineWithAFieldInFrontALineOfItsOwn` and in the new extension-block test. The only difference is a `/* */` comment in the gap. I did not check whether the method case behaves the same on `main`. The extension-block case reaches users only through this run, because RH5110 did not report extension blocks before. The auditor's `gap/p3.cs` listed this shape as "holding", so that probe and these tests disagree.

## Scenarios (bug fix)
_Not a bug-fix reproduction; architecture round._

## Not covered, and why

- **The fix result for the `{` and `case 1:` members of the reported side, and for the token behind a multi-line `*/`.** The tests assert the diagnostic only. RH5110-006 says these stay reported. No spec example states the fix layout for a declaration behind an opening brace or a `case` label on one line, and writing one would copy the code's output (FC-035). SHARED-FIX-007's shared-line bullet covers two members, and the field cells test it, with and without a comment.
- **Not-reported branch (a) where there is no token in front (start of file).** `VerifyClassBehindABlockCommentOnItsLineIsNotReported` and the other top-level kind tests already pin it (coverage-first).
- **Per-kind CRLF on branch (b).** The label condition is a node-kind check and does not depend on line breaks. CRLF is covered where a line break decides the branch: every trailing multi-line test runs on LF and CRLF, and so do the F tests.
- **A union nested behind a field.** The union cell uses a using directive in front instead, so the "end of a using directive" token of the spec's wording is also covered. The token kind in front does not matter for branch (a), only the line it ends on.
- **Nested labels (`L1: L2: void F<T>()`).** The declaration is the statement of the inner labeled statement, the same node-kind check as `VerifyLocalFunctionBehindItsLabelIsNotReported`.
- **Failure classes.**
  - FC-003 (both sides): (a) against the field on the same line, the `{`, and the token behind `*/`; (b) against `case`, a statement, and the label on the line above.
  - FC-013: the F closure tests.
  - FC-015: one test per owner kind for branch (a).
  - FC-016 and *Parents of the handled node*: local function in a block, behind a statement, in a switch section, behind a `case` label, and behind a label.
  - *Trivia in a gap*: none (SHARED-FIX-007 cells); `/* */` (field-and-comment cells); multi-line `/* */` over a line break (trailing cells). A directive cannot share the first token's line, and `VerifyClassBelowADirectiveIsReportedAndFixed` covers one above. `/** */` is pinned by the extension-block and example-1 tests.
  - The rest cannot be reached: the change only suppresses a report and adds no rewrite.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"
scripts/test.sh --project architecture
```

## Follow-up candidates

- If the lead does not take the *Observation* into this run: the RH5110 fix does not give a declaration its own line when a `/* */` comment stands between it and the member in front on the same line (SHARED-FIX-007, *Shared line*). The tests are `VerifyMethodBehindAFieldAndABlockCommentOnItsLineIsReportedAndFixed` and `VerifyExtensionBlockBehindAFieldAndABlockCommentOnItsLineIsReportedAndFixed`.
