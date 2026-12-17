Role: implementer
Commit: the commit that adds this file (tests as of 48c7acb, specs as of 8591298)
Verdict: test disputed

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Every handed-over test passes. One existing test that the test implementer's handover does not name now fails, because its input holds the shape FMT-UNSUP-025 refuses (see *Disputed tests or scope*). Every other test of the formatter, CLI, analyzer, architecture, and core projects passes.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.AccessorListGap.cs` (new partial of `PrecheckPhase`, no new type) | `FindTriviaInFrontOfAccessorList(BasePropertyDeclarationSyntax)`: for a list that `SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective` accepts and `SyntaxNodeUtilities.HasAttributedAccessor` rejects, it returns the first comment, directive, or disabled text in the trailing trivia of the token in front of `{` (`SyntaxTokenNavigationUtilities.GetPreviousToken`) or in the leading trivia of `{`. It uses the shared `FindFirstUnsupportedOperatorTrivia`. | FMT-UNSUP-025 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs` | New constant `AccessorListGapCommentReason`. `AddLastCandidates` visits `PropertyDeclarationSyntax` and `IndexerDeclarationSyntax` (events excluded) and adds the candidate after FMT-UNSUP-024 and before FMT-UNSUP-023, so a region directive in the gap gets this reason. The ordering comment and the XML summary of `AddLastCandidates` are updated. | FMT-UNSUP-025, FMT-UNSUP-023 order, FMT-UNSUP-003 (only the declaration is looked at) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AccessorListLayout.cs` | The `WouldJoinAcrossUnjoinableTrivia` condition in `Apply` is deleted: an unattributed list that is not normalized now always collapses. The `<remarks>` now say that the precheck refuses the gap. | FMT-BREAK-024, change doc *Special cases / Deleted* |

## Policy owners
- `rg -n "IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective\(|HasAttributedAccessor\(" src --type cs`. The owners are `SyntaxNodeUtilities` (Core). The consumers are `AttributeTargetUtilities`, `LineBreakDetection.ShouldNormalizeAccessorListBraces`, `AccessorListLayout.Apply`, `RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer`, and now `PrecheckPhase.FindTriviaInFrontOfAccessorList`. The precheck reuses both predicates and does not restate them, as the change doc's *Decisions* (answer B) requires.
- Gap read: `FindFirstUnsupportedOperatorTrivia` (the precheck's one statement of "first comment, directive, or disabled text in a trivia list") is reused. `rg -n "WouldJoinAcrossUnjoinableTrivia\(.*OpenBraceToken" src --type cs` now finds only `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` (RH5408). The change doc's *Checked and kept* keeps it.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` before this commit: empty. Working tree: 2 files changed, 25 insertions(+), 11 deletions(-), plus the new 45-line partial file. No new type: the new file is a partial of `PrecheckPhase`.

## Deleted special cases
- `AccessorListLayout.Apply`, the `else if (SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(GetPreviousToken(accessorList.OpenBraceToken), accessorList.OpenBraceToken) == false)` condition. It fulfills *Special cases / Deleted*, first entry ("The accessor-list layout's refusal to join across the gap"). The second entry (FMT-BREAK-024's spec sentence) is the spec author's and is already done in b970f1c.
- I found no further special case. `LineBreakDetection.ShouldNormalizeAccessorListBraces` and the attribute branch of `Apply` serve other lists. `HasLayoutOnlySeams` and `CanJoinSignatureOntoAccessorList` are kept per the change doc.

## Tests run
- `scripts/build.sh --configuration Debug`: 0 errors. The one warning (RH5603 on the new file) is fixed.
- `scripts/format.sh` on the three changed files: `Formatted 0 of 3 file(s).`
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~UnsupportedAccessorListGapCommentTests|FullyQualifiedName~WrappedDeclarationAccessorListLayoutTests|FullyQualifiedName~AutoPropertyTrailingCommentTests|FullyQualifiedName~CommentJoinTests|FullyQualifiedName~AutoAccessorListLayoutTests"`: `Passed! - Failed: 0, Passed: 157`
- `scripts/test.sh --configuration Debug --project cli --filter "FullyQualifiedName~CliAccessorListGapEndToEndTests"`: `Passed! - Failed: 0, Passed: 6`
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~AccessorList"`: `Passed! - Failed: 0, Passed: 98`
- Full projects (Debug):
  - formatter: `Failed! - Failed: 1, Passed: 9671, Total: 9672`. The one failure is the disputed test below.
  - cli: `Passed! - Failed: 0, Passed: 501, Skipped: 1, Total: 502`
  - analyzer: `Passed! - Failed: 0, Passed: 16513`
  - architecture: `Passed! - Failed: 0, Passed: 302`
  - core: `Passed! - Failed: 0, Passed: 1007`

## Disputed tests or scope
- **`Reihitsu.Formatter.Test.Regression.BlankLines.CommentBeforeBraceBlankLineTests.RemovesBlankLineBetweenCommentAndEveryNamedBraceOrBracket`** (`tests/Reihitsu.Formatter.Test/Regression/BlankLines/CommentBeforeBraceBlankLineTests.cs`, constants `EveryNamedBraceOrBracketInput` / `EveryNamedBraceOrBracketExpected`; tagged FMT-BLANK-020, FMT-INDENT-006).
  - **What it asserts:** `AssertRuleResult` formats the input without refusal. The input's first member is `int P⏎// accessor⏎⏎{⏎get;⏎}`, a get-only list of auto accessors with no attribute and nothing between its braces. The expected output keeps it as `int P⏎⏎// accessor⏎{⏎get;⏎}`. That multi-line layout is the one the deleted guard produced.
  - **What the spec says:** FMT-UNSUP-025 refuses a comment between the property's name and the `{` of such a list, on a line of its own included (`int R // r⏎{ get; set; }`, `int P⏎#if X ...`). FMT-BREAK-024 says such a list "never joins across a comment".
  - **The result now:** `The formatter must not refuse the input as unsupported: a comment or directive in front of the { of an accessor list`.
  - **Why they disagree:** the input holds the refused shape. It passed on the tree of 04-test-implementer.md because nothing refused it then, so it is not among that handover's failures. It is a further test that pins the deleted guard (FC-042). The accessor list is one of ten constructs in this single test. FMT-BLANK-020's spec text names "an accessor list" among the braces in general, and its spec examples hold no such member (`rg "// accessor" sdd/specs` finds nothing).
  - I did not change the test.

## Architecture findings
_None._

## Follow-up candidates
_None._
