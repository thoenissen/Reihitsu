Role: test implementer
Commit: d601a5b
Verdict: tests written

Written from `00-lead.md` (answers 1B, 2A, batch 2 1B/2B/3B; decisions 1–8), `02-spec-author.md`, `03-skeptic.md`, `04-spec-author.md` with its amendment, the change doc `sdd/changes/2026-12/moved-strings-and-comments.md`, and the spec diff `origin/main...HEAD`. My prompt held no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. Every expected value is derived from a spec example or from the line rule of SHARED-FIX-007 / RH3004-006, with the shift each fix states (+4 for RH7004; for RH3004, the lambda anchor column + 4 minus the source column). None comes from code. Every input and expected output compiles (`scripts/compile-fixture.sh` over all fixtures extracted from the four touched test classes: 319 fixtures, the only 2 errors belong to unchanged pre-existing tests). Every red test fails because the fix is not offered. The failure is the verifier's `Iterative code fix application` diff, with the original text left in place, or `The fix must be offered for the input.` in the cost tests. No red test fails on a compile error or a markup problem.

Files:
- `tests/Reihitsu.Analyzer.Test/Formatting/RH7004UsingDeclarationsShouldNotBeUsedAnalyzerTests.cs`: the existing tests that flip, rewritten.
- `tests/Reihitsu.Analyzer.Test/Formatting/RH7004UsingDeclarationsShouldNotBeUsedMovedStringsAndCommentsTests.cs`: new, `BatchCodeFixTestsBase`. Its Fix All scenario is the FC-008 cell.
- `tests/Reihitsu.Analyzer.Test/Formatting/RH7004UsingDeclarationsShouldNotBeUsedCodeFixCostTests.cs`: new, FC-046.
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveTests.cs`: the existing tests that flip, rewritten.
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxMovedStringsAndCommentsTests.cs`: new, `BatchCodeFixTestsBase`. Its Fix All scenario is nested anonymous methods with a raw string literal.
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxCodeFixCostTests.cs`: new, FC-046.

Run on d601a5b, `--filter "FullyQualifiedName~RH7004|FullyQualifiedName~RH3004"`: 526 cases, 158 failed, 368 passed. Every failure is a test in the table below with `Expected now` = red. `scripts/test.sh --project architecture`: 282 passed. `EveryRequirementOfAnEnforcedSpecIsCovered` now passes, so RH7004-008 is covered.

## Tests

Unless the row says otherwise, every code-fix test runs under LF and CRLF (`DataRow`) through `VerifyCodeFixWithEndOfLine`. That helper runs the verifier (one pass, then re-analysis with no diagnostic left) and compares the raw result byte-exactly. Negative tests call `VerifyNoCodeFixIsOffered` on LF and on CRLF.

### RH7004, existing tests rewritten (each asserted "no fix" before)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RawStringOverSeveralLinesAmongTheMovedStatementsMovesWithThem` (was `NoCodeFixForARawStringOverSeveralLinesAmongTheMovedStatements`; input is now the RH7004-008 raw example) | RH7004-008 | `VerifyCodeFixWithEndOfLine` | red |
| `LaterLineOfAVerbatimStringAmongTheMovedStatementsKeepsItsColumn` (was `NoCodeFixForAVerbatimStringOverTwoLines…`; input is now the spec example) | RH7004-008 | same | red |
| `LaterLineOfAnInterpolatedVerbatimStringAmongTheMovedStatementsKeepsItsColumn` (was `NoCodeFixForAnInterpolatedVerbatimStringOverTwoLines…`) | RH7004-008 | same | red |
| `LaterLineOfACommentOverTwoLinesAmongTheMovedStatementsKeepsItsColumn` (was `NoCodeFixForACommentOverTwoLinesAmongTheMovedStatements`; spec example) | RH7004-008 | same | red |
| `LaterLineOfACommentOverTwoLinesInsideAMovedStatementKeepsItsColumnWithTheCodeBehindIt` (was `NoCodeFixForACommentOverTwoLinesInsideAMovedStatement`) | RH7004-008 | same | red |
| `LineOfAnInterpolatedVerbatimStringThatStartsAtAHoleKeepsItsColumn` (was `NoCodeFixFor…SecondLineStartsAtAHole`; spec example) | RH7004-008 | same | red |
| `LineOfAnInterpolatedVerbatimStringThatStartsAtTheClosingQuoteKeepsItsColumn` (was `…AtTheClosingQuote`) | RH7004-008 | same | red |
| `LineOfAnAtDollarInterpolatedStringThatStartsAtAHoleKeepsItsColumn` (was `NoCodeFixForAnAtDollar…`) | RH7004-008 | same | red |
| `LaterLineOfAHoleThatSpansLinesKeepsItsColumn` (was `NoCodeFixForAnInterpolatedStringWhoseHoleSpansLines`; spec example) | RH7004-008 | same | red |
| `InterpolatedRawStringWhoseContentLineStartsAtAHoleMovesWithTheStatements` (was `NoCodeFixForAnInterpolatedRawStringWhoseContentLineStartsAtAHole`) | RH7004-008 | same | red |

