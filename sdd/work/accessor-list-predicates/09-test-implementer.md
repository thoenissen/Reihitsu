Role: test implementer
Commit: 1c6e2f1
Verdict: tests written

Repair round 1, auditor findings 1 and 3 (`08-auditor.md`), lead decisions 10 and 12 (`00-lead.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the two changes those decisions name.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Formatter `AutoAccessorListLayoutTests.SingleLineAutoPropertyWithCommentInsideAccessorAttributeListIsLaidOut` | deleted (finding 1, decision 10) | — | — |
| Core `SyntaxNodeUtilitiesTests.IsAutoPropertyAccessorListReturnsTrueForAutoProperty` | — (moved from formatter `LineBreakDetectionTests`, no tag before or after) | direct unit, `CoreSyntaxTestHelper.GetSingleNode<AccessorListSyntax>` | pass |
| Core `SyntaxNodeUtilitiesTests.IsAutoPropertyAccessorListReturnsFalseWhenAccessorHasBody` | — (moved from formatter `LineBreakDetectionTests`, no tag before or after) | direct unit, `CoreSyntaxTestHelper.GetSingleNode<AccessorListSyntax>` | pass |

The moved tests keep their names, summaries, source inputs, and assertions (including the messages) verbatim. Only the parse helper changed: the formatter class's private `ParseAccessorList` (first `AccessorListSyntax`) became Core's `CoreSyntaxTestHelper.GetSingleNode<AccessorListSyntax>`; each input holds exactly one accessor list, so the parsed node is the same.

Cleanup in `tests/Reihitsu.Formatter.Test/Unit/LineBreaks/LineBreakDetectionTests.cs` left without a use by the move: the private `ParseAccessorList` helper, the `TestContext` property (only that helper read it) with its `Properties` region, and the usings `Microsoft.CodeAnalysis.CSharp.Syntax` and `Reihitsu.Core`. The class now holds only `IsMultiLine` tests.

The deleted formatter test's cell (a comment inside an accessor's attribute list counts as interior) stays pinned on the shared owner by `SyntaxNodeUtilitiesTests.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForCommentInsideAccessorAttributeList` and `AttributeTargetUtilitiesTests.IsAttributeListOnInlineAutoPropertyAccessorReturnsFalseForCommentInsideAccessorAttributeList`. The formatter layout for that input stays unpinned, as FMT-BREAK-027 leaves it (follow-up candidate 2).

## Scenarios (bug fix)
_None._ Repair round; no reproduction is involved.

## Not covered, and why
- The formatter output for `public int Value { [System.Obsolete /* c */] get; set; }` is deliberately not pinned (decision 10).

## Commands
```shell
scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.SyntaxNodeUtilitiesTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.LineBreaks.LineBreakDetectionTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.AutoAccessorListLayoutTests"
```
Results: core 116 passed; formatter 31 passed. `scripts/format.sh` on the three test files changed nothing.

## Follow-up candidates
_None._
