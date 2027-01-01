Role: test implementer
Commit: 6ba1a0c9796b930cf3886eef312ca4dc24fb728b
Verdict: tests written

Repair round 2, findings 1 and 2 of `11-auditor.md`. Both were derived again from the code and hold. No test, data row, requirement tag, input, or expected value was added, removed, or changed. No production code changed.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzerTests`: two rows of `DocumentationCommentInFrontOfTheCommaIsReportedWithoutFixInEveryDocumentationMode`, two of `GapsInFrontOfTheComma` (finding 1, thoenissen/Reihitsu#1739) | RH5125-002, RH5125-005 | unchanged | green; display names say "behind the argument" |
| `FixLeavesNothingForTheOtherArgumentListRules` in the RH5124 and RH5125 test classes (finding 2, both issues) | RH5124-004, RH5125-004, SHARED-FIX-004; FC-015 | `VerifyIsCleanAsync<TOther>`, now one protected method of `AnalyzerTestsBase<TAnalyzer>`; its body is the one both private copies had | green |

The gap of `CreateGapSource` in the RH5125 class stands between the first argument and the comma, so "behind the argument" is the right place. In the RH5124 class the gap stands behind the name, so its four equal names stay. Two summaries in the RH5125 class that say "behind the name" describe a comment behind the invoked name and stay.

The usings that only the two private copies needed are gone from both classes.

## Not covered, and why

`RH5115IndexAccessMustStayOnExpressionLineAnalyzerTests.JoinInsideACollectionExpressionLeavesNothingForRH5305` and `CodeFixInteractionTests` build the same kind of check inline. They are on `main`, outside the finding, and stay as written.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5124|FullyQualifiedName~RH5125"
scripts/test.sh --project architecture
```

Results: 192 passed and 375 passed, none failed or skipped, no build warning. The diff touches no test method and no row count, so the numbers before are the same.

## Follow-up candidates

_None._
