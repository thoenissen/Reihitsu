Role: test implementer
Commit: 07b5efd9771f39f355d04a24922abf921444a88d
Verdict: tests written

Every test passes on the unchanged production code. No test contradicts the spec.

## Tests

`RH5403LE` is the new class `Formatting/RH5403StatementMustNotBeOnSingleLineLineEndingTests`; the others are the rule's `...AnalyzerTests` class. Each test runs in two rows: LF lines in a CRLF document and CRLF lines in an LF document; the two marked (one line ending) run on LF and on CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5403LE `FixKeepsTheLineBreaksInsideDisabledTextOfTheStatementItLaysOut` (spec example) | SHARED-FIX-008 | `VerifyExactCodeFix` | pass |
| RH5403LE `FixWritesTheLineBreaksOfDirectivesBetweenDisabledTextAsTheLineEndingOfTheDocument` (skeptic's block 1, with foreign breaks behind the nested directives) | SHARED-FIX-008 | `VerifyExactCodeFix` | pass |
| RH5403LE `LineBreaksInsideDisabledTextDoNotCountForTheLineEndingOfTheDocument` (20 foreign breaks) | SHARED-FIX-008 | `VerifyExactCodeFix` | pass |
| RH5403LE `LineBreaksOfDirectivesOutsideTheChangedCodeCountForTheLineEndingOfTheDocument` (20 foreign breaks; the other side of the test above, from the sentence on directive lines) | SHARED-FIX-008 | `VerifyExactCodeFix` | pass |
| RH5403LE `GetFixAllScenario` (two statements, LF disabled lines in a CRLF document; run by the base class) | untagged, FC-008 | `BatchCodeFixTestsBase` | pass |
| RH4106 `FixKeepsTheLineBreakInsideAnExcludedBranchInADocumentWithAnotherLineEnding` (the issue's example) | SHARED-FIX-008 | `VerifyExactCodeFix` | pass |
| RH4106 `FixKeepsTheLineBreaksOfDirectivesOutsideTheChangedNames` | SHARED-FIX-008 | `VerifyExactCodeFix` | pass |
| RH5406 `NoFixIsOfferedForAnotherLineBreakInsideDisabledTextOfTheBody` (spec example) | SHARED-FIX-008, SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | pass |
| RH5406 `FixIsOfferedForDisabledTextOfTheBodyWithTheLineEndingOfTheDocument` (one line ending) | SHARED-FIX-008 | `VerifyCodeFixWithEndOfLine` | pass |
| RH7107 `NoCodeFixWhenDisabledTextOfTheCrossedAccessorHoldsAnotherLineBreak` (skeptic's block 2) | SHARED-FIX-008 | `VerifyNoCodeFixIsOffered` | pass |
| RH7107 `FixMovesTheGetAccessorInFrontOfASetAccessorWithDisabledTextInItsBody` (one line ending) | SHARED-FIX-008 | `VerifyCodeFixWithEndOfLine` | pass |

Two helpers are new in `Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`: `WriteMarkedEndOfLines` writes the lines that end in the marker `¶` with the other line ending, and `VerifyExactCodeFix` verifies both texts as given and compares the raw fix result. `VerifyExactCodeFix` was the second half of `VerifyCodeFixWithEndOfLine`, which now calls it; its checks are the same.

Expected texts come from the spec examples and the requirement's sentences, not from the output of the code.

Sensitivity: with the disabled lines of the expected Fix All text switched to CRLF, `FixAllCorrectsEveryDiagnostic` failed, so the verifier compares line endings; the change was undone. The other tests compare the raw text with `Assert.AreEqual`, or pair a withheld case with the offered one that differs only in the foreign break. No production mutation was run.

## Scenarios (bug fix)

_N/A_ (no bug).

## Not covered, and why

- RH5405, RH5407: same decision as RH5406. `rg "HoldsOtherLineBreak\(" src` finds one call for the brace fixes, in `StatementBracesCodeFixProviderBase`, the base class of all three.
- RH7108: same decision as RH7107, in `OrderingMoveSafety`, the only call for accessor moves.
- RH7004, RH7309, RH3004, member moves: withheld for the conditional directive with one line ending too (02-skeptic.md), so a test would not pin SHARED-FIX-008. The attribute-list split fixes (`TargetAttributeListShapeCodeFixProviderBase`), which 02-skeptic.md does not list, also check for a foreign line break; they are withheld for any directive inside the list (`InteriorContainsCommentOrDirective`, read, not run).
- Foreign line breaks in literals: pinned by `NoFixIsOfferedForALineFeedInsideAVerbatimStringOfTheBodyInACarriageReturnLineFeedDocument` (RH5406).
- Lone `\r` documents: not changed by the diff; pinned for RH7107 by `NoCodeFixForAnAccessorListOverSeveralLinesWhoseLineBreaksAreLoneCarriageReturns`.
- The formatter's handling of disabled text (FMT-PIPE-007): not changed; pinned by `LineEndingNormalizationPhaseTests`.
- A directive-like line in a string of an excluded branch: 02-skeptic.md, *Internal choices* 5, asks for no test.
- The catalog's matrices: no production change, so none of their conditions is met.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineLineEndingTests|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5406Braces|FullyQualifiedName~Reihitsu.Analyzer.Test.Naming.RH4106|FullyQualifiedName~Reihitsu.Analyzer.Test.Ordering.RH7107"`: 203 passed, 0 failed.
- `scripts/test.sh --project architecture`: 331 passed, 0 failed.

## Follow-up candidates

_None._