### RH7004, new (`…MovedStringsAndCommentsTests`)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `InterpolatedRawStringMovesWithTheStatements` (spec `$"""` example) | RH7004-008 | `VerifyCodeFixWithEndOfLine` | red |
| `EmptyContentLineOfAMovingRawStringStaysEmpty` (spec) | RH7004-008 | same | red |
| `RawStringInAHoleOfAVerbatimInterpolatedStringMovesWithItsOpeningLine` (spec; answer 1B) | RH7004-008 | same | red |
| `RawStringInAHoleOnALaterLineOfAVerbatimInterpolatedStringKeepsItsLines` (other side of the previous one: opening line `{"""` starts in the `$@"` string) | RH7004-008; FC-003 | same | red |
| `RawStringOpenedBehindTheEndOfACommentKeepsItsLines` (spec; FC-007 comment-tail member) | RH7004-008; FC-007 | same | red |
| `RawStringOpenedOnTheLaterLineOfAVerbatimStringKeepsItsLines` (skeptic `rh5202/in.cs`; FC-007 verbatim-tail member) | RH7004-008; FC-007 | same | red |
| `LaterLineOfACommentKeepsItsColumnWithTheCodeBehindTheCommentsEnd` (spec) | RH7004-008 | same | red |
| `NoCodeFixForAMovingRawStringIndentedWithTabs` (spec, RH7004-007 tab-indented raw) | RH7004-007 | `VerifyNoCodeFixIsOffered` LF+CRLF | green (must stay) |
| `TabInFrontOfTheLinesOfARawStringThatKeepsItsLinesKeepsTheFix` (other side of the tab condition) | RH7004-007; FC-003 | `VerifyCodeFixWithEndOfLine` | red |
| `TabInFrontOfTheLaterLineOfAVerbatimStringKeepsTheFix` | RH7004-007 | same | red |
| `TabInFrontOfTheLaterLineOfACommentKeepsTheFix` | RH7004-007 | same | red |
| `Utf8RawStringMovesWithTheStatements` | RH7004-008 | same | red |
| `LaterLineOfAVerbatimUtf8StringKeepsItsColumn` | RH7004-008 | same | red |
| `HoleThatSpansLinesInAMovingRawStringMovesWithIt` (`$"""` with a hole over two lines) | RH7004-008 | same | red |
| `ColumnZeroCommentLineInAHoleOfAMovingRawStringMovesWithIt` (decision 8) | SHARED-FIX-007, RH7004-008 | same | red |
| `WhitespaceOnlyLineInAHoleOfAMovingRawStringIsWrittenEmpty` (decision 6 / SHARED-FIX-007) | SHARED-FIX-007 | same | red |
| `WhitespaceOnlyLineInAHoleOfARawStringThatKeepsItsLinesStaysAsWritten` (decision 8(b)) | SHARED-FIX-007; FC-003 | same | red |
| `RawStringNestedInAHoleOfAMovingRawStringMovesWithIt` | RH7004-008; FC-027 | same | red |
| `LaterLineOfAVerbatimStringInAHoleOfAMovingRawStringKeepsItsColumn` | RH7004-008 | same | red |
| `LaterLineOfACommentInAHoleOfAMovingRawStringKeepsItsColumn` | RH7004-008 | same | red |
| `LaterLineOfADelimitedDocumentationCommentKeepsItsColumn` (`/** */`, `DocumentationMode.Parse` and `None`, LF and CRLF) | RH7004-008; FC-040 | `Verify` with a documentation-mode transform | red |
| `CommentThatStartsInColumnZeroAndSpansLinesKeepsBothLines` | RH7004-008 | `VerifyCodeFixWithEndOfLine` | red |
| `CommentOpenedBehindCodeKeepsItsLaterLine` | RH7004-008; FC-021 | same | red |
| `WhitespaceOnlyLaterLineOfAVerbatimStringKeepsItsWhitespace` (against `WhitespaceOnlyLineAmongTheMovedStatementsIsWrittenEmpty`) | RH7004-008; FC-003 | same | red |
| `WhitespaceOnlyLaterLineOfACommentKeepsItsWhitespace` | RH7004-008; FC-003 | same | red |
| `WhitespaceOnlyContentLineOfAMovingRawStringWithATabMovesWithIt` (see *Not covered*, note 1) | RH7004-008 | same | red |
| `StringsInANestedBlockAndALambdaAmongTheMovedStatementsFollowTheSameRule` | RH7004-008; FC-027 | same | red |
| `VerbatimStringWithALaterLineStartingWithHashKeepsTheFix` | RH7004-008 | same | red |
| `NoCodeFixWhenTheMovedStatementsHoldAHidingCarrier` (symbol `A` defined) | SHARED-FIX-012 | `VerifyNoCodeFixIsOffered(…, DocumentationMode.Parse, "A")` LF+CRLF | green (must stay) |
| `NoCodeFixWhenAStringAmongTheMovedStatementsHoldsALineBreakOtherThanTheDocumentsLineEnding` | SHARED-FIX-008 | `VerifyNoCodeFixIsOffered` | green (must stay) |
| `FixAllWrapsTwoUsingDeclarationsWhoseStatementsHoldStringsAndCommentsThatSpanLines` (raw lines +8, verbatim and comment later lines kept) | SHARED-FIX-002, RH7004-008; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `FixAllCorrectsEveryDiagnostic` (inherited; same scenario) | SHARED-FIX-001, SHARED-FIX-002 (base) | base | red |
| `CodeFixProvidesFixAllProvider` (inherited) | — | base | green |
| `RH7004UsingDeclarationsShouldNotBeUsedCodeFixCostTests.ApplyingTheFixGrowsLinearlyWithTheNumberOfStringsAndComments` (150 vs 1200 groups of verbatim + raw + comment, ratio ≤ 20, LF and CRLF; also asserts the exact fixed text) | FC-046 | own harness, after `RH5101…CostTests` | red |

