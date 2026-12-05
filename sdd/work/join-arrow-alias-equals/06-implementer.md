Role: implementer
Commit: caacd41
Verdict: #1648: test disputed; #1863: tests pass; #1646: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Every handed-over test passes. One existing test outside the handover, `ArrowSpacingTests.CommentInFrontOfTheArrowKeepsItsPlace`, now fails. It asserts that an input FMT-UNSUP-017's new row refuses is supported; see `Disputed tests or scope` under #1648. I left the test unchanged.

## thoenissen/Reihitsu#1648

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Enumerations/JoinedGap.cs` | New member `LambdaParameterList`: the gap in front of a lambda's `=>`, whatever the body | FMT-BREAK-041, FMT-UNSUP-017 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs` | `GetGapInFrontOf`: a `=>` whose parent is a `LambdaExpressionSyntax` gives `LambdaParameterList`. The summary now lists the gaps by side | FMT-BREAK-041, FMT-UNSUP-017 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | `IsJoinedGap` joins `LambdaParameterList`. There is no refusal: the precheck refuses the gap (FC-042 holds). The summary is updated | FMT-BREAK-041 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs` | New `LambdaParameterListCommentReason` (`a comment or directive in front of the => of a lambda`), mapped in `GetJoinedGapReason` | FMT-UNSUP-017 |

`ListElementInteriorJoinRewriter` is unchanged. Its `IsOwnedGap` check (`GetGap(...) is not (None or ParameterModifier)`) leaves the new gap inside an argument to `ContinuationJoinRewriter` without any edit, so the ownership transfer (FMT-BREAK-015) comes from `GetGap` alone. The new `ListElementInteriorJoinOwnershipTests` rows pass.

### Policy owners
- The gaps FMT-BREAK-041 joins and FMT-UNSUP-017 refuses: `rg -n "JoinedGap\." src`. It finds `JoinedGapUtilities.GetGap` (the one statement), `ContinuationJoinRewriter.IsJoinedGap` (the join), `PrecheckPhase.GetJoinedGapReason` (the refusal), and `ListElementInteriorJoinRewriter` line 175 (the hand-off). No other owner of a lambda arrow's line break: `rg -n "EqualsGreaterThanToken" src/Reihitsu.Formatter/Pipeline/LineBreaks` finds nothing.

### Deleted special cases
The change doc's *Special cases → Deleted* lists the refusal `ContinuationJoinRewriter` would have needed for this gap. It was never added: the join has no `WouldJoinAcrossUnjoinableTrivia` call, and the gap is one more `JoinedGap` that the precheck and the join both read from `GetGap`. The spec-text deletions are the spec author's and are done. No code special case existed on `main` to delete, and I found no further one.

### Disputed tests or scope
- **`tests/Reihitsu.Formatter.Test/Regression/Spacing/ArrowSpacingTests.cs`, `CommentInFrontOfTheArrowKeepsItsPlace`** (tags FMT-SPACE-017, FMT-SPACE-013).
  - **What it asserts:** `Func<int, int> f = y/* a */=>y;` is formatted, not refused, to `Func<int, int> f = y/* a */ => y;`.
  - **What the spec says:** FMT-UNSUP-017's new row "A lambda's parameter list" (`sdd/specs/formatter/unsupported-syntax.md` line 1258) refuses a comment between the last token of a lambda's parameter list and its `=>`, "also on one line (`x /* c */ => x`)". The maintainer's batch-2 answer 1A says the same.
  - **Why they disagree:** the test was written before the declaration. The test implementer's search did not catch it because there is no space between `y` and `/* a */`.
  - **Failure now:** `The formatter must not refuse the input as unsupported: a comment or directive in front of the => of a lambda`.
  - **Possible fix:** rewrite the test to a supported input that still tests FMT-SPACE-017/FMT-SPACE-013, or move the row to a refusal. The choice is the test implementer's.

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1863

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/PropertyLayoutLineBreakRewriter.cs` | New `VisitAccessorDeclaration`: it applies the existing `CollapseExpressionBody` to an accessor with an expression body. `CollapseExpressionBody`'s constraint is widened from `BasePropertyDeclarationSyntax` to `SyntaxNode`. Its summary and the class summary are updated | FMT-BREAK-026, FMT-BREAK-031 |

The rewriter's default traversal reaches the accessors of a property, an indexer, and an event, so no new visitor is needed for indexers or events. A property visits its accessors (through `base.VisitPropertyDeclaration`) before `AccessorListLayout.Apply`, so the layout decides on the joined accessor.

### Policy owners
- Arrow join of an expression body in the line-break phase: `rg -n "ArrowToken" src/Reihitsu.Formatter/Pipeline/LineBreaks` finds only `PropertyLayoutLineBreakRewriter.CollapseExpressionBody`. The accessor reuses it, and no copy was written.

### Deleted special cases
_N/A._

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1646

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakAssignmentRewriter.cs` | New `VisitUsingDirective` and `NormalizeUsingAlias`. They reuse `NormalizeOperatorPlacement`, which joins the `=` and refuses across a comment under FMT-BREAK-001, and `NormalizeValuePlacement`, which joins the target. The summaries of the class and of `NormalizeValuePlacement` are updated (FMT-UNSUP-022) | FMT-BREAK-016, FMT-BREAK-001 |

### Policy owners
- `=` placement: `rg -n "Alias\b.*EqualsToken|NameEqualsSyntax" src/Reihitsu.Formatter` finds:
  - `LineBreakAssignmentRewriter` (new, the owner of FMT-BREAK-016);
  - `PrecheckPhase` line 742 (FMT-UNSUP-022's refusal behind the `=`);
  - `OperatorSpacingRule` (spacing only);
  - `JoinedGapUtilities` (anonymous members only).

  No second owner of the line break.

### Deleted special cases
_N/A._

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## Whole run

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 6 files changed, 87 insertions(+), 18 deletions(-). No new type. One new enum member, `JoinedGap.LambdaParameterList`.

### Tests run
All tests ran in Debug, after `scripts/format.sh` over the changed files:

- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~LambdaArrowJoinTests|FullyQualifiedName~AccessorArrowJoinTests|FullyQualifiedName~UsingAliasEqualsJoinTests|FullyQualifiedName~UnsupportedLambdaArrowLeadingCommentTests|FullyQualifiedName~UnsupportedJoinedGapCommentTests|FullyQualifiedName~UnsupportedExpressionBodyArrowLeadingCommentTests|FullyQualifiedName~StrandedDocumentationLineStartTests|FullyQualifiedName~ListElementInteriorJoinOwnershipTests"`: `Passed! - Failed: 0, Passed: 451`.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests|FullyQualifiedName~RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests"`: `Passed! - Failed: 0, Passed: 86`.
- `scripts/test.sh --configuration Debug --project formatter`: `Failed! - Failed: 1, Passed: 8096`. The one failure is `ArrowSpacingTests.CommentInFrontOfTheArrowKeepsItsPlace`, disputed above.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 13830`.
- `scripts/test.sh --configuration Debug --project cli`: `Passed! - Failed: 0, Passed: 482, Skipped: 1`.
- `scripts/test.sh --configuration Debug --project core`: `Passed! - Failed: 0, Passed: 1003`.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 282`.
- `scripts/build.sh --configuration Debug`: 0 errors. Its one RH5206 warning came from my switch expression in `JoinedGapUtilities`, and `scripts/format.sh` fixed it.
