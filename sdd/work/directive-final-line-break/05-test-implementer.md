Role: test implementer
Commit: 316a7da (the tests were derived from this tree; production code unchanged)
Verdict: tests written

The issue's target behavior was read as a proposal; expected values come from the specs and the accepted change doc. No prompt text carried an intended fix.

Focused runs on unchanged production code: formatter 353 green, 100 red; RH5603 analyzer 39 green, 7 red; architecture 367 green. Every one of the 107 red results differs from its expectation only in one final line break.

## Tests

Paths: F = `tests/Reihitsu.Formatter.Test`, A = `tests/Reihitsu.Analyzer.Test`. "Five tails" are: nothing, a line break, three line breaks, a line break and a whitespace-only line without and with a line break. `AssertRuleResult` runs each case under LF and CRLF, with a second pass and every phase run alone.

New, `F/Regression/Cleanup/FinalLineBreakTests`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FileThatEndsInADirectiveEndsWithTheDirectivesLine` (25 rows, behind a class and without code, five tails) | FMT-CLEAN-005, FMT-CLEAN-007 | `AssertRuleResult` | red |
| `FileOfDirectivesOnlyEndsWithTheLastDirectivesLine` (5 rows, one with three directives) | FMT-CLEAN-005, FMT-CLEAN-007 | `AssertRuleResult` | red |
| `LineBreakInFrontOfTheLastLineStays` (8 rows, each with a directive and a `///` comment last) | FMT-CLEAN-006, FMT-CLEAN-007 | `AssertRuleResult` | red |
| `FileThatEndsInADocumentationCommentEndsWithTheComment` (28 rows: closed XML, unclosed XML, whitespace behind the content) | FMT-CLEAN-005, FMT-CLEAN-006 | `AssertRuleResult` | red |
| `WhitespaceOnADocumentationLineWithoutContentFollowsTheDocumentationRule` (3 rows) | FMT-CLEAN-006, FMT-DOC-006 | `AssertRuleResult` | red |
| `FileThatEndsInSeveralDirectivesAndCommentsEndsWithTheLastOne` (8 rows) | FMT-CLEAN-005, FMT-CLEAN-006 | `AssertRuleResult` | 3 red (a directive or `///` is last), 5 green (the file ends without a line break today) |
| `UnicodeLineSeparatorAtTheEndOfTheFileIsRemoved` | FMT-CLEAN-005 | `AssertRuleResult` | red |
| `FileWithASyntaxErrorKeepsItsFinalLineBreaks` (active `#error`, missing `#endif`) | FMT-CLEAN-007 | `FormatSyntaxTree` | green |
| `FormattingAClassInItsDocumentKeepsTheFinalLineBreakOfTheFile` (both node-in-document entry points) | FMT-PIPE-010 | `FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync` | green |

New, RH5603:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `A/Formatter/Formatting/RH5603…FormatterTests.VerifyFormatterRemovesTheLineBreaksBehindADirectiveOrADocumentationComment` (7 rows) | FMT-CLEAN-005, RH5603-001, RH5603-002; FC-013 | `VerifyFormatter` | red |
| `A/Formatting/RH5603…AnalyzerTests.VerifyTrailingLineBreaksBehindADirectiveOrADocumentationCommentAreDetectedAndDeleted` (8 rows, three tails, LF and CRLF) | RH5603-001, RH5603-003, RH5603-004 | `Verify` | green |
| `….VerifyNoDiagnosticsWhenFileEndsWithADirectiveOrADocumentationComment` | RH5603-002 | `Verify` | green |
| `….VerifyFileOfLineBreaksAndWhitespaceIsDetectedAndFixed` | RH5603-001, RH5603-003, RH5603-004 | `Verify` | green |
| `….VerifyNoDiagnosticsWhenAFileWithoutContentDoesNotEndWithALineBreak` | RH5603-001 | `Verify` | green |

Changed: the expected value loses the final line break, and names and summaries that said otherwise follow. All red now.