### RH3004, existing tests rewritten (`RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveTests`, each asserted "no fix" before)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixMovesTheLinesOfAMultiLineRawStringLiteralWithTheBlock` (was `FixWithheldForABlockHoldingAMultiLineRawStringLiteral`; RH3004-007 first example) | RH3004-006, RH3004-007 | `VerifyCodeFixWithEndOfLine` | red |
| `FixMovesAWhitespaceOnlyLineOfAMultiLineRawStringLiteralWithTheBlock` (was `…WithAWhitespaceOnlyLine`; 22-space line → 38 spaces) | RH3004-006, RH3004-007 | same | red |
| `FixMovesTheLinesOfAMultiLineInterpolatedRawStringLiteralWithTheBlock` | RH3004-007 | same | red |
| `FixMovesTheLinesOfAMultiLineUtf8RawStringLiteralWithTheBlock` | RH3004-007 | same | red |
| `FixKeepsTheLaterLineOfAVerbatimStringInItsColumn` | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheLaterLinesOfAnInterpolatedVerbatimStringThatStartWithAHoleInTheirColumn` (absorbs the deleted `…WithCarriageReturnLineFeed` twin through the CRLF `DataRow`) | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheClosingQuoteLineOfAnInterpolatedVerbatimStringInItsColumn` | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheLaterLineOfAnInterpolatedVerbatimStringBehindASharedOpeningBraceLineInItsColumn` (see *Not covered*, note 2) | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheClosingQuoteLineOfAVerbatimStringInItsColumn` | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheLaterLinesOfAnInterpolatedVerbatimStringThatStartWithTextInTheirColumn` | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheLaterLinesOfInterpolatedVerbatimStringsWithHolesAndClosingQuotesThatStartLines` | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheLaterLineOfAHoleThatSpansLinesInItsColumn` | RH3004-006, RH3004-008 | same | red |
| `FixMovesAVerbatimStringThatStartsALineAndKeepsItsLaterLineInItsColumn` | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheLaterLineOfAStringBehindASharedOpeningBraceLineAndMovesTheLaterStatementIntoTheStatementColumn` (kept line does not count; later statement at col 12 < first statement col 52 → moves to col 31) | RH3004-006, RH3004-008 | same | red |
| `FixKeepsBothLinesOfADelimitedCommentThatStartsInColumnZeroAndSpansLines` | RH3004-006, RH3004-008 | same | red |
| `FixMovesTheFirstLineOfADelimitedCommentThatSpansLinesAndKeepsItsLaterLineInItsColumn` | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheLinesOfTwoDelimitedCommentsThatSpanLinesAsTheLineRuleClassifiesThem` | RH3004-006, RH3004-008 | same | red |
| `SpecExampleStringsAndCommentsThatSpanLinesWithoutAHashLineKeepTheFix` (was `FixWithheldForStringsAndCommentsThatSpanLinesWithoutAnyDirective`; now the RH3004-008 b/c example. Its old `d` part is the RH3004-007 first example, the first row) | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheLaterLineOfAnAtDollarInterpolatedStringThatStartsWithAHoleInItsColumn` | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheLaterLineOfAHoleThatSpansLinesInARegularInterpolatedStringInItsColumn` | RH3004-006, RH3004-008 | same | red |

Deleted: `FixWithheldForAnInterpolatedVerbatimStringWhoseContinuationLineStartsWithAHoleWithCarriageReturnLineFeed`, now a `DataRow` of its LF twin above.

### RH3004, new (`RH3004UseLambdaSyntaxMovedStringsAndCommentsTests`)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleRawStringLiteralAssignedToALocalMovesWithTheBlock` | RH3004-007 | `VerifyCodeFixWithEndOfLine` | red |
| `SpecExampleRawStringLiteralOpenedOnTheLaterLineOfAVerbatimStringKeepsItsLines` (FC-007 RH3004 member) | RH3004-006, RH3004-007; FC-007 | same | red |
| `SpecExampleFirstStatementBehindTheEndOfACommentOnALineOfItsOwnWithholdsTheFix` | RH3004-008 | `VerifyNoCodeFixIsOffered` LF+CRLF | green (must stay) |
| `SpecExampleCommentThatEndsOnALineOfItsOwnInFrontOfTheFirstStatementKeepsTheFix` (other side of the previous one) | RH3004-006, RH3004-008; FC-003 | `VerifyCodeFixWithEndOfLine` | red |
| `FixMovesTheBlockLeftByTheShiftAndALaterLineOfAVerbatimStringInColumnZeroDoesNotCount` (shift −17) | RH3004-006 | same | red |
| `FixMovesTheBlockSoTheClosingQuotesOfARawStringLiteralStandInTheStatementColumnWhenTheShiftWouldCrossColumnZero` (raw lines col 10 → 23, statement 40 → 53) | RH3004-006 | same | red |
| `FixWritesAWhitespaceOnlyContentLineOfARawStringLiteralThatIsShorterThanALeftShiftEmpty` | RH3004-006 | same | red |
| `FixKeepsTheLaterLineOfAVerbatimStringOpenedOnASharedOpeningBraceLineOutOfTheLeftmostLine` | RH3004-006 | same | red |
| `FixIsOfferedForATabInFrontOfTheLaterLineOfAVerbatimString` | RH3004-006 | same | red |
| `FixIsOfferedForATabInFrontOfTheLaterLineOfADelimitedComment` | RH3004-006 | same | red |
| `FixIsOfferedForATabInFrontOfTheLinesOfARawStringLiteralThatKeepsItsLines` | RH3004-006; FC-003 | same | red |
| `FixWithheldForATabInFrontOfTheLinesOfARawStringLiteralThatMoves` | RH3004-006 | `VerifyNoCodeFixIsOffered` LF+CRLF | green (must stay) |
| `FixMovesAColumnZeroCommentLineInAHoleOfARawStringLiteralWithTheLiteral` (decision 8) | SHARED-FIX-007, RH3004-006 | `VerifyCodeFixWithEndOfLine` | red |
| `FixWritesAWhitespaceOnlyLineInAHoleOfARawStringLiteralThatMovesEmpty` | SHARED-FIX-007 | same | red |
| `FixMovesARawStringLiteralInAHoleOfAVerbatimInterpolatedStringWithItsOpeningLine` | RH3004-006, RH3004-007 | same | red |
| `FixKeepsTheLinesOfARawStringLiteralOpenedBehindTheEndOfACommentThatSpansLines` (not the first statement) | RH3004-006, RH3004-007; FC-007 | same | red |
| `FixKeepsTheLaterLinesOfAnInterpolatedVerbatimStringAndOfACommentBetweenTheStatements` (the change doc's combined RH3004 example) | RH3004-006, RH3004-008 | same | red |
| `FixKeepsTheLaterLineOfADelimitedDocumentationCommentInItsColumn` (`Parse` and `None`, LF and CRLF) | RH3004-006; FC-040 | `Verify` with a documentation-mode transform | red |
| `FixAllRewritesNestedAnonymousMethodsThatHoldARawStringLiteral` (one iteration; raw lines +22) | SHARED-FIX-002, RH3004-007; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `FixAllCorrectsEveryDiagnostic` (inherited; same scenario) | SHARED-FIX-001, SHARED-FIX-002 (base) | base | red |
| `CodeFixProvidesFixAllProvider` (inherited) | — | base | green |
| `RH3004UseLambdaSyntaxCodeFixCostTests.ApplyingTheFixGrowsLinearlyWithTheNumberOfStringsAndComments` (150 vs 1200 groups, shift +18) | FC-046 | own harness | red |

## Scenarios (bug fix)

_N/A_ — behavior change.

## Not covered, and why

1. **Judgement call, open to the spec checker:** `WhitespaceOnlyContentLineOfAMovingRawStringWithATabMovesWithIt`. The literal is a raw content line of 18 spaces and a tab, with the closing quotes at 16. The test expects the fix to be offered and the line moved +4. The expected value comes from the skeptic's cell table (`03-skeptic.md`), not from a spec example. RH7004-007 says a tab "in the whitespace in front of its first character" withholds the fix, and a whitespace-only line has no character other than whitespace. Today's `HoldsTabInFrontOfMovingLine` already skips lines without text the same way. The value is not changed by the tab.
2. **Judgement call, open to the spec checker:** `FixKeepsTheLaterLineOfAnInterpolatedVerbatimStringBehindASharedOpeningBraceLineInItsColumn` (the rewritten `…BehindASharedOpeningBraceLine`). The block's closing brace shares the kept line `{name}"; Console.WriteLine(s); };`. The spec no longer withholds this, so the fix is offered. The expected output follows RH3004-006: braces on their own lines, the kept line keeps its column and the code behind the string, and `}` goes to a line of its own in the anchor column with no trailing whitespace left behind `Console.WriteLine(s);`. No spec example shows this exact shape.
3. **Tab in front of the raw closing-quote line only (skeptic cell):** a raw content line must start with the closing line's whitespace, so a tab in front of the closing quotes is also in front of every non-blank content line. That is exactly the spec's tab-indented example, `NoCodeFixForAMovingRawStringIndentedWithTabs`.
4. **`$$"""` (two dollar signs):** the test markup parser reads `$$` as a position marker, so `HoleThatSpansLinesInAMovingRawStringMovesWithIt` uses `$"""`. The dollar count does not change which lines start inside the literal or its hole. `$$` already appears in the skeptic's dispatch list as `InterpolatedStringExpressionSyntax`, the same node kind as `$"""`.
5. **Expression-body path of RH3004 (must stay):** pinned by `FixRewritesASingleReturnOfAMultiLineRawStringLiteralAsAnExpressionBody`, `FixRewritesASingleReturnOfAMultiLineVerbatimStringWithoutAHashLineAsAnExpressionBody` (and its CRLF twin), `FixRewritesASingleReturnOfAnInterpolatedVerbatimStringAsAnExpressionBodyAndKeepsItsValue`, and the `#`-line tests. All pass unchanged.
6. **RH3004 `#`-line condition and parameter-list refusal (must stay):** pinned by `FixWithheldForAStringThatHoldsALineStartingWithHash…` (several), `FixWithheldForADelimitedCommentInTheParameterListThatSpansLinesOnTheBlockBodyPath` (+ CRLF), and `FixWithheldForADelimitedCommentThatOpensBehindTheOpeningBraceAndEndsInFrontOfTheFirstStatement` (the brace-line form of the first-statement-behind-`*/` example). All pass unchanged.
7. **Must-stay cells of the shared helpers (decision 6):**
   - The ordering fixes are pinned by the tests the skeptic names (RH7102, RH7103, RH7107, RH7109 `NoCodeFixWhenAShifted…`). They are outside my filter and unchanged; the validator's default run covers them.
   - The SHARED-FIX-013 tab-in-verbatim cell (RH5102) has no existing test. I did not add one: SHARED-FIX-013 is not changed by this run, and the cell's output question is a follow-up candidate already recorded in `00-lead.md`. If the lead wants a guard against the shared helper leaking into SHARED-FIX-013, it is one `VerifyNoCodeFixIsOffered` on the skeptic's quoted `tab_verbatim.cs` input in the RH5102 tests.
   - The formatter's `KeptPartLayout` is pinned by the formatter test project, which the validator runs.
8. **RH7004 disabled text, one-line strings, column-0 comment and directive lines, blank lines with whitespace or a tab, tabs between tokens or inside strings:** pinned by existing tests that keep their assertions: `NoCodeFixForDisabledTextAmongTheMovedStatements`, `NoCodeFixForABalancedConditionalPair…`, `StringLiteralAndCommentOnOneLineKeepTheFix`, `RawStringOnOneLineKeepsTheFix`, `InterpolatedStringOnOneLineKeepsTheFix`, `ColumnZeroCommentAndDirectiveLinesAmongTheMovedStatements`, `LineOfOnlyCommentsStartingWithADelimitedCommentInColumnZeroKeepsItsColumn`, `WhitespaceOnlyLineAmongTheMovedStatementsIsWrittenEmpty`, `TabOnABlankLineAmongTheMovedStatementsKeepsTheFix`, `TabBetweenTwoTokensOfAMovedLineKeepsTheFix`, `TabInsideAStringOnAMovedLineKeepsTheFix`, and `NoCodeFixForATabInFrontOfAMovedLine`.
9. **Failure classes left out:**
   - FC-018 and FC-036: no rename.
   - FC-023 and FC-024: no identifiers or declarations are rewritten.
   - FC-025, FC-029, and FC-045: no expression bodies, key/value layout, or types are touched by the change.
   - FC-010, FC-011, FC-012, FC-028, and FC-038 to FC-043: the formatter is not changed (decision 6), and no shape is declared unsupported (batch 2, 2B and 3B).
   - FC-013: the skeptic ran every RH5/RH6 rule over the spec inputs and outputs. The only class found, RH5202, is the FC-007 class that answer 1B removed; its members are tested by exact output above.
   - FC-030: RH7004 writes text changes only. RH3004's formatted span is unchanged by this run.
   - FC-031: a source comment, which is the implementer's to fix and the auditor's to check. The skeptic notes the stale summary of `SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7004|FullyQualifiedName~RH3004"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~MovedStringsAndComments"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7004UsingDeclarationsShouldNotBeUsedCodeFixCostTests|FullyQualifiedName~RH3004UseLambdaSyntaxCodeFixCostTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None new._ The SHARED-FIX-013 tab cell and the RH3004 `#`-line question are already in `00-lead.md`.
