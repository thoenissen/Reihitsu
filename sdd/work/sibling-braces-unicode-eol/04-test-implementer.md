Role: test implementer
Commit: 4fa5c84
Verdict: tests written

Lane: tests. Every new test passes on the unchanged production code, as the lane requires. The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore.

## Tests

Analyzer tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5025OpeningBraceMustNotBePrecededByBlankLineAnalyzerTests.cs`, with a new `Constants` region that holds the two RH5025-008 spec examples and their fixed forms. The formatter parity test is in `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5025OpeningBraceMustNotBePrecededByBlankLineFormatterTests.cs`. The line-ending tests are in `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterLineEndingTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyBlankLinesAboveLaterListElementsAreReportedAndFixed` (spec example 1: 5 shapes, Fix All over 5 diagnostics) | RH5025-004, RH5025-008 | `Verify(source, fixed)` | pass |
| `VerifyBlankLinesAboveLaterListElementsAreReportedAndFixedWithCarriageReturnLineFeed` | RH5025-004, RH5025-008 | `Verify` with CRLF | pass |
| `VerifyBlankLinesAboveFirstListElementsAreReportedAndFixed` (spec example 2: first elements; FC-003 boundary) | RH5025-004, RH5025-008 | `Verify(source, fixed)` | pass |
| `VerifyBlankLinesAboveFirstListElementsAreReportedAndFixedWithCarriageReturnLineFeed` | RH5025-004, RH5025-008 | `Verify` with CRLF | pass |
| `VerifyBlankLineAboveLaterDictionaryInitializerElementIsReported` (3 elements) | RH5025-008 | `Verify(source)` | pass |
| `VerifyBlankLineAboveLaterMultiDimensionalArrayElementIsReported` (3 elements) | RH5025-008 | `Verify(source)` | pass |
| `VerifyBlankLineAboveLaterElementOfNestedMultiDimensionalArrayIsReported` (FC-027, nesting) | RH5025-008 | `Verify(source)` | pass |
| `VerifyBlankLineAboveLaterSwitchExpressionArmIsReported` | RH5025-008 | `Verify(source)` | pass |
| `VerifyBlankLineAboveLaterListPatternSubpatternIsReported` (3 subpatterns) | RH5025-008 | `Verify(source)` | pass |
| `VerifyBlankLineAboveLaterPositionalPatternSubpatternIsReported` (3 subpatterns) | RH5025-008 | `Verify(source)` | pass |
| `VerifyBlankLineAboveInitializerThatContinuesListElementIsReported` (the RH5025-008 boundary: `new[]`, blank, `{ 1 }`) | RH5025-001, RH5025-008 | `Verify(source)` | pass |
| `VerifyRunOfBlankLinesBelowMultiLineElementAboveNextElementIsDeletedInOneApplication` (FC-027 multi-line form; one-pass convergence) | RH5025-004, RH5025-008 | `Verify` with 1 iteration | pass |
| `VerifyBlankLineBelowElementWithEndOfLineCommentIsReportedAndFixed` (FC-021) | RH5025-004, RH5025-008 | `Verify(source, fixed)` | pass |
| `VerifyBlankLineBelowElementWithDelimitedCommentIsReportedAndFixed` (FC-019/FC-021) | RH5025-004, RH5025-008 | `Verify(source, fixed)` | pass |
| `VerifyBlankLineBelowConditionalDirectiveAboveElementIsReportedAndFixed` (`#if !NEVER` … `#endif`, FC-020; the non-region side of RH5025-007) | RH5025-004, RH5025-007, RH5025-008 | `Verify(source, fixed)` | pass |
| `VerifyBlankLineBelowPragmaDirectiveAboveElementIsReportedAndFixed` (FC-020; the non-region side of RH5025-007) | RH5025-004, RH5025-007, RH5025-008 | `Verify(source, fixed)` | pass |
| `VerifyFormatterRemovesBlankLinesAboveOpeningBracesOfListElements` (FC-013 parity: 6 lines, first and later elements, all five shapes) | RH5025-008, FMT-BLANK-008 | `FormatterTestsBase<T>.VerifyFormatter(source, fixed, …)` (LF, CRLF, second pass) | pass |
| `UnicodeTerminatorsThatOutnumberCarriageReturnLineFeedGiveLineFeed` (rows U+0085, U+2028, U+2029: three of the terminator plus one `\r\n`) | FMT-PIPE-007 | `AssertFormatted` (byte-exact, second pass, phase stability) | pass |
| `UnicodeTerminatorsThatTieWithCarriageReturnLineFeedGiveCarriageReturnLineFeed` (same rows: two of the terminator plus two `\r\n`) | FMT-PIPE-007 | `AssertFormatted` | pass |