| Test | Requirement / failure class | Helper | Change |
|---|---|---|---|
| `F/Unit/Cleanup/CleanupPhaseTrailingDirectiveAtEndOfFileTests`: eight directive tests | FMT-CLEAN-007 | `CleanupPhase.Execute` | expected value |
| same class: `DirectiveOnlyFileLosesItsFinalLineBreak` | FMT-CLEAN-007 | `CleanupPhase.Execute` | was `DirectiveOnlyFileIsUnchanged` |
| `F/Unit/ReihitsuFormatterTrailingDirectiveAtEndOfFileTests.FormatSyntaxTreeKeepsTrailingPragmaOnOwnLineAtEndOfFile` | FMT-CLEAN-007; FC-017 | `FormatSyntaxTree` | exact output instead of containment |
| `F/Regression/Cleanup/DirectiveLineEndWhitespaceTests`: `DirectiveThatEndsTheFileLosesItsWhitespaceAndItsLineBreak` (renamed), `FileOfDirectivesOnlyLosesTheWhitespaceBehindEachDirective` | FMT-CLEAN-007, FMT-CLEAN-011 | `AssertRuleResult` | expected value |
| same class: `BlankLinesBehindTheLastDirectiveOfAFileOfDirectivesOnlyAreRemoved` | FMT-CLEAN-007 | `AssertRuleResult` | expected value |
| `F/Regression/Cleanup/EndOfFileWhitespaceTests.WhitespaceOnlyLastLineBehindATrailingDirectiveIsRemovedWithTheDirectivesLineBreak` (renamed) | FMT-CLEAN-005, FMT-CLEAN-007 | `AssertRuleResult` | expected value |
| same class: `OutputWithoutFinalLineBreakEqualsOutputWithFinalLineBreak` | FMT-CLEAN-005 | `FormatSyntaxTree` | three new rows; only these are red |
| `F/Regression/Cleanup/WhitespaceCleanupTests`: `TrailingDirectiveKeepsItsOwnLineAndLosesItsLineBreak`, `TrailingEndIfBehindDisabledTextLosesItsLineBreak` (both renamed) | FMT-CLEAN-007 | `AssertRuleResult` | expected value |
| `F/Regression/Structural/DeclarationClosingBraceSemicolonRemovalTests.SpecificationExampleOfTheSemicolonAtTheEndOfTheFileLeavesTheFinalLineBreakToCleanup` | FMT-STRUCT-031 | `AssertRuleResult` | four rows changed, one new `///` row; only these are red |
| same class: `SpecificationExampleOfEmptyTypesWithTriviaInTheGapAreConverted` | tags unchanged | `AssertRuleResult` | expected value |
| `F/Regression/Structural/EmptyTypeDeclarationTrailingSemicolonTests.DirectiveBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon` | FMT-STRUCT-018, FMT-STRUCT-031 | `AssertRuleResult` | expected value |
| `F/Regression/Indentation/ZeroWidthTokenLineStartTests.EndRegionBehindLastClosingBraceOfFileEndingWithLineBreakTakesColumnZero` | SHARED-BLANK-008 | `AssertRuleResult` | expected value |

## Not covered, and why

- Existing tests left as they are: `TrailingPragmaAtEndOfFileTests` has no final line break in its inputs. `RH5412…AnalyzerTests.VerifySpecificationExampleOfDirectivesBetweenClosingBraceAndSemicolonIsFixed` expects a final line break behind a directive after a code fix; the change doc keeps code-fix results, and the test passes.
- The search for changed outputs covered regular and raw strings in all test projects whose last content is a directive or a `///` line; strings built by helper methods were checked only where the search showed one.
- A comment on the last token's line (`} /** x */`, `} /// x`) and an indented directive: no new row. They end in the same comment or directive trivia as the covered rows; what differs is relocation and indentation, which this change does not touch.
- `\r`, U+0085, and U+2029: one row with U+2028 stands for them, because the preparation phase replaces every line break whose text differs from the detected one (`PreparationPhase/LineEndings`).
- `/// x⏎⏎/// y`: FMT-BLANK-010 removes the blank line, so it is the row with two lines. The row itself fails today for another reason, see *Follow-up candidates*.
- `FormatDocumentAsync` and `FormatNodeInDocumentAsync` on the compilation unit: `EndOfFileWhitespaceTests` pins that both reach the end-of-file cleanup.
- CLI (`--check`, `--dry-run`) and Playground: no test; the skeptic found no code of their own for the end of a file, and they show the formatter's output.
- Fix All of RH5603: pinned by `GetFixAllScenario`; one diagnostic per file.
- Failure classes: FC-002, FC-003, FC-010, FC-013, FC-016, FC-017, FC-020, FC-031 covered above. The unsupported-shape classes do not apply (no shape is declared), nor do the matrices for removed tokens, parents, or picked elements (no token or node is handled). No analyzer code changes, so FC-046 does not apply.

## Commands

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.Cleanup|FullyQualifiedName~Unit.Cleanup|FullyQualifiedName~ReihitsuFormatterTrailingDirectiveAtEndOfFileTests|FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~EmptyTypeDeclarationTrailingSemicolonTests|FullyQualifiedName~ZeroWidthTokenLineStartTests"`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5603|FullyQualifiedName~VerifySpecificationExampleOfDirectivesBetweenClosingBraceAndSemicolonIsFixed"`
- `scripts/test.sh --project architecture`

## Follow-up candidates

- Two `///` comments separated by a blank line at the end of a file (`}⏎⏎/// x⏎⏎/// y`): the output text is right (FMT-BLANK-010), but the tree that `BlankLinePhase` and every later phase returns holds two documentation comments where the reparsed text holds one, against FMT-PIPE-021. Seen with `AssertRuleResult`, with and without this change's subject (no final line break in the input). Caller: the CLI on such a file. Damages no user code; no corpus hit in this repository's `src/`, `thoenissen/Scruffy` not searched.
