Role: test implementer
Commit: 9a35d42 plus the test changes of this handover's own commit
Verdict: tests written; no test is red

The worklist is the nine findings of 21-spec-checker.md. Every expected value comes from the named requirement. All tests cover existing behavior, so none was seen red. No production code changed. The prompt carried no intended fix.

## Whole run

The findings concern the merged specs, which thoenissen/Reihitsu#962, #1533, and #2111 share, so this handover has one section.

### Tests

Every formatter test uses `AssertRuleResult` (LF and CRLF, second run changes nothing), `AssertResult` in `NonVerbatimInterpolationLineBreakTests` included. Formatter paths are under `tests/Reihitsu.Formatter.Test/Regression/`.

| # | Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|---|
| 1 | `LineBreaks/NonVerbatimInterpolationLineBreakTests.SpacesNextToDocumentationCommentBehindACompactCommaInInterpolationDependOnTheLanguageVersion`, row `Alignment clause, comment touches the width` (C# 10 and C# 11) | FMT-BREAK-044, FMT-SPACE-008 | `AssertResult` | green |
| 2 | `tests/Reihitsu.Analyzer.Test/Ordering/RH7201...AnalyzerTests.FixLeavesTheOrdinaryCommentTouchingTheDirectiveWhenNoSpaceWasWritten` | FMT-USING-006, FMT-PIPE-030 | `Verify` | green |
| 3 | Same test as 1, row `Array rank` (C# 10 and C# 11) | FMT-BREAK-044, FMT-SPACE-008 | `AssertResult` | green |
| 4 | `LineBreaks/NonVerbatimInterpolationLineBreakTests.DocumentationCommentBehindALabelsColonInInterpolationGetsOneSpaceOnEachSideInCSharp10` | FMT-BREAK-044, FMT-SPACE-042 | `AssertResult` | green |
| 5 | `Spacing/CommentTouchesCodeSpacingSpecExampleTests.DocumentationCommentMakesACompactCommaAnOrdinaryOne`: no space and several spaces behind the comma | FMT-SPACE-008, FMT-SPACE-014, FMT-SPACE-046 | `AssertRuleResult` | green |
| 6 | `Spacing/LabelColonSpacingTests.SingleLineDocumentationCommentThatTouchesTheColonGetsItsSpace` | FMT-SPACE-042, FMT-SPACE-046 | `AssertRuleResult` | green |
| 7 | `DocumentationComments/DocumentationCommentThatDocumentsADeclarationTests.CommentDetachedByADirectiveStays`, a `///` and a `/** */` row | FMT-DOC-001, FMT-DOC-003 | `AssertRuleResult` | green |
| 8 | `FullPipeline/DocumentationCommentWithoutOwnEndTagTests.CommentWithoutEndTagMovedAboveItsUsingDirectiveIsLeftAsWritten`: a summary without an end tag, and a complete summary in front of a remarks element without one | FMT-DOC-013, FMT-USING-006 | `AssertRuleResult` | green |
| 9 | `DocumentationComments/DocumentationCommentThatDocumentsNothingTests.GetOnlyIndexerWithTheCommentInFrontOfItsClosingBraceIsKept` | FMT-DOC-014, FMT-DOC-015, FMT-STRUCT-015 | `AssertRuleResult` | green |

Finding 2 names `using System.Text;/** a */// b`; the test holds the same shape on `using Microsoft.Win32;`, which RH7201 sorts behind `System.Text`. It does not stand in the RH7207 test class, whose existing row has the shape with spaces: there it raised RH2111 (3013 lines, limit 3000), which fails the Release build.

## Not covered, and why

- Finding 2 for RH7202 to RH7207: every one of these fixes reaches the one call `UsingDirectiveCodeFixUtilities.OrganizeScopeUsingsAsync` (`rg OrganizeScopeUsingsAsync src`: the shared base class of RH7201 to RH7206 and RH7207's provider), so one test covers them.

## Commands

Debug configuration, analyzers on: `scripts/build.sh --configuration Debug` succeeds; its one warning is the known S1172 in `AnalysisCostVerifier.cs`. Then with `--configuration Debug --no-build`:

- `scripts/test.sh --project formatter`, filter on the six test classes above: 203 passed, 0 failed.
- `scripts/test.sh --project analyzer`, filter on `RH7201SystemUsingDirectivesMustBePlacedBeforeOtherUsingDirectivesAnalyzerTests`: 39 passed, 0 failed.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

The Release build was not run.

## Follow-up candidates

_None._
