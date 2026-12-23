Role: spec author
Commit: 45753f1 (merge commit 3e10c61)
Verdict: spec written

Merge of `origin/main` (five commits, up to 6ff1143) and the examples it made stale. **The merged branch does not compile**; see *For the lead*.

## Merge

Conflicts only in two `Uses` rows; both sides' additions are kept, and neither side had removed an entry:

- `formatter/pipeline.md`: FMT-SPACE-046 and RH6025-001 (this run), FMT-STRUCT-006 (main).
- `formatter/structural-transforms.md`: FMT-SPACE-046 (this run), FMT-DOC-001 and FMT-DOC-003 (main).

## Changed requirements

- FMT-STRUCT-026 — The phase writes only the separators its text needs — clarified: the output of the merged example `int B() => 2;// y` is `} // y`, no longer `}// y` (FMT-SPACE-046). The text around it already fits: the transform keeps the gap, and the spacing phase inserts the missing space.

No other merged spec, change doc, or rule page shows a comment that touches code in formatter or code-fix output. The merged RH3202 example of SHARED-BODY-003 has its space.

## Examples for the tests

FMT-STRUCT-026, the example with the converted expression bodies.

## Examples checked

- FMT-STRUCT-026: `scripts/format.sh` twice and `scripts/compile-fixture.sh` — matches, second run changes nothing, compiles.

## For the lead

1. Implementer — build break: `RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.OnSyntaxTree` (main) calls `CommentPositionUtilities.GetDocumentingCommentsStart`, which this run moved to `DocumentingCommentUtilities` in `Reihitsu.Core` (CS0117). Calling it there also makes `using Reihitsu.Analyzer.Core;` unused (IDE0005) and needs the second argument realigned (RH5203).
2. Test implementer — stale test: `ExpressionBodySemicolonCommentTests.GapsInFrontOfTheCommentsBehindTheSemicolonStayAsWritten` (main) expects `}// y`; the output is `} // y`. Its name and summary, which say that no space stays as written, are stale too, and it may cite FMT-SPACE-046.

## Test results

- On the branch: `scripts/test.sh --project architecture` — build failed, 1 error (item 1), no test ran.
- In a scratch worktree, since removed, with only item 1 corrected: architecture 367 passed, 0 failed; analyzer tests of RH8309, RH5108, RH320x, RH810x, RH8306, and RH6025 1570 passed, 0 failed.
- Same worktree: `ExpressionBodySemicolonCommentTests` 21 passed, 1 failed (item 2).
- The full formatter, analyzer, and CLI suites were not run on the merged state.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
