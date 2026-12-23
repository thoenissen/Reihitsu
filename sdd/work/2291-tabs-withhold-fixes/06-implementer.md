Role: implementer
Commit: 73b8ecd
Verdict: tests pass

No fix, cause, or verdict was suggested to me. No new type, no spec, test, or rule page changed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `FormattingTextAnalysisUtilities` (Core) | New `GetReportedTabs(root, sourceText, span)`: the one statement of the tabs RH5601 reports. It is lazy, so a caller that needs one stops at the first, and walks each token's trivia once (decisions 1 and 7) | RH5601-001, RH5601-002, SHARED-FIX-015 |
| `SyntaxTriviaUtilities` (Core) | `IsCommentOrDisabledTextTrivia` split out of `IsInsideCommentOrDisabledText`, so the walk and RH5602 share the classification | RH5601-002 |
| RH5601 analyzer and code fix | Read `GetReportedTabs`; the fix sets `IsWithheldForReportedTabs` to `false` | SHARED-FIX-015 |
| `ReihitsuCodeFixProviderBase` | `MayOfferFixesAsync` refuses a document with a reported tab, one verdict per tree; the new virtual property `IsWithheldForReportedTabs` is `true` but for RH5601 | SHARED-FIX-015 |
| `CasingCodeFixProviderBase<T>` | Its Fix All asks `MayOfferFixesAsync` for the document of each diagnostic, and for no other (decision 2) | SHARED-FIX-015 |
| `BlankLineCodeFixUtilities` | `CopyLineIndentation` (was the private `GetLineIndentation`) writes one space per copied tab | SHARED-FIX-016, SHARED-STMT-007 |
| `TrailingCommaCodeFixHelper`, `TargetAttributeListShapeCodeFixProviderBase`, RH5011, RH5402, RH8303, RH7004 | Copy through `CopyLineIndentation`; RH7004's private `GetIndentation` is gone (decision 9) | SHARED-FIX-016 |
| `TargetAttributePlacementCodeFixProviderBase` | A tab in front of the enclosing brace counts as one column | SHARED-ATTR-021 |
| `KeptPartLayout` (Formatter) | A raw string's lines are compared with the target's column before the floor at 0 (decision 5) | FMT-PIPE-035 |
| `ConstructPartsCodeFixUtilities`, RH3004, RH3005, RH5101, RH5102, RH5105 to RH5110, RH5303 to RH5308, RH5403, RH5404, RH5417, RH7004 | The tab checks are deleted, with the parameters and `text` variables only they used | SHARED-FIX-013, RH3004-006, RH3005-009, RH5110-003, RH7004-007 |
| `SyntaxIndentationUtilities` (Core) | `HoldsTabInFrontOfMovingLine`, `HoldsTabInFrontOfWrappedMovingLine`, `HoldsTabInFrontOfMovingLineAbove` and their helper are deleted; `TryGetLinesAbove`, whose span only they read, is now the private `HasLinesAbove` | — |
| `ReihitsuFormatter`, `StatementBracesCodeFixProviderBase` | Comments only | — |

