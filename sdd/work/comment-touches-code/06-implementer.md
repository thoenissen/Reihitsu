Role: implementer
Commit: 8edbf27
Verdict: test disputed

Every handed-over test passes. One architecture test fails because of a list in a test file that I may not change (*Disputed tests or scope*). No input carried an intended fix.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/TightTokenUtilities.cs` (new) | The one statement of which token takes no space on which side (row 5). The predicates moved here from the formatter's spacing rules | SHARED-TOUCH-002, FMT-SPACE-004 to 007, 012, 016, 019, 035, 036, 040, 043 |
| `src/Reihitsu.Core/CommentTouchUtilities.cs` (new) | The one decision where a comment lacks a space, read by the analyzer, the fix, and the formatter | SHARED-TOUCH-001 to 004 |
| `src/Reihitsu.Core/DocumentingCommentUtilities.cs` (new) | The ordinary/documenting decision, moved unchanged from `CommentPositionUtilities` (row 6); all callers follow | SHARED-COMMENT-001 |
| `RH6025CommentsMustNotTouchCodeAnalyzer` (new) | The rule. In `DocumentationMode.None` it reads the text parsed again, as RH5104 does | RH6025-001 to 003 |
| `RH6025CommentsMustNotTouchCodeCodeFixProvider` (new) | Inserts spaces into the text, lays out nothing, batch Fix All | RH6025-004 |
| `CommentPositionUtilities`, RH5104 | RH5104's private list of ordinary comments is now `GetOrdinaryCommentsOfParsedTree`, shared with RH6025 | SHARED-COMMENT-001 |
| `HorizontalSpacing/Utilities/CommentSpaceWriter.cs` (new), `HorizontalSpacingRewriter`, `HorizontalSpacingPhase` | Inserts the missing space behind the edits of the spacing rules, also in a gap with a line break and at the end of the file | FMT-SPACE-046 |
| `HorizontalSpacingPhase` | No space in the leading trivia of the root's first token when the entry point writes that trivia back. Otherwise the other lines were indented one column too far left | FMT-PIPE-010, FMT-PIPE-017 |
| `CommaSpacingRule` | A compact comma with a comment behind it is spaced like any other | FMT-SPACE-008 |
| The other spacing rules, `JoinedGapUtilities` | Read the facts in `TightTokenUtilities`; no output change intended | row 5 |
| Resources, `CodeFixResources.cs`, `.editorconfig`, `Reihitsu.sln` | Entries for RH6025 | - |

## Policy owners

- Tight tokens: `rg "GreaterThanToken|MinusGreaterThanToken|PrefixUnaryExpressionSyntax|NameColonSyntax|AttributeTargetSpecifierSyntax|FunctionPointerParameterListSyntax" src/Reihitsu.Analyzer src/Reihitsu.Core` finds `TightTokenUtilities` and small token tests of RH6012, RH6016, and RH6018 to RH6020. Those select the token each rule checks. I left them.
- Attached parts stay in `AttachedPartGapUtilities`, the empty statement behind a label in `LabelColonSpacingUtilities`; `TightTokenUtilities` reads both.
- Documenting comments: `rg '"/\*\*' src` finds one owner, `DocumentingCommentUtilities`, plus `CommentTouchUtilities` for `/***`, which SHARED-TOUCH-001 reads differently from SHARED-COMMENT-001.
- `JoinedGapUtilities.GetOpenBracketGap` still names the array rank specifier and the indexer by node kind, for the line-break phase. The longer list of parameter-list owners has one owner, `TightTokenUtilities.OpensParameterList`.

## Production diff size

 31 files changed, 1065 insertions(+), 540 deletions(-). New types: `TightTokenUtilities`, `CommentTouchUtilities`, `DocumentingCommentUtilities` (public, in Core), `CommentSpaceWriter`, and the analyzer and the fix.

## Deleted special cases

_N/A._

## Tests run

Debug, with the filters of `05-test-implementer.md` widened to the neighbouring classes:

- formatter (spacing, node entry points, horizontal spacing, precheck, phase combination): 6002 passed, 0 failed
- analyzer (RH6025, the changed classes, RH5034, RH5048, RH5104, RH7501, resources): 883 passed, 0 failed
- analyzer RH6025, SelfHosting, and metadata, after a last layout-only edit in `CommentTouchUtilities`: 240 passed, 0 failed
- cost (RH6025, RH5104): 11 passed, 0 failed
- selfhosting (RuleSeverityTests, FormatterSelfHostingTests): 6822 passed, 0 failed
- architecture: 366 passed, 1 failed (below)
- `scripts/build.sh` (Release): 0 warnings, 0 errors
- `scripts/format.sh --check src tests`: 0 of 2470 files need formatting

Not run: the rest of the cost project, and the full default run, which is the validator's.

## Disputed tests or scope

- **`CostTestCategoryTests.CostCategoryHoldsExactlyTheSerialCostClasses` fails.** `_expectedCostClasses` in `tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs` lacks the new class `Reihitsu.Analyzer.Test.Formatting.RH6025CommentsMustNotTouchCodeCostTests`. The test implementer has to add that entry; nothing in `src/` can satisfy it. The project did not build before, so the test implementer could not see it.
- **Scope.** Rows 5 and 6 add three public Core types and touch eight files that call the moved methods. This is the structure the lead decided.
- **Names for the specs** (spec author):
  - SHARED-TOUCH, `Code owners` and its row in `sdd/specs/README.md`: `CommentTouchUtilities`, `TightTokenUtilities`.
  - SHARED-COMMENT, the same two places: add `DocumentingCommentUtilities`; `CommentPositionUtilities` stays.
  - `horizontal-spacing.md`, the same two places: add `CommentSpaceWriter`, `TightTokenUtilities`, and `CommentTouchUtilities`.
  - `sdd/formatter-architecture.md`, `HorizontalSpacingPhase` row: the space a comment lacks, with `CommentSpaceWriter`, `CommentTouchUtilities`, and `TightTokenUtilities`.
  - `sdd/formatter-architecture.md`, `PrecheckPhase` row, last clause: the spacing phase no longer reads the gaps of FMT-SPACE-043 through `GetGap`, but through `TightTokenUtilities.OpensListOfTypeOrDeclaration`. The query keywords and the `..` of FMT-SPACE-044 still go through `JoinedGapUtilities`.
- **Row 10 as implemented:** behind an alignment comma, whitespace in front of a `/** */` comment stays, a missing space is inserted, and the gap behind the comment gets one space.
- **Deferred register:** `three-star-comment-taken-for-documentation.md` and `documentation-comment-text-rule-copies.md` name `CommentPositionUtilities` for methods that are now in `DocumentingCommentUtilities`. The RH5034 behavior they describe is unchanged.
- **Not covered by a test:** with `DocumentationMode.None`, the parser puts `/** d */` in `int _a;/** d */int _b;` behind the `;`. By reading the code, the formatter then treats it as an ordinary comment and spaces it, while RH6025 does not report it. I did not run it. The parse mode of `scripts/format.sh` is not affected.

## Architecture findings

_None._ Rows 5 and 6 are carried out.

## Follow-up candidates

_None._