Notes:

- The FMT-PIPE-007 inputs use the class's existing `¶` placeholder, replaced by the `DataRow` escape, so no invisible character is in the source. The mixed test is the one that can fail on CI: if detection ignored the Unicode terminators, the single `\r\n` would win and the output would be `\r\n`, not the asserted `\n`.
- My first draft of the formatter parity test expected the input's layout unchanged. It failed because the formatter also re-indents initializers and patterns and removes trailing commas, which other specs decide. That draft was wrong; the formatter was not. The final input is written in the formatter's own layout, so the only difference between input and output is the six blank lines.

## Scenarios (bug fix)

_N/A._ This run is in the tests lane and has no bug to reproduce.

## Not covered, and why

- **RH5025-005, braced switch section (`case 1:`, blank, `{`): no new test.** `VerifyBlankLineAboveBlockStatementThatFollowsStatementIsNotReported`, tagged RH5025-005, is the RH5025-005 spec example. It already asserts `{|RH5025:…|}` above the block that is the first statement of `case 1:`. Both 01 and 02 said no test covered this cell; that is incorrect.
- **Own-line `//` comment above an element:** pinned by `VerifyBlankLineBelowCommentAboveInitializerElementIsReported`.
- **`#region`/`#endregion` above an element:** pinned by `VerifyBlankLineBelowRegionDirectivesAboveInitializerElementIsNotReported` and its CRLF variant.
- **Undefined `#if DEBUG` (the element is disabled text):** pinned by `VerifyDisabledCodeOpeningBraceDoesNotProduceDiagnostics` (RH5025-002).
- **All line breaks of one terminator → `\n`:** pinned by `FileWhoseEveryLineBreakIsTheSameOtherTerminatorGetsLineFeed` and `LineEndingUtilitiesTests.DetectEndOfLineReturnsLineFeedWhenEveryLineBreakIsTheSameOtherTerminator`. U+2028 inside doc comments and CDATA is pinned by the FMT-EOL-003 `DataRow` tests and `LineEndingUtilitiesTests.LineBreakInside…IsACarrier`.
- **Lone `\r` in the mixed and tie cells:** pinned by `FormatSyntaxTreeWritesLineFeedWhenLoneCarriageReturnsOutnumberCarriageReturnLineFeed` and `…TieWithCarriageReturnLineFeed`.
- **`/** */` comment in the gap (Trivia matrix):** not written. A `/** */` in an initializer is no member's documentation. The analyzer decides from the blank line and the nearest non-blank line, and the delimited-comment cell already covers a comment of that kind on the line above. The skeptic did not list this cell.
- **Code-fix and formatter cells under Unicode terminators:** SHARED-FIX-008 is unchanged (decision 9). No RH5025 test uses Unicode terminators, because RH5025-008 does not involve line-ending detection.
- **Failure classes that do not reach this run:** FC-004, FC-005, and FC-006 do not apply, because the fix only deletes blank lines and builds no tokens. FC-038 to FC-043 do not apply, because no shape is declared unsupported. Documentation-comment ownership, Picking the last element, Converted type, and Directive in an ordering span do not apply, because no declaration is moved and no element is picked by position. The fixtures still hold three elements where a later element is tested.
- **No production change:** so no implementer and no conditions moved. No existing test asserts an output the spec diff changes, because the spec diff only states today's output.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5025OpeningBraceMustNotBePrecededByBlankLine"
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.ReihitsuFormatterLineEndingTests"
scripts/test.sh --project architecture
```

Results on 4fa5c84: analyzer 55/55 passed, formatter line-ending 54/54 passed, architecture 282/282 passed. `EveryRequirementOfAnEnforcedSpecIsCovered` is now green.

## Follow-up candidates

_None._