## Policy owners
- Tab RH5601 reports: `rg -n 'GetReportedTabs' src` finds the owner and its three users (analyzer, RH5601 fix, code-fix base). `rg -n 'IsInsideLiteralText|IsInsideCommentOrDisabledText' src` finds besides it only RH5602, which asks about trailing whitespace.
- Copy of a line's start: `rg -n 'CopyLineIndentation|GetLeadingWhitespace\(' src`. Every copy into code goes through `CopyLineIndentation`; the remaining `GetLeadingWhitespace` calls read a length, or serve the using directives, which step back to the line where a comment starts.
- Tabs in a fix: `rg -n "'\\\\t'" src/Reihitsu.Analyzer.CodeFixes` leaves only skips over whitespace (decision 8). RH5202-008's check, through `HasTabInLeadingWhitespace`, is the one kept exception.
- RH8304, RH8305, and RH8307 use none of the changed helpers, so their output stays as on `main` (decision 11).

## Production diff size
 38 files changed, 237 insertions(+), 462 deletions(-)

No new type. By file:

| File under `src/Reihitsu.` | Lines |
|---|---|
| `Analyzer.CodeFixes/Base/CasingCodeFixProviderBase{T}.cs` | +3 −1 |
| `Analyzer.CodeFixes/Base/ReihitsuCodeFixProviderBase.cs` | +55 −17 |
| `Analyzer.CodeFixes/Base/StatementBracesCodeFixProviderBase.cs` | +1 −1 |
| `Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs` | +2 −1 |
| `Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs` | +5 −5 |
| `Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | +18 −16 |
| `Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` | +7 −74 |
| `Analyzer.CodeFixes/Core/TrailingCommaCodeFixHelper.cs` | +1 −2 |
| `Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs` | +3 −11 |
| `Analyzer.CodeFixes/Rules/Clarity/RH3005UseReadableConditionsCodeFixProvider.cs` | +2 −10 |
| `Analyzer.CodeFixes/Rules/Documentation/RH8303ElementDocumentationHeaderMustBePrecededByBlankLineCodeFixProvider.cs` | +2 −2 |
| `Analyzer.CodeFixes/Rules/Layout/RH5011BreakStatementsShouldBeFollowedByABlankLineCodeFixProvider.cs` | +1 −2 |
| `Analyzer.CodeFixes/Rules/Layout/RH5101FirstArgumentShouldBeOnSameLineCodeFixProvider.cs` | +0 −6 |
| `Analyzer.CodeFixes/Rules/Layout/RH5102ArgumentsShouldBeOnSingleOrSeparateLinesCodeFixProvider.cs` | +0 −6 |
| `Analyzer.CodeFixes/Rules/Layout/RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider.cs` | +1 −1 |
| `Analyzer.CodeFixes/Rules/Layout/RH5106ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider.cs` | +1 −2 |
| `Analyzer.CodeFixes/Rules/Layout/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider.cs` | +4 −8 |
| `Analyzer.CodeFixes/Rules/Layout/RH5108ParameterListMustFollowDeclarationCodeFixProvider.cs` | +1 −2 |
| `Analyzer.CodeFixes/Rules/Layout/RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider.cs` | +1 −2 |
| `Analyzer.CodeFixes/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.cs` | +0 −35 |
| `Analyzer.CodeFixes/Rules/Layout/RH5303CollectionInitializerShouldBeFormattedCorrectlyCodeFixProvider.cs` | +0 −6 |
| `Analyzer.CodeFixes/Rules/Layout/RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyCodeFixProvider.cs` | +0 −6 |
| `Analyzer.CodeFixes/Rules/Layout/RH5305CollectionExpressionsShouldBeFormattedCorrectlyCodeFixProvider.cs` | +0 −6 |
| `Analyzer.CodeFixes/Rules/Layout/RH5306ListPatternsShouldBeFormattedCorrectlyCodeFixProvider.cs` | +0 −6 |
| `Analyzer.CodeFixes/Rules/Layout/RH5307IndexerBracketedArgumentsShouldBeSingleLinedCodeFixProvider.cs` | +0 −6 |
| `Analyzer.CodeFixes/Rules/Layout/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider.cs` | +0 −6 |
| `Analyzer.CodeFixes/Rules/Layout/RH5402BracesForMultiLineStatementsMustNotShareLineCodeFixProvider.cs` | +2 −2 |
| `Analyzer.CodeFixes/Rules/Layout/RH5403StatementMustNotBeOnSingleLineCodeFixProvider.cs` | +1 −7 |
| `Analyzer.CodeFixes/Rules/Layout/RH5404ElementMustNotBeOnSingleLineCodeFixProvider.cs` | +0 −6 |
| `Analyzer.CodeFixes/Rules/Layout/RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider.cs` | +1 −3 |
| `Analyzer.CodeFixes/Rules/Layout/RH5601UseTabsCorrectlyCodeFixProvider.cs` | +10 −8 |
| `Analyzer.CodeFixes/Rules/Organization/RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs` | +4 −21 |
| `Analyzer/Rules/Layout/RH5601UseTabsCorrectlyAnalyzer.cs` | +2 −22 |
| `Core/FormattingTextAnalysisUtilities.cs` | +66 −0 |
| `Core/SyntaxIndentationUtilities.cs` | +25 −147 |
| `Core/SyntaxTriviaUtilities.cs` | +11 −0 |
| `Formatter/Pipeline/Indentation/Utilities/KeptPartLayout.cs` | +3 −2 |
| `Formatter/ReihitsuFormatter.cs` | +4 −4 |

## Deleted special cases
_N/A._

## Tests run
All in Debug, but for the cost tests in Release.

- Before the change: the analyzer classes the test stage changed — 178 failed, 5,023 passed, as handed over.
- `scripts/test.sh --project analyzer --filter <the same classes, and all classes of RH2001, RH3004, RH3005, RH3208, RH5110, RH5306, RH5307, RH5403, RH5404, RH5417, RH550x, RH5601, RH5602, RH7004, RH8303, and HidingCarrier>` — 6,798 passed, 0 failed.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~LayoutOnlyMode|FullyQualifiedName~KeptPart|FullyQualifiedName~RawString"` — 218 passed, 0 failed.
- `scripts/test.sh --project core` — 1,126 passed, 0 failed.
- `scripts/test.sh --project architecture` — 367 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~ReportedTabCheckCostTests"`, run alone — 2 passed, 0 failed.
- `scripts/build.sh --configuration Debug` — 0 warnings; `scripts/format.sh --force` ran on the changed files.

Not run: the whole Analyzer and Formatter projects (the validator's), and `apply-fix.sh` on the change doc's table rows, which I rely on the tests for.

## Disputed tests or scope
No test disputed. Scope, for the lead to decide:

- **New members.** Public in Core: `GetReportedTabs`, `IsCommentOrDisabledTextTrivia`. On the code-fix base: `IsWithheldForReportedTabs` (protected virtual), and `MayOfferFixesAsync` goes from private to private protected.
- **Casing Fix All and hiding carriers.** It now asks the whole condition, so a diagnostic in a document with a hiding carrier gives no candidate from the start. It was never renamed before either. The one difference, read and not run: such a candidate no longer blocks another one that wants the same new name in the same type.
- **RH7004 and other whitespace.** The shared copy takes every whitespace character, as SHARED-FIX-016 demands; the private copy took only spaces and tabs. A declaration indented with, for example, a no-break space now gets it in front of the new braces. Read, not run.
- **Deferred register, for the lead** (I changed neither entry): `tab-refusal-for-kept-parts-stated-twice.md` can be deleted, since both checks are gone (decision 3). `argument-list-parts-and-guard-copies.md` quotes `HoldsTabInFrontOfALineOfAPart` in the guard it describes; the rest of that entry still holds.
- **Code owners.** No type was added. `BlankLineCodeFixUtilities` now implements SHARED-FIX-016 and `ReihitsuCodeFixProviderBase` SHARED-FIX-015; `shared/code-fixes.md` names neither as an owner.

## Architecture findings
_None._

## Follow-up candidates
_None._
