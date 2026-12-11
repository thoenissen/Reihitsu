Role: test implementer
Commit: (this commit; tests and handover together, on top of cb698cc)
Verdict: tests written

Repair round 2, lead decisions 17, 18, and 21 (decision 22: no test, as directed), for `16-auditor.md` findings 1 and 2 as specified in `17-spec-author.md` (aa6a9ac). The prompt held no intended fix, suspected cause, or hoped-for verdict to ignore. Expected values come from the spec examples and requirements. The inputs of the spec examples are taken from the spec text. A script confirmed that the RH7004-008 example test is byte-identical to `/tmp/sa17/ex8/in/ws.cs` and `out/ws.cs`, with markers expanded and markup stripped. The other inputs are the fixtures under `/tmp/sa17/r7`, `/tmp/sa17/r3`, and `/tmp/aud/p3/a/rawkept.cs` and `/tmp/aud/p4/ws3004.cs`. The RH3004 shift was computed per RH3004-006: braces go to the column of `(int n)` (30), the first statement to 34, so every moving line shifts +22.

One deviation from a fixture: the auditor's `rawkept.cs` declares `var q = @"a…", r = $"""…`, which is CS0819 (implicitly typed variables cannot have several declarators). The test uses `string q = …`. The shape is otherwise unchanged.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH7004…MovedStringsAndCommentsTests.SpecExampleUsingDeclarationInAnInterpolationWithStatementsBehindItOffersNoFix` (`$"`; LF + CRLF in one method) | RH7004-007 | `VerifyNoCodeFixIsOffered` | fail: a fix is offered |
| `…UsingDeclarationInAnInterpolationOfADollarAtStringWithStatementsBehindItOffersNoFix` (`$@"`) | RH7004-007 | `VerifyNoCodeFixIsOffered` | fail: a fix is offered |
| `…UsingDeclarationInAnInterpolationOfAnAtDollarStringWithStatementsBehindItOffersNoFix` (`@$"`) | RH7004-007 | `VerifyNoCodeFixIsOffered` | fail: a fix is offered |
| `…UsingDeclarationInAnInterpolationOfARawStringWithStatementsBehindItOffersNoFix` (`$"""`, opened on its own line) | RH7004-007 | `VerifyNoCodeFixIsOffered` | fail: a fix is offered |
| `…UsingDeclarationInAnInterpolationOfARawStringOpenedOnAKeptLineWithStatementsBehindItOffersNoFix` (auditor's `$"""` on the later line of a verbatim string) | RH7004-007 | `VerifyNoCodeFixIsOffered` | fail: a fix is offered |
| `…UsingDeclarationInANestedBlockInAnInterpolationWithStatementsBehindItOffersNoFix` (declaration in an `if` block inside the lambda in the hole: "at any depth") | RH7004-007 | `VerifyNoCodeFixIsOffered` | fail: a fix is offered |
| `…SpecExampleUsingDeclarationInAnInterpolationThatMovesNothingIsFixed` (LF, CRLF): the other side, where nothing moves | RH7004-007 | `VerifyCodeFixWithEndOfLine` | pass |
| `…SpecExampleWhitespaceOnlyFirstContentLineOfAnInterpolatedRawStringMovesWithIt` (LF, CRLF): 22 spaces become 26 | RH7004-008, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fail: the line is written empty |
| `…ShortWhitespaceOnlyFirstContentLineOfAnInterpolatedRawStringMovesWithIt` (LF, CRLF): 10 spaces, below the closing quotes' 17, become 14 | RH7004-008, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fail: the line is written empty |
| `RH3004…MovedStringsAndCommentsTests.SpecExampleBlockOverSeveralLinesInAHoleOfAVerbatimInterpolatedStringWithholdsTheFix` (`$@"`, first statement on the brace line; LF + CRLF) | RH3004-008 | `VerifyNoCodeFixIsOffered` | fail: a fix is offered |
| `…SpecExampleBlockOverSeveralLinesInAHoleOfAnInterpolatedRawStringWithholdsTheFix` (`$"""`, statements on their own lines) | RH3004-008 | `VerifyNoCodeFixIsOffered` | fail: a fix is offered |
| `…BlockOverSeveralLinesInAHoleOfAnInterpolatedStringWithholdsTheFix` (`$"`, own lines) | RH3004-008 | `VerifyNoCodeFixIsOffered` | pass (withheld today by the first-statement guard; pinned under condition 3) |
| `…BlockOverSeveralLinesInAHoleOfADollarAtStringWithholdsTheFix` (`$@"`, own lines) | RH3004-008 | `VerifyNoCodeFixIsOffered` | pass (same) |
| `…BlockOverSeveralLinesInAHoleOfAnAtDollarStringWithholdsTheFix` (`@$"`, own lines) | RH3004-008 | `VerifyNoCodeFixIsOffered` | pass (same) |
| `…BlockOverSeveralLinesInAHoleOfAVerbatimInterpolatedStringWithholdsTheFixBeforeCSharp11` (`$@"`, C# 10, where RH3004-010 alone would offer the fix) | RH3004-008, RH3004-010 | `VerifyNoCodeFixIsOffered(…, LanguageVersion.CSharp10)` | pass (same) |
| `…BlockOverSeveralLinesDeeperInAHoleOfAnInterpolatedStringWithholdsTheFix` (anonymous method passed to a call in the body of a lambda in a `$"` hole) | RH3004-008 | `VerifyNoCodeFixIsOffered` | pass (same) |
| `…SpecExampleReturnOnlyBlockOverSeveralLinesInAHoleOfAnInterpolatedStringIsFixedAsAnExpressionBody` (LF, CRLF): the other side, the expression-body path | RH3004-008 | `VerifyCodeFixWithEndOfLine` | pass |
| `…FixMovesAWhitespaceOnlyFirstContentLineOfAnInterpolatedRawStringLiteralWithTheLiteral` (LF, CRLF): auditor's shape; 26 spaces become 48 | RH3004-006, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fail: the line is written empty |

Run on this head: 14 failures, every one for the expected reason. The withheld tests fail on `Assert.IsEmpty(actions)` ("No code fix may be offered"), and the whitespace tests fail on the empty first content line alone. The diff shows no other line.

## Not covered, and why
- **A raw interpolated string with two or more `$` (`$$"""`)** for RH7004-007 and RH3004-008. The Roslyn test framework's markup parser reads `$$` as a position marker, and this happens in every helper that takes markup: the test I wrote got 0 diagnostics against 2 expected, so I removed it. The `$` count only changes the string's start token. The interpolation, its hole, and the expression syntax around the moved code are the same node kinds as for `$"""`, which is covered. A test would need a markup-free helper.
- **An interpolated string the moved statements hold, whose hole spans lines, keeps the fix** (the other side of the RH7004-007 "only a string that holds the declaration" qualifier). Already pinned by `RH7004UsingDeclarationsShouldNotBeUsedAnalyzerTests.LaterLineOfAHoleThatSpansLinesKeepsItsColumn` and `InterpolatedRawStringWhoseContentLineStartsAtAHoleMovesWithTheStatements`, and by the moved-strings class's `HoleThatSpansLinesInAMovingRawStringMovesWithIt`.
- **RH3004 *Around* other side** (a string the block holds, its hole spanning lines): pinned by `RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveTests.FixKeepsTheLaterLineOfAHoleThatSpansLinesInItsColumn` and `RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveMoreTests.FixKeepsTheLaterLineOfAHoleThatSpansLinesInARegularInterpolatedStringInItsColumn`.
- **A one-line block in a hole keeps the fix** (RH3004-008 *Around*, RH3004-010): pinned by `RH3004UseLambdaSyntaxAnalyzerTests.BlockBodyInsideANonVerbatimInterpolationIsFixedFromCSharp11` and `BlockBodyInsideAVerbatimInterpolationIsFixedBeforeCSharp11`.
- **A later whitespace-only content line of `$"""`, after text or a hole**: pinned by `WhitespaceOnlyLineInAHoleOfAMovingRawStringIsWrittenEmpty` and by the round-1 tab test. Plain `"""` is pinned by `WhitespaceOnlyContentLineOfAMovingRawStringWithATabMovesWithIt`.
- **The `#` line in a hole** (decision 19/22): no compiling input exists (CS1056), and the lead decided against a test.
- **Existing tests whose asserted output the spec diff changes**: I searched for `RH3004:delegate|}` in a line with `$"`/`$@"`/`@$"` or a hole call, and for lambdas in holes, across `tests/`. The only hits outside the new tests are one-line blocks (RH3004-010 tests, unchanged) and other rules (RH5004, RH5014). No existing RH7004 test puts the declaration in a hole. So no existing test changes.
- **Fix All and convergence**: unchanged by a withheld class. The whitespace tests use `VerifyCodeFixWithEndOfLine`, which iterates the fix, and each class's `GetFixAllScenario` stays as it is.
- **Comment or directive in a gap, renames, formatter cells**: these failure classes are not reached. The change withholds a fix by its ancestors and decides one predicate on a raw literal's content line. It joins no tokens and renames nothing, and the formatter is not changed.
- **Line limit (RH2111)**: the RH7004 moved-strings class is now 1970 lines and the RH3004 class 1434.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3004UseLambdaSyntaxMovedStringsAndCommentsTests|FullyQualifiedName~RH7004UsingDeclarationsShouldNotBeUsedMovedStringsAndCommentsTests"
scripts/test.sh --project architecture
```
Results on this head: 116 passed and 14 failed (analyzer filter; the 14 are listed above as `fail`), and 282 passed (architecture).

## Follow-up candidates
_None._
